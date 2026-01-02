using Microsoft.EntityFrameworkCore;
using SLYMOVIE.APPLICATION.jwt;
using SLYMOVIE.CORE;
using SLYMOVIE.CORE.DTOs.ResponseModel;
using SLYMOVIE.CORE.DTOs.User;
using SLYMOVIE.CORE.Interfaces.Movie;

namespace SLYMOVIE.APPLICATION.UserService
{
    public interface IUserService
    {
        Task<ResponseModel<string>> RegisterAsync(UserDTO dTO);
        Task<ResponseModel<string>> LoginAsync(UserDTO dTO);
    }

    public class UserService : IUserService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        public UserService(IUnitOfWork unitOfWork, IJwtService jwtService)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
        }
        public async Task<ResponseModel<string>> RegisterAsync(UserDTO userDTO)
        {
            var response = new ResponseModel<string>() { IsSuccess = false, Message = "invalid input" };
            try
            {
                if (string.IsNullOrEmpty(userDTO.Username) || string.IsNullOrWhiteSpace(userDTO.Phone))
                    return response;
                if (await _unitOfWork.Users.Queryable().AsNoTracking().AnyAsync(u => u.Username == userDTO.Username || u.Phone == userDTO.Phone))
                {
                    response.Message = "Username Or Phone already exists.";
                    return response;
                }
                var user = new User
                {
                    Username = userDTO.Username,
                    Phone = userDTO.Phone
                };
                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.CompleteAsync();
                var token = _jwtService.GenerateToken(user);
                response.IsSuccess = true;
                response.Message = "User registered successfully.";
                response.Data = token;
                return response;

            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.IsSuccess = false;
                return response;
            }
        }
        public async Task<ResponseModel<string>> LoginAsync(UserDTO userDTO)
        {
            var response = new ResponseModel<string>() { IsSuccess = false, Message = "invalid input" };
            try
            {
                if (string.IsNullOrEmpty(userDTO.Username) || string.IsNullOrWhiteSpace(userDTO.Phone))
                    return response;
                var user = await _unitOfWork.Users.Queryable().AsNoTracking().FirstOrDefaultAsync(x => x.Username == userDTO.Username && x.Phone == userDTO.Phone);

                if (user == null)
                {
                    response.Message = "Invalid username or Phone.";
                    return response;
                }
                var token = _jwtService.GenerateToken(user);
                response.IsSuccess = true;
                response.Message = "User logged in successfully.";
                response.Data = token;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.IsSuccess = false;
                return response;
            }
        }
    }
}
