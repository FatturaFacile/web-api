// <copyright file="GetPublicSigningDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="GetPublicSigningDocumentQuery"/>.</summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="storage">The document storage.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetPublicSigningDocumentQueryHandler(SigningGate gate, SignatureStorage storage, SignatureAuditTrail audit, IUnitOfWork unitOfWork)
    : IRequestHandler<GetPublicSigningDocumentQuery, SignatureFile>
{
    /// <inheritdoc/>
    public Task<SignatureFile> Handle(GetPublicSigningDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureFile> HandleCoreAsync(GetPublicSigningDocumentQuery request, CancellationToken cancellationToken)
    {
        var link = await gate.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var (envelope, recipient) = (link.Envelope, link.Recipient);
        var signed = string.Equals(envelope.Status, SignatureEnvelopeStatuses.Completed, StringComparison.Ordinal) && envelope.SignedPath is not null;
        if (!signed && !SignatureEnvelopeStatuses.IsOpen(envelope.Status))
        {
            throw SignatureErrors.LinkClosed();
        }

        byte[] content;
        if (signed)
        {
            content = await storage.SignedAsync(envelope, cancellationToken).ConfigureAwait(false);
            _ = await audit.RecordAsync(
                envelope.Id,
                SignatureAuditEvents.DocumentDownloaded,
                SignatureAuditActor.Recipient(recipient.Id, request.Ip, request.UserAgent),
                recipient.Id,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["recipient_name"] = recipient.FullName },
                documentSha256: null,
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            content = await storage.WorkingAsync(envelope, cancellationToken).ConfigureAwait(false);
        }

        var extension = signed ? SignatureDocuments.Extension(envelope.DocumentFormat) : SignatureDocuments.OriginalExtension(envelope.DocumentFormat);
        var name = $"{SignatureDocuments.Slug(envelope.Title)}{(signed ? "-signed" : string.Empty)}.{extension}";
        return new SignatureFile(content, SignatureDocuments.ContentType(envelope.DocumentFormat), name);
    }
}
