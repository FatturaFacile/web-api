// <copyright file="RchProtocolBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Infrastructure.FiscalPrinters;

/// <summary>The dialect of RCH printers, framed by XON and XOFF.</summary>
public sealed class RchProtocolBuilder : XmlFiscalProtocolBuilder
{
    /// <summary>The start of a frame.</summary>
    public const char Xon = '\u0011';

    /// <summary>The end of a frame.</summary>
    public const char Xoff = '\u0013';

    /// <inheritdoc/>
    public override string Protocol => FiscalDriverProtocols.RchProtocol;

    /// <inheritdoc/>
    protected override string ResponseRoot => "RchResponse";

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
        var rows = new StringBuilder();
        if (receipt.OriginalReferenceText is { } reference)
        {
            _ = rows.Append(culture, $"<Row type=\"reference\" text=\"{Escape(reference)}\"/>");
        }

        for (var i = 0; i < receipt.Draft.Lines.Count; i++)
        {
            var line = receipt.Draft.Lines[i];
            _ = rows.Append(culture, $"<Row type=\"item\" description=\"{Escape(LineText(line))}\" qty=\"1\" price=\"{Money(line.Gross())}\" dept=\"{receipt.DepartmentOf(i)}\"/>");
        }

        if (receipt.CustomerTaxId is { } taxId)
        {
            _ = rows.Append(culture, $"<Row type=\"customer\" taxId=\"{Escape(taxId)}\"/>");
        }

        if (receipt.LotteryCode is { } code)
        {
            _ = rows.Append(culture, $"<Row type=\"lottery\" code=\"{code}\"/><Row type=\"barcode\" symbology=\"CODE128\" data=\"{code}\"/>");
        }

        if (receipt.CashAmount > 0m)
        {
            _ = rows.Append(culture, $"<Row type=\"payment\" method=\"cash\" amount=\"{Money(receipt.CashAmount)}\"/>");
        }

        if (receipt.ElectronicAmount > 0m)
        {
            _ = rows.Append(culture, $"<Row type=\"payment\" method=\"electronic\" amount=\"{Money(receipt.ElectronicAmount)}\"/>");
        }

        return Frame($"<RCHXml><Document type=\"{type}\" total=\"{Money(receipt.TotalAmount)}\">{rows}</Document></RCHXml>");
    }

    /// <inheritdoc/>
    public override string BuildZClosure(FiscalPrinterDevice device, DateOnly date) => Frame($"<RCHXml><Report type=\"Z\" date=\"{Day(date)}\"/></RCHXml>");

    /// <inheritdoc/>
    public override string BuildStatusRequest() => Frame("<RCHXml><Status/></RCHXml>");

    private static string Frame(string xml) => $"{Xon}<?xml version=\"1.0\" encoding=\"UTF-8\"?>{xml}{Xoff}";
}
