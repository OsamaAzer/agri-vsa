namespace AMS.API.Common.CResults.Abstractions;

public interface IResult
{
    public List<Error>? Errors { get; }
    public bool IsSuccess { get; }
}

public interface IResult<TValue> : IResult
{
    public TValue? Value { get; }
}
