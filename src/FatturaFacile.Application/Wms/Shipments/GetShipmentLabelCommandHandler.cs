// <copyright file="GetShipmentLabelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Renders the carrier label.
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="services">The carrier services.</param>
/// <param name="carriers">The carriers.</param>
/// <param name="numbering">The numbering.</param>
/// <param name="translator">The translator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetShipmentLabelCommandHandler(
    IRepository<WmsShipment> shipments,
    IRepository<CarrierService> services,
    IRepository<ShippingCarrier> carriers,
    ShipmentNumbering numbering,
    ITranslator translator,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetShipmentLabelCommand, ShipmentLabelFile>
{
    private static readonly string[] Printable = [WmsShipmentStatuses.Draft, WmsShipmentStatuses.Labelled, WmsShipmentStatuses.Manifested];

    /// <inheritdoc />
    public Task<ShipmentLabelFile> Handle(GetShipmentLabelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> CaptionAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("wms.shipment_label." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<ShipmentLabelFile> HandleCoreAsync(GetShipmentLabelCommand command, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(command.ShipmentId, cancellationToken).ConfigureAwait(false) ?? throw ShipmentErrors.NotFound();
        if (!Printable.Contains(shipment.Status, StringComparer.Ordinal))
        {
            throw ShipmentErrors.Status(shipment.Status);
        }

        if (shipment.TrackingNumber is null)
        {
            shipment.Label(await numbering.NextTrackingAsync(cancellationToken).ConfigureAwait(false));
        }

        var service = await services.GetByIdAsync(shipment.CarrierServiceId, cancellationToken).ConfigureAwait(false);
        var carrier = service is null ? null : await carriers.GetByIdAsync(service.ShippingCarrierId, cancellationToken).ConfigureAwait(false);
        var heading = $"{carrier?.Name} - {service?.Name}";
        var isPdf = string.Equals(command.Format, "pdf", StringComparison.Ordinal);
        byte[] bytes;
        if (isPdf)
        {
            var texts = new ShipmentLabelTexts(
                await CaptionAsync("parcels", "Parcels", cancellationToken).ConfigureAwait(false),
                await CaptionAsync("pallets", "Pallets", cancellationToken).ConfigureAwait(false),
                await CaptionAsync("chargeable_weight", "Chargeable weight", cancellationToken).ConfigureAwait(false));
            bytes = ShipmentLabelRenderer.Pdf(shipment, heading, texts);
        }
        else
        {
            var zpl = ShipmentLabelRenderer.Zpl(shipment, heading);
            shipment.KeepLabel(zpl);
            bytes = Encoding.UTF8.GetBytes(zpl);
        }

        shipments.Update(shipment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ShipmentLabelFile(
            shipment.ShipmentNumber + (isPdf ? ".pdf" : ".zpl"),
            isPdf ? "application/pdf" : "application/x-zpl; charset=utf-8",
            bytes);
    }
}
