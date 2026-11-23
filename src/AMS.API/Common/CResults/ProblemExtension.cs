namespace AMS.API.Common.CResults
{
    public static class ProblemExtension
    {
        public static IResult ToProblem(this List<Error> errors)
        {
            if (errors.Count == 0)
                return Results.Problem();

            if (errors.All(e => e.Type == ErrorType.Validation))
                return ValidationProblem(errors);

            return Problem(errors.First());
        }
        public static IResult Problem(Error error)
        {
            var statusCode = error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };
            return Results.Problem(statusCode: statusCode, title: error.Description);
        }

        public static IResult ValidationProblem(List<Error> errors)
        {
            var errorDictionary = errors
                .ToDictionary(e => e.Code, e => new[] { e.Description });

            var problemDetails = new ValidationProblemDetails(errorDictionary)
            {
                Status = StatusCodes.Status400BadRequest
            };

            return Results.Json(problemDetails, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
