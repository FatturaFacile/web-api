// <copyright file="ArubaWebhookCall.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A call of Aruba to the webhook.</summary>
/// <param name="Secret">The secret the call carries.</param>
/// <param name="Body">The body, as text.</param>
/// <param name="Fields">The fields of the body, as text.</param>
/// <param name="Headers">The headers that are safe to keep.</param>
/// <param name="SourceIp">The address the call came from.</param>
public sealed record ArubaWebhookCall(
    string? Secret,
    string Body,
    IReadOnlyDictionary<string, string?> Fields,
    IReadOnlyDictionary<string, string?> Headers,
    string? SourceIp);
