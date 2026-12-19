// <copyright file="SignedDocumentInspector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Xml;
using FatturaFacile.Application.ElectronicSignature;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>
/// Reads the signatures of a PDF (PAdES), of a CMS message (p7m, p7s, p7: CAdES) or of an XML document (XAdES) and checks their
/// integrity and the chain of the signer against the trust anchors. Revocation (CRL, OCSP) and the qualified status of the certificate
/// are not checked.
/// </summary>
public sealed class SignedDocumentInspector : ISignedDocumentInspector
{
    /// <inheritdoc/>
    public SignedDocumentInspection Inspect(ReadOnlyMemory<byte> content, string format, IReadOnlyCollection<byte[]> anchors, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(format);
        ArgumentNullException.ThrowIfNull(anchors);
        using var trust = new TrustAnchorSet(anchors);
        var bytes = content.ToArray();
        try
        {
            IReadOnlyList<InspectedSignature> signatures;
            switch (format)
            {
                case SignedDocumentFormats.Pades:
                    if (!PdfSignatureReader.LooksLikePdf(bytes))
                    {
                        return Unreadable("The file is not a PDF document.");
                    }

                    signatures = PdfSignatureReader.Read(bytes, trust, now);
                    break;
                case SignedDocumentFormats.Cades:
                    signatures = CmsSignatureReader.Read(bytes, detachedContent: null, trust, now);
                    break;
                default:
                    signatures = XmlSignatureReader.Read(bytes, trust, now);
                    break;
            }

            return new SignedDocumentInspection(signatures, Error: null);
        }
        catch (Exception exception) when (exception is CryptographicException or XmlException)
        {
            return Unreadable(string.Equals(format, SignedDocumentFormats.Xades, StringComparison.Ordinal)
                ? "The file is not a well formed XML document."
                : "The file is not a CMS signed message.");
        }
    }

    private static SignedDocumentInspection Unreadable(string error) => new([], error);
}
