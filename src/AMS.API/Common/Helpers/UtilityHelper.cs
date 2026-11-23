namespace AMS.API.Common.Helpers;

public static class UtilityHelper
{
    public static string MaskEmail(string email)
    {
        int atIndex = email.IndexOf('@');
        if (atIndex <= 1)
        {
            return $"****{email.AsSpan(atIndex)}";
        }
        return email[0] + "****" + email[atIndex - 1] + email[atIndex..];
    }
}
