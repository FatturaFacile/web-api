// <copyright file="ListPortalDeliveryNotesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="ListPortalDeliveryNotesQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="notes">The delivery note repository.</param>
/// <param name="gridQuery">The grid query engine.</param>
public sealed class ListPortalDeliveryNotesQueryHandler(
    PortalTokenService tokenService,
    IRepository<DeliveryNote> notes,
    IGridQuery gridQuery)
    : IRequestHandler<ListPortalDeliveryNotesQuery, GridResult<PortalDeliveryNoteDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PortalDeliveryNoteDto>> Handle(ListPortalDeliveryNotesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PortalDeliveryNoteDto>> HandleCoreAsync(ListPortalDeliveryNotesQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);

        var query = notes.Query()
            .Where(n => n.ContactId == session.ContactId)
            .OrderByDescending(n => n.Date)
            .ThenByDescending(n => n.CreatedAt)
            .ThenBy(n => n.Id);

        var result = await gridQuery.ExecuteAsync(
            query,
            PortalDeliveryNoteListing.Columns,
            request.Grid,
            rows => rows.Select(n => new PortalDeliveryNoteDto(
                n.Id,
                n.DdtNumber,
                n.SalesOrderId,
                n.Date,
                n.PackagesCount,
                n.ShippingStatus,
                n.ShippedAt,
                n.DeliveredAt,
                new PortalDeliveryNoteShipmentDto(n.CarrierName, n.TrackingNumber, TrackingUrl: null))),
            cancellationToken).ConfigureAwait(false);

        return result.Map(dto => dto with
        {
            Shipment = dto.Shipment with
            {
                TrackingUrl = CarrierTrackingUrl.For(dto.Shipment.CarrierName, dto.Shipment.TrackingNumber),
            },
        });
    }
}
