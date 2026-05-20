using GreenCarWash.DTO;

namespace GreenCarWash.Services.Interfaces
{
    public interface IReviewService
    {
        Task<ReviewResponseDto> SubmitReviewAsync(ReviewRequestDto dto);
        Task<IEnumerable<ReviewResponseDto>> GetReviewsByWasherAsync(int washerId);
    }
}
