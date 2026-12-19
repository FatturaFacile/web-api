// <copyright file="SignatureBiometricVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Seals the pen vectors of a graphometric signature (eIDAS art. 26, Italian CAD art. 20-21). They are the biometric evidence: they
/// are protected with the key ring of the platform and bound to the SHA-256 of the document and to the signer, so the evidence
/// cannot be moved to another document or signer. Only a forensic examiner with the key can read the vectors back; they are never
/// returned by the API.
/// </summary>
/// <param name="secrets">The protector of secrets.</param>
public sealed class SignatureBiometricVault(ISecretProtector secrets)
{
    /// <summary>Seals a capture.</summary>
    /// <param name="recipientId">The signer.</param>
    /// <param name="documentSha256">The document the capture is bound to.</param>
    /// <param name="capturedAt">When the capture was made.</param>
    /// <param name="canvas">The writing area.</param>
    /// <param name="device">The device.</param>
    /// <param name="strokes">The samples of the pen.</param>
    /// <returns>The sealed blob.</returns>
    public string Seal(Guid recipientId, string documentSha256, DateTime capturedAt, GraphometricCanvas canvas, GraphometricDevice? device, IReadOnlyList<GraphometricPoint> strokes)
    {
        var payload = new SealedCapture
        {
            Recipient = recipientId.ToString("D", CultureInfo.InvariantCulture),
            DocumentSha256 = documentSha256,
            CapturedAt = capturedAt,
            Canvas = canvas,
            Device = device,
            Strokes = strokes,
        };
        return secrets.Protect(JsonSerializer.Serialize(payload));
    }

    /// <summary>Opens a sealed capture, for a forensic examination.</summary>
    /// <param name="sealedBlob">The sealed blob.</param>
    /// <param name="recipientId">The signer the evidence was sealed for.</param>
    /// <param name="documentSha256">The document the evidence was sealed for.</param>
    /// <returns>The samples of the pen.</returns>
    /// <exception cref="InvalidOperationException">The blob is not valid or was sealed for another document or signer.</exception>
    public IReadOnlyList<GraphometricPoint> Open(string sealedBlob, Guid recipientId, string documentSha256)
    {
        ArgumentNullException.ThrowIfNull(sealedBlob);
        var payload = JsonSerializer.Deserialize<SealedCapture>(secrets.Unprotect(sealedBlob));
        var bound = payload is not null
            && string.Equals(payload.Recipient, recipientId.ToString("D", CultureInfo.InvariantCulture), StringComparison.Ordinal)
            && string.Equals(payload.DocumentSha256, documentSha256, StringComparison.Ordinal);
        return bound
            ? payload!.Strokes
            : throw new InvalidOperationException("The biometric evidence does not belong to this document and signer.");
    }

    private sealed class SealedCapture
    {
        [JsonPropertyName("recipient")]
        public string Recipient { get; set; } = string.Empty;

        [JsonPropertyName("document_sha256")]
        public string DocumentSha256 { get; set; } = string.Empty;

        [JsonPropertyName("captured_at")]
        public DateTime CapturedAt { get; set; }

        [JsonPropertyName("canvas")]
        public GraphometricCanvas? Canvas { get; set; }

        [JsonPropertyName("device")]
        public GraphometricDevice? Device { get; set; }

        [JsonPropertyName("strokes")]
        public IReadOnlyList<GraphometricPoint> Strokes { get; set; } = [];
    }
}
