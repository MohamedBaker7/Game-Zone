using GameZone.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GameZone.Controllers
{
    public class GamesController : Controller
    {
        private readonly IMapper _mapper;
        private readonly ICategoriesServices _categoriesService;
        private readonly IDevicesServices _devicesService;
        private readonly IGamesServices _gameService;


        public GamesController(IMapper mapper
            , ICategoriesServices categoriesServices, IDevicesServices devicesService, IGamesServices gameService)
        {
            _mapper = mapper;
            _categoriesService = categoriesServices;
            _devicesService = devicesService;
            _gameService = gameService;
        }
        public IActionResult Index()
        {
            var Games = _gameService.GetAll();
            return View(Games);
        }

        public IActionResult Details(int Id)
        {
            var game = _gameService.GetById(Id);

            if (game is null)
                return NotFound();

            return View(game);
        }

        [HttpGet]
        public IActionResult Create()
        {
            GameFormViewModel viewModel = new GameFormViewModel
            {
                Categories = _categoriesService.GetCategories(),
                Devices = _devicesService.GetDevices()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GameFormViewModel model)
        {
            if (model.Cover is null)
            {
                ModelState.AddModelError("Cover", "The Cover field is required.");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesService.GetCategories();
                model.Devices = _devicesService.GetDevices();
                return View(model);
            }

            await _gameService.Create(model);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var game = _gameService.GetById(Id);

            if (game is null)
                return NotFound();

            GameFormViewModel viewModel = new()
            {
                Id = Id,
                Name = game.Name,
                CategoryId = game.CategoryId,
                Categories = _categoriesService.GetCategories(),
                SelectedDevices = game.Devices.Select(d => d.DeviceID).ToList(),
                Devices = _devicesService.GetDevices(),
                Description = game.Description,
                currentCover = game.Cover,
            };

            return View("Create", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GameFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesService.GetCategories();
                model.Devices = _devicesService.GetDevices();
                return View(model);
            }

            var game = await _gameService.Update(model);

            return RedirectToAction(nameof(Index));
        }

        [HttpDelete]
        public IActionResult Delete(int Id)
        {

            var IsDeleted = _gameService.Delete(Id);

            return IsDeleted ? Ok() : BadRequest();
        }

    }
}
