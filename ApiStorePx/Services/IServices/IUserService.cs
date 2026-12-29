using ApiStorePx.Response;

namespace ApiStorePx.Services.IServices
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllAsync(int currentUserId);
        Task DeleteAsync(int id, int currentUserId);
    }
}
