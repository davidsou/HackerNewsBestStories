using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerNewsBestStories.BuildingBlocks.Results;

public class OperationResult<T>
{
    public bool Success { get; init; }
    public string? Message { get; init; }
    public T? Data { get; init; }
    public IReadOnlyCollection<string> Errors { get; init; } = [];

    public static OperationResult<T> Ok(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message };

    public static OperationResult<T> Fail(string message, params string[] errors) =>
        new() { Success = false, Message = message, Errors = errors };
}

public class OperationResult : OperationResult<object>
{
    public static OperationResult Ok(string? message = null) =>
        new() { Success = true, Message = message };

    public new static OperationResult Fail(string message, params string[] errors) =>
        new() { Success = false, Message = message, Errors = errors };
}
