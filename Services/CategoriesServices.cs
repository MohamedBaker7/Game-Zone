using Microsoft.EntityFrameworkCore;

namespace GameZone.Services
{
    public class CategoriesServices : ICategoriesServices
    {
        private readonly AppDbContext _context;

        public CategoriesServices(AppDbContext context)
        {
            _context = context;
        }

        public  IEnumerable<SelectListItem> GetCategories()
        {
            var Categories = _context.Categories
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .OrderBy(l => l.Text)
                    .AsNoTracking()
                    .ToList();

            return Categories;
        }
    }
}
