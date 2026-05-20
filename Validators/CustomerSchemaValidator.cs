using GreenCarWash.DTO;
using System.Text.RegularExpressions;

namespace GreenCarWash.Validators
{
    /// <summary>
    /// Validates CustomerRegisterRequestDto fields before passing to the service layer.
    /// </summary>
    public class CustomerSchemaValidator
    {
        public ValidationResult Validate(CustomerRegisterRequestDto dto)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.FirstName) || dto.FirstName.Length > 100)
                result.Errors.Add("Name is required and must not exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(dto.LastName) || dto.LastName.Length > 100)
                result.Errors.Add("Last name is required and must not exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(dto.Email) ||
                !Regex.IsMatch(dto.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                result.Errors.Add("A valid and unique email address is required.");

            if (string.IsNullOrWhiteSpace(dto.Phone) || !Regex.IsMatch(dto.Phone, @"^\d{10}$"))
                result.Errors.Add("Phone number must be exactly 10 digits.");

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
                result.Errors.Add("Password must be at least 8 characters.");

            return result;
        }
    }
}
