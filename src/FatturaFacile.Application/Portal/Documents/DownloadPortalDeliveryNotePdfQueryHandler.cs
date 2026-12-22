// <copyright file="DownloadPortalDeliveryNotePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="DownloadPortalDeliveryNotePdfQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="notes">The delivery note repository.</param>
/// <param name="renderer">The delivery note PDF renderer.</param>
public sealed class DownloadPortalDeliveryNotePdfQueryHandler(
    PortalTokenService tokenService,
    IRepository<DeliveryNote> notes,
    PortalDeliveryNotePdfRenderer renderer)
    : IRequestHandler<DownloadPortalDeliveryNotePdfQuery, PortalPdfFileDto>
{
    /// <inheritdoc/>
    public Task<PortalPdfFileDto> Handle(DownloadPortalDeliveryNotePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalPdfFileDto> HandleCoreAsync(DownloadPortalDeliveryNotePdfQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var note = await notes.GetByIdAsync(request.DeliveryNoteId, cancellationToken).ConfigureAwait(false);
        if (note is null || note.ContactId != session.ContactId)
        {
            throw PortalErrors.ResourceNotFound("Delivery note not found.");
        }

        _ = await tokenService.LogActivityAsync(
            session,
            "delivery_note_downloaded",
            subjectType: "delivery_note",
            subjectId: note.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await renderer.RenderAsync(note, cancellationToken).ConfigureAwait(false);
    }
}
