using System.Text.Json.Serialization;

namespace ECommerce.Application.Common
{
    public sealed record Error(string Code, string Description, ErrorType ErrorType = ErrorType.Failure)
    {
        public static Error Failure(string code = "General.Failure", string description = "General Failure has occurred.") => new Error(code, description, ErrorType.Failure);
        public static Error Validation(string code = "General.Validation", string description = "Validation failed.") => new Error(code, description, ErrorType.Validation);
        public static Error NotFound(string code = "General.NotFound", string description = "Resource not found.") => new Error(code, description, ErrorType.NotFound);
        public static Error Conflict(string code = "General.Conflict", string description = "Conflict occurred.") => new Error(code, description, ErrorType.Conflict);
        public static Error UnAuthorized(string code = "General.UnAuthorized", string description = "Unauthorized.") => new Error(code, description, ErrorType.UnAuthorized);
        public static Error Forbidden(string code = "General.Forbidden", string description = "Forbidden.") => new Error(code, description, ErrorType.Forbidden);

        public static Error InvalidCredentials(string code = "General.InvalidCredentials", string description = "Invalid credentials provided.") => new Error(code, description, ErrorType.InvalidCredentials);

    }


    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    {
        Failure,
        Validation,
        NotFound,
        Conflict,
        UnAuthorized,
        Forbidden,
        InvalidCredentials,
    }
}