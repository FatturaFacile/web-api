// <copyright file="GetOutputLabelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="GetOutputLabelQuery"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="movements">The material movements.</param>
/// <param name="lots">The lots.</param>
/// <param name="stockItems">The stock items.</param>
public sealed class GetOutputLabelQueryHandler(
    ProductionOrderStore store,
    IRepository<ProductionMaterialMovement> movements,
    IRepository<StockLot> lots,
    IRepository<StockItem> stockItems) : IRequestHandler<GetOutputLabelQuery, OutputLabelDto>
{
    private const string SymbologyIdentifier = "]C1";

    private const int Scale = 2;

    private const int Height = 60;

    /// <inheritdoc/>
    public Task<OutputLabelDto> Handle(GetOutputLabelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Gtin14(string? ean13)
    {
        if (ean13 is not { Length: 13 } || !ean13.All(char.IsAsciiDigit))
        {
            throw ProductionOrderErrors.LabelWithoutGtin();
        }

        var payload = "0" + ean13[..12];
        var sum = payload.Reverse().Select((digit, index) => (digit - '0') * (index % 2 == 0 ? 3 : 1)).Sum();
        return payload + (char)('0' + ((10 - (sum % 10)) % 10));
    }

    private async Task<OutputLabelDto> HandleCoreAsync(GetOutputLabelQuery request, CancellationToken cancellationToken)
    {
        var order = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = order.Id;
        var producedItemId = order.ItemId;
        var receipts = await movements.ListAsync(m => m.ProductionOrderId == id && m.ItemId == producedItemId && m.MovementType == ProductionMaterialMovement.Receipt && m.LotId != null, cancellationToken).ConfigureAwait(false);
        var latest = receipts.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id).FirstOrDefault() ?? throw ProductionOrderErrors.LabelWithoutLot();
        var lot = await lots.GetByIdAsync(latest.LotId!.Value, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.LabelWithoutLot();
        var stockItem = await stockItems.GetByIdAsync(lot.StockItemId, cancellationToken).ConfigureAwait(false);
        var gtin = Gtin14(stockItem?.BarcodeEan13);
        if (!lot.LotNumber.All(c => c is >= ' ' and <= '~'))
        {
            throw ProductionOrderErrors.LabelUnprintable();
        }

        var expiry = lot.ExpirationDate?.ToString("yyMMdd", System.Globalization.CultureInfo.InvariantCulture);
        var data = "01" + gtin + (expiry is null ? string.Empty : "17" + expiry) + "10" + lot.LotNumber;
        var format = request.Format ?? "svg";
        var symbol = new BarcodeSymbol(data, Code128Symbology.EncodeGs1(data), Matrix: null);
        return new OutputLabelDto
        {
            ProductionOrderId = id,
            LotId = lot.Id,
            LotNumber = lot.LotNumber,
            Gtin = gtin,
            ExpirationDate = lot.ExpirationDate,
            HumanReadable = "(01)" + gtin + (expiry is null ? string.Empty : "(17)" + expiry) + "(10)" + lot.LotNumber,
            Data = SymbologyIdentifier + data,
            Format = format,
            Content = string.Equals(format, "png", StringComparison.Ordinal)
                ? Convert.ToBase64String(BarcodeService.RenderPng(symbol, Scale, Height))
                : BarcodeService.RenderSvg(symbol, Scale, Height),
        };
    }
}
