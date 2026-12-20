// <copyright file="VerifyDocumentSignatureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="VerifyDocumentSignatureCommand"/>: the seal or the CMS signature is checked, and so is whether the current file of the
/// document is still the file that was signed. The check is written in the audit ledger.
/// </summary>
/// <param name="signatures">The signatures.</param>
/// <param name="versions">The versions of the documents of the document manager.</param>
/// <param name="access">Who may do what.</param>
/// <param name="dmsAccess">The access rules of the document manager.</param>
/// <param name="finder">The document finder.</param>
/// <param name="reader">The file reader.</param>
/// <param name="engine">The signature engine.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyDocumentSignatureCommandHandler(
    IRepository<DocumentSignature> signatures,
    IRepository<DmsDocumentVersion> versions,
    TrustAccess access,
    DmsAccess dmsAccess,
    DmsDocumentFinder finder,
    DmsFileReader reader,
    IDocumentSignatureEngine engine,
    ISecretProtector secrets,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    TrustAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyDocumentSignatureCommand, DocumentSignatureVerificationDto>
{
    /// <inheritdoc/>
    public Task<DocumentSignatureVerificationDto> Handle(VerifyDocumentSignatureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentSignatureVerificationDto> HandleCoreAsync(VerifyDocumentSignatureCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var signature = await signatures.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.SignatureNotFound();
        var documentId = signature.DocumentId;
        var viewer = await dmsAccess.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(documentId, viewer, cancellationToken).ConfigureAwait(false);
        var number = document.CurrentVersion;
        var version = (await versions.ListAsync(v => v.DocumentId == documentId && v.VersionNumber == number, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DmsDocumentErrors.FileNotFound();
        var file = await reader.ReadAsync(version, cancellationToken).ConfigureAwait(false);
        var current = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span));
        var matches = string.Equals(current, signature.ContentSha256, StringComparison.Ordinal);
        var (intact, signer) = Check(signature, file.Content);
        var now = clock.UtcNow;
        await audit.AppendSignatureAsync(
            TrustAudit.SignatureVerified,
            signature,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["valid"] = intact && matches, ["signature_valid"] = intact, ["content_matches"] = matches },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new DocumentSignatureVerificationDto
        {
            Id = signature.Id,
            DocumentId = documentId,
            Driver = signature.Driver,
            Valid = intact && matches,
            SignatureValid = intact,
            ContentMatches = matches,
            SignedSha256 = signature.ContentSha256,
            CurrentSha256 = current,
            Signer = signer,
            SignedAt = signature.CreatedAt,
            VerifiedAt = now,
        };
    }

    private (bool Intact, string? Signer) Check(DocumentSignature signature, ReadOnlyMemory<byte> content)
    {
        if (string.Equals(signature.Driver, SigningDrivers.Cades, StringComparison.Ordinal))
        {
            var result = engine.VerifyDetached(content, signature.Signature);
            return (result.Valid, result.Signer);
        }

        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("Signing needs a tenant.");
        try
        {
            var expected = LocalSealPayload.Build(tenantId, signature.DocumentId, signature.ContentSha256);
            return (string.Equals(secrets.Unprotect(signature.Signature), expected, StringComparison.Ordinal), null);
        }
        catch (CryptographicException)
        {
            return (false, null);
        }
    }
}
