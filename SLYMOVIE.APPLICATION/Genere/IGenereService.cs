using Microsoft.EntityFrameworkCore;
using SLYMOVIE.CORE.DTOs.Genere;
using SLYMOVIE.CORE.DTOs.ResponseModel;
using SLYMOVIE.CORE.Interfaces.Movie;

namespace SLYMOVIE.APPLICATION.GenereService
{
    public interface IGenereService
    {
        Task<ResponseModel<List<GenereDTO>>> GetGeneresAsync();
    }
    public class GenereService : IGenereService
    {
        private readonly IUnitOfWork _db;
        public GenereService(IUnitOfWork db)
        {
            this._db = db;
           
        }

        public async Task<ResponseModel<List<GenereDTO>>> GetGeneresAsync()
        {
            var response = new ResponseModel<List<GenereDTO>>() { IsSuccess = true,Message = "Ok"};
            try
            {
               var res = await
                   _db.Generes
                   .Queryable()
                   .Select(x => new GenereDTO
                   {
                       Id = x.Id,
                       Title = x.Title ?? ""
                   }).ToListAsync();
                response.Data = res;
                return response;
            }
            catch(Exception ex)
            {
                response.Message = ex.Message;
                response.IsSuccess = false;
                return response;
            }

        }
    }
}
