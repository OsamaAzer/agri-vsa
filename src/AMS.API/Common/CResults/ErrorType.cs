namespace AMS.API.Common.CResults;

public enum ErrorType
{
    Validation,
    NotFound,
    Unauthorized,
    Forbidden,
    Conflict,
    Unexpected,
    Failure,
    InternalServerError
}