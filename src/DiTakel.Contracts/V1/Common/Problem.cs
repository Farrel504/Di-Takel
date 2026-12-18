namespace DiTakel.Contracts.V1.Common;

public sealed record Problem(string Type, string Title, int Status, string Code, string TraceId,
    IReadOnlyDictionary<string, string[]>? Errors = null);

