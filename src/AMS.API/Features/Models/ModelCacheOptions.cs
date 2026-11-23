namespace AMS.API.Features.Models
{
    public static class ModelCacheOptions
    {
        public static string Key => "Model";
        public static string[] Tags => ["Models"];
        public static TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
