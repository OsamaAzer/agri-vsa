namespace AMS.API.Common.CResults;

public readonly record struct Error
{
    public string Code { get; }
    public string Description { get; }
    public ErrorType Type { get; }

    public Error(string code, string description, ErrorType type)
    {
        Code = code;
        Description = description;
        Type = type;
    }

    public static Error Validation(string code = nameof(Validation), string description = "Validation error") => new(code, description, ErrorType.Validation);

    public static Error NotFound(string code = nameof(NotFound), string description = "Resource not found") => new(code, description, ErrorType.NotFound);

    public static Error Unauthorized(string code = nameof(Unauthorized), string description = "Unauthorized access") => new(code, description, ErrorType.Unauthorized);

    public static Error Forbidden(string code = nameof(Forbidden), string description = "Forbidden access") => new(code, description, ErrorType.Forbidden);

    public static Error Conflict(string code = nameof(Conflict), string description = "Conflict error") => new(code, description, ErrorType.Conflict);

    public static Error Unexpected(string code = nameof(Unexpected), string description = "Unexpected error") => new(code, description, ErrorType.Unexpected);

    public static Error Failure(string code = nameof(Failure), string description = "Operation failed") => new(code, description, ErrorType.Failure);

    public static Error InternalServerError(string code = nameof(InternalServerError), string description = "Internal server error") => new(code, description, ErrorType.InternalServerError);

    public static Error Create(string code, string description, ErrorType type) => new(code, description, type);
}
