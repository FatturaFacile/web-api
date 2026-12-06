// <copyright file="StoreCpqQuoteBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// Builds a CPQ quote (Laravel "SignAndConvertQuoteHandler::createOrRevise"): prices every selected line (optional lines the
/// client left unselected are skipped), applies the line discount and tax, and issues the quote pending its signature.
/// </summary>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class StoreCpqQuoteBuilder(ITenantCalendar calendar) : ISbcRecordBuilder<StoreCpqQuoteCommand, SbcCpqQuote>
{
    private const decimal DefaultTaxRate = 8.1m;
    private const int ValidForDays = 30;

    /// <inheritdoc/>
    public Task<SbcCpqQuote> BuildAsync(StoreCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return BuildCoreAsync(command, cancellationToken);
    }

    private static JsonObject LineJson(CpqQuoteLineInput line)
    {
        var json = new JsonObject
        {
            ["description"] = line.Description.Value,
            ["quantity"] = line.Quantity.Value,
            ["unit_price"] = line.UnitPrice.Value,
        };
        AddIfSent(json, "discount_pct", line.DiscountPct);
        AddIfSent(json, "tax_rate", line.TaxRate);
        AddIfSent(json, "is_optional", line.IsOptional);
        AddIfSent(json, "is_selected", line.IsSelected);
        AddIfSent(json, "is_bundle", line.IsBundle);
        return json;
    }

    private static void AddIfSent(JsonObject json, string key, Optional<decimal?> value)
    {
        if (value.HasValue)
        {
            json[key] = value.Value;
        }
    }

    private static void AddIfSent(JsonObject json, string key, Optional<bool?> value)
    {
        if (value.HasValue)
        {
            json[key] = value.Value;
        }
    }

    private async Task<SbcCpqQuote> BuildCoreAsync(StoreCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        var lines = command.Lines.Value ?? [];
        var net = 0m;
        var tax = 0m;
        foreach (var line in lines)
        {
            if (line.IsOptional.Value == true && line.IsSelected.Value == false)
            {
                continue;
            }

            var lineNet = SbcMoney.ApplyCascadingDiscounts(
                SbcMoney.Normalize((line.UnitPrice.Value ?? 0m) * (line.Quantity.Value ?? 1m)),
                [line.DiscountPct.Value ?? 0m]);
            net += lineNet;
            tax += SbcMoney.Percentage(lineNet, line.TaxRate.Value ?? DefaultTaxRate);
        }

        var stored = new JsonArray();
        foreach (var line in lines)
        {
            stored.Add(LineJson(line));
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new SbcCpqQuote
        {
            DossierId = command.DossierId.Value,
            OpportunityId = command.OpportunityId.Value,
            QuoteNumber = command.QuoteNumber.Value ?? SbcCodes.Next("CPQ-", 6),
            VersionNumber = 1,
            Title = command.Title.Value!,
            ValidUntil = command.ValidUntil.Value ?? today.AddDays(ValidForDays),
            Currency = (command.Currency.Value ?? "CHF").ToUpperInvariant(),
            PaymentTermsCode = command.PaymentTermsCode.Value ?? "NET_30",
            Lines = stored.ToJsonString(),
            TotalNet = SbcMoney.ToCents(net),
            TotalTax = SbcMoney.ToCents(tax),
            TotalGross = SbcMoney.ToCents(SbcMoney.Normalize(net + tax)),
            SignatureStandard = command.SignatureStandard.Value ?? ElectronicSignatureStandards.ZertesQes,
            SignatureStatus = "pending",
            SignatureAuditTrail = "[]",
            Status = "issued",
        };
    }
}
