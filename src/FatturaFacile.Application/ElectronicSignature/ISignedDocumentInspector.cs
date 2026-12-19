// <copyright file="ISignedDocumentInspector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Reads the signatures of a PDF, CMS or XML document and checks them against the trust anchors.</summary>
public interface ISignedDocumentInspector
{
    /// <summary>Inspects a document. Revocation is not checked and a certificate that is not issued by an anchor is reported as untrusted.</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <param name="format">The format, see <see cref="SignedDocumentFormats"/>.</param>
    /// <param name="anchors">The trust anchors, DER encoded certificates.</param>
    /// <param name="now">The current time, for a signature that states none.</param>
    /// <returns>The signatures that were found.</returns>
    public SignedDocumentInspection Inspect(ReadOnlyMemory<byte> content, string format, IReadOnlyCollection<byte[]> anchors, DateTime now);
}
