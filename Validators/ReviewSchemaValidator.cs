using GreenCarWash.DTO;

namespace GreenCarWash.Validators
{
    /// <summary>
    /// Validates ReviewRequestDto fields before passing to the service layer.
    /// </summary>
    public class ReviewSchemaValidator
    {
        public ValidationResult Validate(ReviewRequestDto dto)
        {
            var result = new ValidationResult();

            if (dto.BookingId <= 0)
                result.Errors.Add("BookingId is required and must be a valid positive integer.");

            if (dto.Rating < 1 || dto.Rating > 5)
                result.Errors.Add("Rating must be an integer between 1 and 5.");

            if (dto.Comment != null && dto.Comment.Length > 500)
                result.Errors.Add("Comment must not exceed 500 characters.");

            return result;
        }
    }
}
