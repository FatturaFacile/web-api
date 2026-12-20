// <copyright file="SignDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="SignDocumentCommand"/>: the current file of a document the caller may see is hashed and signed, with the seal of the
/// platform or with the certificate of the company.
/// </summary>
/// <param name="signatures">The signatures.</param>
/// <param name="settings">The signing settings.</param>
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
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignDocumentCommandHandler(
    IRepository<DocumentSignature> signatures,
    IRepository<DocumentSigningSetting> settings,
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
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SignDocumentCommand, DocumentSignatureDto>
{
    /// <inheritdoc/>
    public Task<DocumentSignatureDto> Handle(SignDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentSignatureDto> HandleCoreAsync(SignDocumentCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var documentId = request.DocumentId!.Value;
        var viewer = await dmsAccess.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(documentId, viewer, cancellationToken).ConfigureAwait(false);
        var number = document.CurrentVersion;
        var version = (await versions.ListAsync(v => v.DocumentId == documentId && v.VersionNumber == number, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DmsDocumentErrors.FileNotFound();
        var file = await reader.ReadAsync(version, cancellationToken).ConfigureAwait(false);
        var sha256 = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span));
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var setting = rows.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).FirstOrDefault();
        var signature = new DocumentSignature
        {
            DocumentType = PreservationDocumentClasses.Document,
            DocumentId = documentId,
            ContentSha256 = sha256,
        };
        if (string.Equals(setting?.Driver, SigningDrivers.Cades, StringComparison.Ordinal))
        {
            SignWithCertificate(signature, setting!, file.Content);
        }
        else
        {
            var tenantId = tenant.TenantId ?? throw new InvalidOperationException("Signing needs a tenant.");
            signature.Driver = SigningDrivers.Local;
            signature.Format = SigningFormats.LocalSeal;
            signature.Signature = secrets.Protect(LocalSealPayload.Build(tenantId, documentId, sha256));
        }

        await signatures.AddAsync(signature, cancellationToken).ConfigureAwait(false);
        await audit.AppendSignatureAsync(
            TrustAudit.DocumentSigned,
            signature,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["document_id"] = documentId, ["driver"] = signature.Driver, ["content_sha256"] = sha256 },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DocumentSignatureDto>(signature) with { CreatedAt = clock.UtcNow };
    }

    private void SignWithCertificate(DocumentSignature signature, DocumentSigningSetting setting, ReadOnlyMemory<byte> content)
    {
        if (string.IsNullOrEmpty(setting.Certificate) || string.IsNullOrEmpty(setting.PrivateKey))
        {
            throw TrustErrors.SigningNotConfigured();
        }

        if (setting.CertificateExpiresAt is { } expiry && expiry <= clock.UtcNow)
        {
            throw TrustErrors.CertificateExpired();
        }

        try
        {
            var passphrase = string.IsNullOrEmpty(setting.Passphrase) ? null : secrets.Unprotect(setting.Passphrase);
            signature.Signature = engine.SignDetached(content, secrets.Unprotect(setting.Certificate), secrets.Unprotect(setting.PrivateKey), passphrase);
        }
        catch (Exception exception) when (exception is DocumentSigningException or CryptographicException)
        {
            throw TrustErrors.SigningNotConfigured();
        }

        signature.Driver = SigningDrivers.Cades;
        signature.Format = SigningFormats.CmsDetached;
    }
}
