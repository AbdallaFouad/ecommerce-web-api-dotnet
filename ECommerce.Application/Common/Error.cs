using System.Text.Json.Serialization;

namespace ECommerce.Application.Common
{
    public sealed record Error(string Code, ErrorType ErrorType = ErrorType.Failure)
    {
        public static Error Failure(string code = "General.Failure", string description = "General Failure has occurred.") => new Error(code, ErrorType.Failure);
        public static Error Validation(string code = "General.Validation", string description = "Validation failed.") => new Error(code, ErrorType.Validation);
        public static Error NotFound(string code = "General.NotFound", string description = "Resource not found.") => new Error(code, ErrorType.NotFound);
        public static Error Conflict(string code = "General.Conflict", string description = "Conflict occurred.") => new Error(code, ErrorType.Conflict);
        public static Error UnAuthorized(string code = "General.UnAuthorized", string description = "Unauthorized.") => new Error(code, ErrorType.UnAuthorized);
        public static Error Forbidden(string code = "General.Forbidden", string description = "Forbidden.") => new Error(code, ErrorType.Forbidden);

        public static Error InvalidCredentials(string code = "General.InvalidCredentials", string description = "Invalid credentials provided.") => new Error(code, ErrorType.InvalidCredentials);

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