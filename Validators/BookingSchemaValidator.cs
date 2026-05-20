using GreenCarWash.DTO;

namespace GreenCarWash.Validators
{
    /// <summary>
    /// Validates BookingRequestDto and ScheduleBookingRequestDto fields
    /// before passing to the service layer.
    /// </summary>
    public class BookingSchemaValidator
    {
        public ValidationResult Validate(BookingRequestDto dto)
        {
            var result = new ValidationResult();

            if (dto.CustomerId <= 0)
                result.Errors.Add("CustomerId is required and must be a valid positive integer.");

            if (dto.CarId <= 0)
                result.Errors.Add("CarId is required and must be a valid positive integer.");

            if (dto.PackageId <= 0)
                result.Errors.Add("PackageId must reference an active service package.");

            if (string.IsNullOrWhiteSpace(dto.Location))
                result.Errors.Add("Location is required.");

            // Extra check when scheduling
            if (dto is ScheduleBookingRequestDto scheduled && scheduled.ScheduledDate <= DateTime.UtcNow)
                result.Errors.Add("Scheduled date must be a future date.");

            return result;
        }
    }
}
