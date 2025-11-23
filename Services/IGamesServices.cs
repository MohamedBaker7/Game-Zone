namespace GameZone.Services
{
    public interface IGamesServices
    {
        IEnumerable<Game> GetAll();

        Game? GetById(int id);

        Task Create(GameFormViewModel model);

        Task<Game>? Update(GameFormViewModel model);

        bool Delete(int  id);
    }
}
