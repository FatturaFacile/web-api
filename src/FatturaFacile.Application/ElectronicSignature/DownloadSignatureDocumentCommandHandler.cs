// <copyright file="DownloadSignatureDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ElectronicSignature;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="DownloadSignatureDocumentCommand"/>.</summary>
/// <param name="finder">The envelope finder.</param>
/// <param name="storage">The document storage.</param>
/// <param name="certificate">The certificate writer.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="currentUser">The current user.</param>
public sealed class DownloadSignatureDocumentCommandHandler(
    SignatureEnvelopeFinder finder,
    SignatureStorage storage,
    SignatureCertificateWriter certificate,
    SignatureAuditTrail audit,
    ICurrentUserService currentUser)
    : IRequestHandler<DownloadSignatureDocumentCommand, SignatureFile>
{
    /// <inheritdoc/>
    public Task<SignatureFile> Handle(DownloadSignatureDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureFile> HandleCoreAsync(DownloadSignatureDocumentCommand request, CancellationToken cancellationToken)
    {
        var envelope = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var name = SignatureDocuments.Slug(envelope.Title);
        var format = envelope.DocumentFormat;
        var file = request.Kind switch
        {
            "original" => new SignatureFile(await storage.OriginalAsync(envelope, cancellationToken).ConfigureAwait(false), SignatureDocuments.ContentType(format), $"{name}.{SignatureDocuments.OriginalExtension(format)}"),
            "signed" => new SignatureFile(await storage.SignedAsync(envelope, cancellationToken).ConfigureAwait(false), SignatureDocuments.ContentType(format), $"{name}-signed.{SignatureDocuments.Extension(format)}"),
            "certificate" => new SignatureFile(await certificate.RenderAsync(envelope, cancellationToken).ConfigureAwait(false), "application/pdf", $"{name}-certificate.pdf"),
            _ => throw SignatureErrors.DocumentNotFound(),
        };
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.DocumentDownloaded,
            SignatureAuditActor.User(currentUser.UserId, request.Ip, request.UserAgent),
            recipientId: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["kind"] = request.Kind },
            documentSha256: null,
            cancellationToken).ConfigureAwait(false);
        return file;
    }
}
