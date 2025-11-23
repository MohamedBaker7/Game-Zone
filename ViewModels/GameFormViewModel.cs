using GameZone.Settings;
using GameZone.Validation;
using System.Runtime.CompilerServices;

namespace GameZone.ViewModels
{
    public class GameFormViewModel
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

        [Display(Name = "Supported Devices")]
        public List<int> SelectedDevices { get; set; } = default!;

        public IEnumerable<SelectListItem> Devices { get; set; } = Enumerable.Empty<SelectListItem>();

        [MaxLength(2500)]
        public string Description { get; set; } = string.Empty;

        public string? currentCover { get; set; } = string.Empty;

        [AllowedExtensions(FileSettings.allowedExtinstions),
            AllowedMaximumSize(FileSettings.maxFileSizeInByte)]
        public IFormFile? Cover { get; set; } = default!;
    }
}
