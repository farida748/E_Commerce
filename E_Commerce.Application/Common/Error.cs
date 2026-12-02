using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace E_Commerce.Application.Common
{
    

    public sealed record Error(string Code, string Description, ErrorType ErrorType = ErrorType.Failure)
    {
        public static Error Failure(string code ="General.Failure", string description="An error occurred.")
            => new(code, description, ErrorType.Failure);

        public static Error Validation(string code ="General.Validation", string description="A validation error occurred.")
            => new(code, description, ErrorType.Validation);

        public static Error NotFound(string code ="General.NotFound", string description="The requested resource was not found.")
            => new(code, description, ErrorType.NotFound);

        public static Error Conflict(string code ="General.Conflict", string description="A conflict occurred.")
            => new(code, description, ErrorType.Conflict);

        public static Error Unauthorized(string code ="General.Unauthorized", string description="The request is not authorized.")
            => new(code, description, ErrorType.Unauthorized);

        public static Error Forbidden(string code ="General.Forbidden", string description="The request is forbidden.")
            => new(code, description, ErrorType.Forbidden);

        public static Error InvalidCredentials(string code ="General.InvalidCredentials", string description="The provided credentials are invalid.")
            => new(code, description, ErrorType.InvalidCredentials);
    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    {
        Failure = 0,
        Validation = 1,
        NotFound = 2,
        Conflict = 3,
        Unauthorized = 4,
        Forbidden = 5,
        InvalidCredentials = 6
    }
}
    

