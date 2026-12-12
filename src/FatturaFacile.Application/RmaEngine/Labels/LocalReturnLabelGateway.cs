// <copyright file="LocalReturnLabelGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// Prepaid return waybills for Swiss Post, DHL, BRT and GLS (Laravel "LocalReturnLabelGateway"). Until a carrier API contract is
/// configured the waybill is issued locally: a tracking number in the numbering scheme of the carrier, the public tracking page of the
/// carrier and a printable label with the scannable Code 128 barcode of the RMA number (read by the mobile scanner at the receiving
/// dock) and of the tracking number.
/// </summary>
/// <param name="barcodes">The barcode encoder.</param>
/// <param name="contacts">The customers.</param>
/// <param name="tenantRecords">The tenants.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="translator">The translator.</param>
public sealed class LocalReturnLabelGateway(
    BarcodeService barcodes,
    IRepository<Contact> contacts,
    IRepository<Tenant> tenantRecords,
    ITenantProvider tenants,
    ITranslator translator) : IReturnLabelGateway
{
    private const string SwissPostPrefix = "99";

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, string> Carriers() =>
        RmaEngineCarriers.All.ToDictionary(code => code, RmaEngineCarriers.NameOf, StringComparer.Ordinal);

    /// <inheritdoc/>
    public ReturnLabel Generate(string rmaNumber, string carrierCode)
    {
        ArgumentNullException.ThrowIfNull(rmaNumber);
        ArgumentNullException.ThrowIfNull(carrierCode);
        if (!RmaEngineCarriers.IsSupported(carrierCode))
        {
            throw RmaEngineErrors.UnsupportedCarrier(carrierCode);
        }

        var digits = new StringBuilder();
        while (digits.Length < RmaEngineCarriers.DigitsOf(carrierCode))
        {
            _ = digits.Append(RandomNumberGenerator.GetInt32(10).ToString(CultureInfo.InvariantCulture));
        }

        var tracking = string.Equals(carrierCode, RmaEngineCarriers.SwissPost, StringComparison.Ordinal) ? SwissPostPrefix + digits : digits.ToString();
        return new ReturnLabel(carrierCode, RmaEngineCarriers.NameOf(carrierCode), tracking, rmaNumber, RmaEngineCarriers.TrackingUrl(carrierCode, tracking).AbsoluteUri);
    }

    /// <inheritdoc/>
    public Task<string> RenderAsync(RmaAuthorization rma, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        return RenderCoreAsync(rma, cancellationToken);
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);

    private string Barcode(string value)
    {
        var svg = BarcodeService.RenderSvg(barcodes.Encode(BarcodeType.Code128, value), BarcodeService.DefaultScale, BarcodeService.DefaultHeight);
        var end = svg.StartsWith("<?xml", StringComparison.Ordinal) ? svg.IndexOf("?>", StringComparison.Ordinal) : -1;
        return end < 0 ? svg : svg[(end + 2)..].TrimStart();
    }

    private async Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("rma_engine.label." + key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<string> RenderCoreAsync(RmaAuthorization rma, CancellationToken cancellationToken)
    {
        if (rma.CarrierCode is null || rma.TrackingNumber is null)
        {
            throw RmaEngineErrors.NoLabel();
        }

        var customer = await contacts.GetByIdAsync(rma.CustomerId, cancellationToken).ConfigureAwait(false);
        var tenant = tenants.TenantId is { } tenantId ? await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var sender = WarrantyAssembler.CustomerName(customer) ?? string.Empty;
        var recipient = tenant is null || string.IsNullOrWhiteSpace(tenant.LegalName) ? tenant?.Name ?? string.Empty : tenant.LegalName;
        var carrier = RmaEngineCarriers.NameOf(rma.CarrierCode);
        var title = await TextAsync("title", "Return label", cancellationToken).ConfigureAwait(false);
        var from = await TextAsync("from", "From", cancellationToken).ConfigureAwait(false);
        var to = await TextAsync("to", "To", cancellationToken).ConfigureAwait(false);
        var trackingLabel = await TextAsync("tracking", "Tracking number", cancellationToken).ConfigureAwait(false);
        return new StringBuilder()
            .Append("<div class=\"rma-label\" style=\"font-family:Arial,sans-serif;width:420px;border:2px solid #000;padding:16px\">")
            .Append("<h1 style=\"margin:0 0 8px\">").Append(Encode(carrier)).Append(" - ").Append(Encode(title)).Append("</h1>")
            .Append("<p><strong>").Append(Encode(from)).Append(":</strong> ").Append(Encode(sender))
            .Append("<br><strong>").Append(Encode(to)).Append(":</strong> ").Append(Encode(recipient)).Append("</p>")
            .Append("<p><strong>RMA:</strong> ").Append(Encode(rma.RmaNumber)).Append("</p>").Append(Barcode(rma.RmaNumber))
            .Append("<p><strong>").Append(Encode(trackingLabel)).Append(":</strong> ").Append(Encode(rma.TrackingNumber)).Append("</p>").Append(Barcode(rma.TrackingNumber))
            .Append("</div>")
            .ToString();
    }
}
