// <copyright file="RequisitionOneClickTokens.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Text;
using System.Text.Json;
using FatturaFacile.Application.Reports.Links;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Issues and reads the signed tokens of the one-click approval links (Laravel "Mod006ApprovalWorkflowAdapter": the encoded
/// payload, a dot and its HMAC-SHA256). The signature uses the key of the signed links of the platform.
/// </summary>
/// <param name="signer">The link signer.</param>
public sealed class RequisitionOneClickTokens(ReportLinkSigner signer)
{
    private const string Scope = "requisition-one-click/";

    private const string SignaturePrefix = "?" + ReportLinkSigner.SignatureParameter + "=";

    /// <summary>
    /// Signs a payload.
    /// </summary>
    /// <param name="payload">The payload.</param>
    /// <returns>The token.</returns>
    public string Issue(RequisitionOneClickPayload payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        var encoded = Base64Url.EncodeToString(JsonSerializer.SerializeToUtf8Bytes(payload));
        var signed = signer.Sign(Scope + encoded);
        var signature = signed[(signed.IndexOf(SignaturePrefix, StringComparison.Ordinal) + SignaturePrefix.Length)..];
        return encoded + "." + signature;
    }

    /// <summary>
    /// Reads a token whose signature is valid; the expiry is left to the caller.
    /// </summary>
    /// <param name="token">The token.</param>
    /// <returns>The payload, or <see langword="null"/> when the token is malformed or altered.</returns>
    public RequisitionOneClickPayload? Read(string? token)
    {
        var parts = (token ?? string.Empty).Trim().Split('.');
        if (parts.Length != 2 || parts[0].Length == 0
            || !signer.IsValid(Scope + parts[0], [new KeyValuePair<string, string>(ReportLinkSigner.SignatureParameter, parts[1])]))
        {
            return null;
        }

        // The signature proves that this platform wrote the content.
        return JsonSerializer.Deserialize<RequisitionOneClickPayload>(Base64Url.DecodeFromChars(parts[0]));
    }
}
