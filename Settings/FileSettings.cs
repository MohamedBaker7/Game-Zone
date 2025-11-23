namespace GameZone.Settings
{
    public static class FileSettings
    {
        public const string imagesPath = "/assets/images/games";

        public const int maxFileSizeInMB = 1;
        public const int maxFileSizeInByte = maxFileSizeInMB * 1024 * 1024;

        public const string allowedExtinstions = ".jpg,.png,.jpeg";
    }
}
