// <copyright file="EpsonFiscalXmlBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Infrastructure.FiscalPrinters;

/// <summary>Epson fiscal XML (fpmate).</summary>
public sealed class EpsonFiscalXmlBuilder : XmlFiscalProtocolBuilder
{
    /// <summary>The path of the printer service.</summary>
    public const string Endpoint = "/cgi-bin/fpmate.cgi";

    /// <inheritdoc/>
    public override string Protocol => FiscalDriverProtocols.EpsonFiscalXml;

    /// <inheritdoc/>
    protected override string ResponseRoot => "response";

    /// <inheritdoc/>
    public override string BuildReceipt(PreparedReceipt receipt, FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        var culture = CultureInfo.InvariantCulture;
        var item = string.Equals(receipt.Draft.DocumentType, FiscalDocumentTypes.SaleReceipt, StringComparison.Ordinal) ? "printRecItem" : "printRecRefund";
        var commands = new StringBuilder("<beginFiscalReceipt operator=\"1\"/>");
        if (receipt.OriginalReferenceText is { } reference)
        {
            _ = commands.Append(culture, $"<printRecMessage operator=\"1\" messageType=\"4\" index=\"1\" font=\"1\" message=\"{Escape(reference)}\"/>");
        }

        for (var i = 0; i < receipt.Draft.Lines.Count; i++)
        {
            var line = receipt.Draft.Lines[i];
            _ = commands.Append(culture, $"<{item} operator=\"1\" description=\"{Escape(LineText(line))}\" quantity=\"1\" unitPrice=\"{Cents(line.Gross())}\" department=\"{receipt.DepartmentOf(i)}\" justification=\"1\"/>");
        }

        if (receipt.CustomerTaxId is { } taxId)
        {
            _ = commands.Append(culture, $"<printRecMessage operator=\"1\" messageType=\"3\" index=\"1\" font=\"1\" message=\"{Escape("CF/PIVA " + taxId)}\"/>");
        }

        if (receipt.LotteryCode is { } code)
        {
            _ = commands.Append(culture, $"<printRecLotteryID operator=\"1\" code=\"{code}\"/><printBarCode operator=\"1\" position=\"900\" width=\"2\" height=\"60\" hRIPosition=\"2\" hRIFont=\"A\" codeType=\"CODE128\" code=\"{code}\"/>");
        }

        if (receipt.CashAmount > 0m)
        {
            _ = commands.Append(culture, $"<printRecTotal operator=\"1\" description=\"Contanti\" payment=\"{Cents(receipt.CashAmount)}\" paymentType=\"0\" index=\"1\" justification=\"1\"/>");
        }

        if (receipt.ElectronicAmount > 0m)
        {
            _ = commands.Append(culture, $"<printRecTotal operator=\"1\" description=\"Pagamento elettronico\" payment=\"{Cents(receipt.ElectronicAmount)}\" paymentType=\"2\" index=\"1\" justification=\"1\"/>");
        }

        return Envelope($"<printerFiscalReceipt>{commands}<endFiscalReceipt operator=\"1\"/></printerFiscalReceipt>");
    }

    /// <inheritdoc/>
    public override string BuildZClosure(FiscalPrinterDevice device, DateOnly date) => Envelope($"<printerFiscalReport><displayText operator=\"1\" data=\"Chiusura {Day(date)}\"/><printZReport operator=\"1\"/></printerFiscalReport>");

    /// <inheritdoc/>
    public override string BuildStatusRequest() => Envelope("<printerCommand><queryPrinterStatus operator=\"1\" statusType=\"1\"/></printerCommand>");

    private static long Cents(decimal amount) => (long)Math.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);

    private static string Envelope(string body) =>
        $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\"><s:Body>{body}</s:Body></s:Envelope>";
}
