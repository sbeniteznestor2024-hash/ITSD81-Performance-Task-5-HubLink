using System;

namespace HubLink.Services;

public enum ApiFailureKind
{
    Configuration,
    Unreachable,
    Timeout,
    HttpError,
    InvalidResponse
}

public class ShipmentApiException : Exception
{
    public ApiFailureKind Kind { get; }

    public ShipmentApiException(ApiFailureKind kind, string message, Exception? inner = null)
        : base(message, inner)
    {
        Kind = kind;
    }
}
