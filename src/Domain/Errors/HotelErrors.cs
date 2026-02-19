using SharedKernel;

namespace Domain.Errors;

/// <summary>
/// Provides static methods for generating standardized error messages related to hotel operations.
/// </summary>
/// <remarks>Use these methods to create consistent error responses when hotel-related operations fail, such as
/// when a hotel is not found or when required fields are missing. This class is intended to centralize error message
/// creation for hotel domain logic.</remarks>
public static class HotelErrors
{
    public static Error NotFound(Guid hotelId) => Error.NotFound(
        "Hotel.NotFound",
        $"Hotel with the Id = '{hotelId}' was not found");
    public static Error IsRequired(string name) => Error.NotFound(
        "Hotel.IsRequired",
        $"Field'{name}' is required");
}
