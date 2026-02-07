using KandyKaffe.Services.EmailAPI.Message;
using KandyKaffe.Services.EmailAPI.Models.Dto;

namespace KandyKaffe.Services.EmailAPI.Services
{
    public interface IEmailService
    {
        Task EmailCartAndLog(CartDto cartDto);
        Task RegisterUserEmailAndLog(string email);
        Task LogOrderPlaced(RewardsMessage rewardsMessage);
    }
}
