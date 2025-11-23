namespace GameZone.Validation
{
    public class AllowedExtensionsAttribute : ValidationAttribute
    {
        private readonly string _allowedExtensions;

        public AllowedExtensionsAttribute(string allowedExtenstions)
        {
            _allowedExtensions = allowedExtenstions;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                var extension = Path.GetExtension(file.FileName);

                var isAllowed = _allowedExtensions.Split(",").Contains(extension , StringComparer.OrdinalIgnoreCase);

                if (!isAllowed)
                {
                    return new ValidationResult($"This file extension is not allowed. Allowed: {_allowedExtensions}");
                }
            }

            return ValidationResult.Success;
        }
    }
}
