namespace AMS.API.Features.Categories
{
    public static class CategoryCacheOptions
    {
        public static string[] Tags => ["Categories"];
        public static TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
