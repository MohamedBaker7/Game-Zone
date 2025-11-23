using GameZone.Settings;

namespace GameZone.Validation
{
    public class AllowedMaximumSizeAttribute : ValidationAttribute
    {
        private readonly int _maximumSize;

        public AllowedMaximumSizeAttribute(int maximumSize)
        {
            _maximumSize = maximumSize;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                if (file.Length > _maximumSize)
                {
                    return new ValidationResult($"Maximum allowed file size is {FileSettings.maxFileSizeInMB}MB.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
