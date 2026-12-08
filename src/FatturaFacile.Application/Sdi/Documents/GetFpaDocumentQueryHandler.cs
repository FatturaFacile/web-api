// <copyright file="GetFpaDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Handles <see cref="GetFpaDocumentQuery"/>.
/// </summary>
/// <param name="documents">The envelopes.</param>
/// <param name="notifications">The receipts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetFpaDocumentQueryHandler(IRepository<FpaDocument> documents, IRepository<SdiReceiptNotification> notifications, IMapper mapper)
    : IRequestHandler<GetFpaDocumentQuery, FpaDocumentDetailDto>
{
    /// <inheritdoc />
    public Task<FpaDocumentDetailDto> Handle(GetFpaDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FpaDocumentDetailDto> HandleCoreAsync(GetFpaDocumentQuery request, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FpaDocument), request.Id);
        var rows = await notifications.ListAsync(n => n.FpaDocumentId == document.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<FpaDocumentDetailDto>(document) with
        {
            Notifications = [.. rows.OrderBy(n => n.ReceivedAt).ThenBy(n => n.Id).Select(mapper.Map<FpaNotificationDto>)],
        };
    }
}
