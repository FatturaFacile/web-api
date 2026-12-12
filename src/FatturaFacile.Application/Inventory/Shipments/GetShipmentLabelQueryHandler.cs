// <copyright file="GetShipmentLabelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Handles <see cref="GetShipmentLabelQuery"/> (the legacy "ShippingController::label"): a PDF or PNG label is stored as base64 and is
/// returned as the file it is, a ZPL label as text with a file name, any other label as an HTML page.
/// </summary>
/// <param name="shipments">The shipments.</param>
public sealed class GetShipmentLabelQueryHandler(IRepository<Shipment> shipments) : IRequestHandler<GetShipmentLabelQuery, ShipmentLabelDto>
{
    /// <inheritdoc/>
    public Task<ShipmentLabelDto> Handle(GetShipmentLabelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static byte[] Decode(string content)
    {
        var bytes = new byte[content.Length];
        return Convert.TryFromBase64String(content, bytes, out var written) ? bytes[..written] : [];
    }

    private async Task<ShipmentLabelDto> HandleCoreAsync(GetShipmentLabelQuery request, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Shipment), request.Id);
        var content = shipment.LabelContent ?? string.Empty;
        return shipment.LabelFormat switch
        {
            "pdf" => new ShipmentLabelDto("application/pdf", Decode(content), FileName: null),
            "png" => new ShipmentLabelDto("image/png", Decode(content), FileName: null),
            "zpl" => new ShipmentLabelDto("text/plain; charset=UTF-8", Encoding.UTF8.GetBytes(content), $"label-{shipment.ShipmentNumber}.zpl"),
            _ => new ShipmentLabelDto("text/html; charset=UTF-8", Encoding.UTF8.GetBytes(content), FileName: null),
        };
    }
}
