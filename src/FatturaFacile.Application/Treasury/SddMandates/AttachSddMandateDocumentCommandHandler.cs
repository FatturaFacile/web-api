// <copyright file="AttachSddMandateDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Stores the file and logs it.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="store">The mandate reader and log.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="files">The file store.</param>
public sealed class AttachSddMandateDocumentCommandHandler(IRepository<SddMandate> mandates, SddMandateStore store, IUnitOfWork unitOfWork, ITreasuryFileStore files) : IRequestHandler<AttachSddMandateDocumentCommand, SddMandateDto>
{
    /// <inheritdoc/>
    public Task<SddMandateDto> Handle(AttachSddMandateDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddMandateDto> HandleCoreAsync(AttachSddMandateDocumentCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var document = request.Document!;
        var name = TreasuryUploadRules.SafeName(document.FileName);
        var path = $"sdd/mandates/{mandate.TenantId:N}/{mandate.Id:N}-{name}";
        await files.SaveAsync(path, document.Content, cancellationToken).ConfigureAwait(false);
        mandate.DocumentName = name;
        mandate.DocumentPath = path;
        await store.LogAsync(mandate, SddMandateEventTypes.DocumentAttached, new { name }, cancellationToken).ConfigureAwait(false);
        mandates.Update(mandate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
