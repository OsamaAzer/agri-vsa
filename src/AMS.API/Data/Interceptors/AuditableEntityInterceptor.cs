using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace AMS.API.Data.Interceptors;

public class AuditableEntityInterceptor(IUser user, TimeProvider time) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public void UpdateEntities(DbContext? context)
    {
        if (context is null) return;

        foreach (var entry in context.ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified || entry.HasChangedOwnedEntities())
            {
                var utcNow = time.GetUtcNow();

                if (entry.State is EntityState.Added)
                {
                    entry.Entity.CreatedBy = user.Id ?? "system";
                    entry.Entity.CreatedAtUtc = utcNow;
                }
                entry.Entity.UpdatedBy = user.Id ?? "system";
                entry.Entity.UpdatedAtUtc = utcNow;

                foreach (var ownedEntry in entry.References)
                {
                    if (ownedEntry.TargetEntry is
                        { Entity: AuditableEntity ownedEntity } &&
                        (ownedEntry.TargetEntry.State is EntityState.Added or EntityState.Modified))
                    {
                        if (ownedEntry.TargetEntry.State is EntityState.Added)
                        {
                            ownedEntity.CreatedBy = user.Id ?? "system";
                            ownedEntity.CreatedAtUtc = utcNow;
                        }
                        ownedEntity.UpdatedBy = user.Id ?? "system";
                        ownedEntity.UpdatedAtUtc = utcNow;
                    }
                }
            }
        }
    }
}
public static class Extensions
{
    public static bool HasChangedOwnedEntities(this EntityEntry entry) =>
        entry.References.Any(r =>
        r.TargetEntry?.Metadata.IsOwned() is true &&
        (r.TargetEntry.State is EntityState.Added or EntityState.Modified));
}
