using GameZone.Settings;
using Microsoft.Identity.Client;
using System.Threading.Tasks;

namespace GameZone.Services
{
    public class GamesServices : IGamesServices
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _imagesPath;
        private readonly IMapper _mapper;

        public GamesServices(AppDbContext context, IWebHostEnvironment webHostEnvironment, IMapper mapper)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _imagesPath = $"{_webHostEnvironment.WebRootPath}{FileSettings.imagesPath}";
            _mapper = mapper;
        }

        public IEnumerable<Game> GetAll()
        {
            return _context.Games
                .AsNoTracking()
                .Include(g => g.Category)
                .Include(g => g.Devices)
                .ThenInclude(d => d.device)
                .ToList();
        }

        public Game? GetById(int id)
        {
            return _context.Games
               .AsNoTracking()
               .Include(g => g.Category)
               .Include(g => g.Devices)
               .ThenInclude(d => d.device)
               .SingleOrDefault(g => g.Id == id);
        }
        public async Task Create(GameFormViewModel model)
        {
            var coverName = await SaveCover(model.Cover!);

            var game = _mapper.Map<Game>(model);

            game.Devices = model.SelectedDevices.Select(d => new GameDevice { DeviceID = d }).ToList();
            game.Cover = coverName;


            _context.Games.Add(game);
            _context.SaveChanges();
        }
        public async Task<Game?> Update(GameFormViewModel model)
        {
            var game = _context.Games
                .Include(g => g.Devices)
                .SingleOrDefault(g => g.Id == model.Id);

            if (game is null)
                return null;

            var IsCoverChanged = model.Cover is not null;
            var OldCover = game.Cover;

            game.Name = model.Name;
            game.CategoryId = model.CategoryId;
            game.Description = model.Description;
            game.Devices = model.SelectedDevices.Select(d => new GameDevice { DeviceID = d }).ToList();

            if (IsCoverChanged)
            {
                game.Cover = await SaveCover(model.Cover!);
            }

            var EffectedRows = _context.SaveChanges();

            if (EffectedRows > 0)
            {
                if (IsCoverChanged)
                {
                    var cover = Path.Combine(_imagesPath, OldCover);
                    File.Delete(cover);
                }

                return game;
            }
            else
            {
                var cover = Path.Combine(_imagesPath, game.Cover);
                File.Delete(cover);
                return null;
            }

        }

        public bool Delete(int id)
        {
            var IsDeleted = false;

            var game = _context.Games.Find(id);

            if (game is null)
                return IsDeleted;

            _context.Games.Remove(game);

            var EffectedRows = _context.SaveChanges();
           
            IsDeleted = EffectedRows > 0;

            if (IsDeleted)
            {
                var cover = Path.Combine(_imagesPath, game.Cover);
                File.Delete(cover);
            }

            return IsDeleted;
        }

        private async Task<string> SaveCover(IFormFile cover)
        {
            var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover.FileName)}";

            var path = Path.Combine(_imagesPath, coverName);

            using var stream = File.Create(path);

            await cover.CopyToAsync(stream);

            return coverName;
        }


    }
}
