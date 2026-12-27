// <copyright file="OaiGatewayReply.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The answer of a call.</summary>
/// <param name="Status">The HTTP status, 0 when the service was not reached.</param>
/// <param name="Body">The decoded JSON object, when there is one.</param>
/// <param name="Attempts">The number of attempts.</param>
/// <param name="DurationMs">The duration.</param>
public sealed record OaiGatewayReply(int Status, JsonObject? Body, int Attempts, int DurationMs)
{
    /// <summary>Gets the bytes of a successful answer to a call that asked for a file.</summary>
    public ReadOnlyMemory<byte> Content { get; init; }

    /// <summary>Gets a value indicating whether the service accepted the call.</summary>
    public bool IsSuccess => Status is >= 200 and < 300
        && !(Body?["success"] is JsonValue value && value.TryGetValue<bool>(out var success) && !success);

    /// <summary>Gets the "data" object of the envelope, empty when it is not an object.</summary>
    public JsonObject Record => Body?["data"] as JsonObject ?? [];

    /// <summary>Gets the error message of the service, or a generic one.</summary>
    public string ErrorMessage => Text("message") ?? Text("error")
        ?? (Status == 0 ? "The OpenAPI.com Invoice API cannot be reached." : "HTTP " + Status.ToString(System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>Gets the error code of the service.</summary>
    public string? ErrorCode => Body?["error"] is JsonValue value ? value.ToString() : null;

    /// <summary>Lists the objects of the "data" list of the envelope.</summary>
    /// <returns>The objects.</returns>
    public IReadOnlyList<JsonObject> Records() => Body?["data"] is JsonArray list ? [.. list.OfType<JsonObject>()] : [];

    private string? Text(string name) =>
        Body?[name] is JsonValue value && value.TryGetValue<string>(out var text) && text.Length > 0 ? text : null;
}
