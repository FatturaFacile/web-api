// <copyright file="OmniWebhookCall.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A provider callback as received.</summary>
/// <param name="Body">The raw body the signature covers.</param>
/// <param name="Headers">The request headers, looked up without case.</param>
/// <param name="RequestUrl">The public address that was called (Twilio signs it).</param>
/// <param name="PublicBase">The public address of the API.</param>
public sealed record OmniWebhookCall(ReadOnlyMemory<byte> Body, IReadOnlyDictionary<string, string> Headers, string RequestUrl, Uri PublicBase)
{
    /// <summary>Keeps the body and the signatures out of logs.</summary>
    /// <returns>The type name.</returns>
    public override string ToString() => nameof(OmniWebhookCall);
}
