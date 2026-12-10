// <copyright file="EcommerceException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// Raised by the shop drivers and the synchronisation when a shop cannot be reached, refuses a call or is not
/// configured. The reason identifies the failure and the context carries the values of the translated message.
/// </summary>
public sealed class EcommerceException : Exception
{
    /// <summary>The driver of the channel is not supported.</summary>
    public const string UnsupportedDriver = "unsupported_driver";

    /// <summary>The channel lacks a setting.</summary>
    public const string MissingConfiguration = "missing_configuration";

    /// <summary>The shop answered with an error status.</summary>
    public const string HttpError = "http_error";

    /// <summary>The shop answered with something that cannot be understood.</summary>
    public const string InvalidResponse = "invalid_response";

    /// <summary>The URL of the shop is not a public address.</summary>
    public const string InvalidUrl = "invalid_url";

    /// <summary>The shop could not be reached.</summary>
    public const string ConnectionFailed = "connection_failed";

    /// <summary>
    /// Initializes a new instance of the <see cref="EcommerceException"/> class.
    /// </summary>
    public EcommerceException()
        : this(InvalidResponse, new Dictionary<string, object?>(StringComparer.Ordinal))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EcommerceException"/> class with a message.
    /// </summary>
    /// <param name="message">The message.</param>
    public EcommerceException(string message)
        : base(message)
    {
        Reason = InvalidResponse;
        Context = new Dictionary<string, object?>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EcommerceException"/> class with a message and a cause.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public EcommerceException(string message, Exception? innerException)
        : base(message, innerException)
    {
        Reason = InvalidResponse;
        Context = new Dictionary<string, object?>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EcommerceException"/> class.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <param name="context">The values of the message.</param>
    public EcommerceException(string reason, IReadOnlyDictionary<string, object?> context)
        : base(Describe(reason, context))
    {
        Reason = reason;
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>Gets the machine-readable reason.</summary>
    public string Reason { get; }

    /// <summary>Gets the values interpolated in the translated message.</summary>
    public IReadOnlyDictionary<string, object?> Context { get; }

    /// <summary>Creates a failure with one context value.</summary>
    /// <param name="reason">The reason.</param>
    /// <param name="key">The name of the value.</param>
    /// <param name="value">The value.</param>
    /// <returns>The exception.</returns>
    public static EcommerceException Because(string reason, string key, object? value) =>
        new(reason, new Dictionary<string, object?>(StringComparer.Ordinal) { [key] = value });

    /// <summary>Creates a failure without context.</summary>
    /// <param name="reason">The reason.</param>
    /// <returns>The exception.</returns>
    public static EcommerceException Because(string reason) =>
        new(reason, new Dictionary<string, object?>(StringComparer.Ordinal));

    /// <summary>Converts the failure to the answer of a bad gateway.</summary>
    /// <returns>The upstream failure, with the translated code of the reason.</returns>
    public UpstreamFailureException ToUpstreamFailure() => new("ecommerce_" + Reason, Message, Context);

    private static string Describe(string reason, IReadOnlyDictionary<string, object?> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        string Value(string key) => context.TryGetValue(key, out var value) ? Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty : string.Empty;
        return reason switch
        {
            UnsupportedDriver => $"The e-commerce driver \"{Value("driver")}\" is not supported.",
            MissingConfiguration => $"The channel is missing a required setting: {Value("field")}.",
            HttpError => $"The shop answered {Value("status")} to {Value("operation")}.",
            InvalidUrl => "The URL must be a public http or https address.",
            ConnectionFailed => $"The shop could not be reached ({Value("operation")}).",
            _ => $"The shop returned a response that could not be understood ({Value("operation")}).",
        };
    }
}
