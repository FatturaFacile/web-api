// <copyright file="CustomProtocolBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Infrastructure.FiscalPrinters;

/// <summary>The dialect of Custom printers.</summary>
public sealed class CustomProtocolBuilder : XmlFiscalProtocolBuilder
{
    /// <inheritdoc/>
    public override string Protocol => FiscalDriverProtocols.CustomProtocol;

    /// <inheritdoc/>
    protected override string ResponseRoot => "CustomResponse";

    /// <inheritdoc/>
    public override string BuildReceipt(PreparedReceipt receipt, FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        var culture = CultureInfo.InvariantCulture;
        var type = receipt.Draft.DocumentType switch
        {
            FiscalDocumentTypes.VoidReceipt => "void",
            FiscalDocumentTypes.ReturnReceipt => "return",
            _ => "sale",
        };
        var body = new StringBuilder();
        if (receipt.Draft.Original is { } original && !string.Equals(type, "sale", StringComparison.Ordinal))
        {
            _ = body.Append(culture, $"<Reference rtSerial=\"{Escape(original.MatricolaRt)}\" date=\"{original.EmissionDate:yyyy-MM-dd}\" zNumber=\"{original.ZClosureNumber}\" receiptNumber=\"{original.ReceiptNumber}\"/>");
        }

        for (var i = 0; i < receipt.Draft.Lines.Count; i++)
        {
            var line = receipt.Draft.Lines[i];
            _ = body.Append(culture, $"<Item description=\"{Escape(LineText(line))}\" quantity=\"1\" price=\"{Money(line.Gross())}\" department=\"{receipt.DepartmentOf(i)}\"/>");
        }

        if (receipt.CashAmount > 0m)
        {
            _ = body.Append(culture, $"<Payment type=\"cash\" amount=\"{Money(receipt.CashAmount)}\"/>");
        }

        if (receipt.ElectronicAmount > 0m)
        {
            _ = body.Append(culture, $"<Payment type=\"electronic\" amount=\"{Money(receipt.ElectronicAmount)}\"/>");
        }

        if (receipt.LotteryCode is { } code)
        {
            _ = body.Append(culture, $"<Lottery code=\"{code}\" barcode=\"CODE128\"/>");
        }

        if (receipt.CustomerTaxId is { } taxId)
        {
            _ = body.Append(culture, $"<Customer taxId=\"{Escape(taxId)}\"/>");
        }

        return $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><CustomFiscal><Receipt type=\"{type}\" total=\"{Money(receipt.TotalAmount)}\">{body}</Receipt></CustomFiscal>";
    }

    /// <inheritdoc/>
    public override string BuildZClosure(FiscalPrinterDevice device, DateOnly date) => $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><CustomFiscal><Report type=\"Z\" date=\"{Day(date)}\"/></CustomFiscal>";

    /// <inheritdoc/>
    public override string BuildStatusRequest() => "<?xml version=\"1.0\" encoding=\"UTF-8\"?><CustomFiscal><Status/></CustomFiscal>";
}
