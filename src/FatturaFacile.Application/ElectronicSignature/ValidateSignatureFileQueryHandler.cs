// <copyright file="ValidateSignatureFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="ValidateSignatureFileQuery"/>.</summary>
/// <param name="lists">The trusted lists.</param>
/// <param name="inspector">The inspector of signed documents.</param>
/// <param name="clock">The clock.</param>
public sealed class ValidateSignatureFileQueryHandler(SignatureTrustLists lists, ISignedDocumentInspector inspector, TimeProvider clock)
    : IRequestHandler<ValidateSignatureFileQuery, SignatureValidationDto>
{
    /// <inheritdoc/>
    public Task<SignatureValidationDto> Handle(ValidateSignatureFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Verdict(SignedDocumentInspection inspection)
    {
        var signatures = inspection.Signatures;
        return (inspection.Error, signatures.Count) switch
        {
            (not null, _) => SignatureValidationStatuses.Unreadable,
            (_, 0) => SignatureValidationStatuses.NoSignature,
            _ when signatures.Any(s => string.Equals(s.Integrity, SignatureIntegrity.Invalid, StringComparison.Ordinal)) => SignatureValidationStatuses.Invalid,
            _ when signatures.All(s => string.Equals(s.Integrity, SignatureIntegrity.Valid, StringComparison.Ordinal) && s.TrustedBy is not null && s.CertificateValidAtSigning) => SignatureValidationStatuses.Valid,
            _ => SignatureValidationStatuses.Indeterminate,
        };
    }

    private static SignatureValidationSignerDto Describe(InspectedSignature signature) => new()
    {
        Subject = signature.Subject,
        Issuer = signature.Issuer,
        SerialNumber = signature.SerialNumber,
        Thumbprint = signature.Thumbprint,
        NotBefore = signature.NotBefore,
        NotAfter = signature.NotAfter,
        SigningTime = signature.SigningTime,
        Integrity = signature.Integrity,
        IntegrityMessage = signature.IntegrityMessage,
        Trusted = signature.TrustedBy is not null,
        TrustedBy = signature.TrustedBy,
        CertificateValidAtSigning = signature.CertificateValidAtSigning,
    };

    private async Task<SignatureValidationDto> HandleCoreAsync(ValidateSignatureFileQuery request, CancellationToken cancellationToken)
    {
        var content = request.File.GetValueOrDefault();
        var format = SignedDocumentFormats.FromFileName(request.FileName) ?? SignedDocumentFormats.Pades;
        var anchors = await lists.ValidAnchorsAsync(cancellationToken).ConfigureAwait(false);
        var inspection = inspector.Inspect(content, format, anchors, clock.GetUtcNow().UtcDateTime);
        return new SignatureValidationDto
        {
            FileName = Path.GetFileName(request.FileName) ?? string.Empty,
            Sha256 = SignatureDocuments.Sha256(content.Span),
            Format = format,
            Status = Verdict(inspection),
            Error = inspection.Error,
            TrustAnchors = anchors.Count,
            Signatures = [.. inspection.Signatures.Select(Describe)],
        };
    }
}
