// <copyright file="FiscalPreviewPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Tax;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// Reads the body of the fiscal preview. As the Laravel validated data, an option object without any known key counts
/// as absent (tenant default) and an explicit null disables the option.
/// </summary>
public static class FiscalPreviewPayload
{
    private static readonly string[] FundKeys = ["type", "percent", "vat_rate", "natura", "withholding_applies"];
    private static readonly string[] WithholdingKeys = ["type", "reason", "rate", "taxable_percent", "includes_fund"];
    private static readonly string[] EnasarcoKeys = ["enabled", "rate", "reason"];

    /// <summary>Reads the body.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewItalianFiscalQuery> ReadAsync(JsonElement body, IValidator<PreviewItalianFiscalQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "items").Value;
        var query = new PreviewItalianFiscalQuery
        {
            ContactId = reader.ReadGuid(body, "contact_id").Value,
            ContactRequired = reader.ReadStructure(body, "enasarco").Value is { } sent && !IsEmpty(sent),
            Date = reader.ReadDate(body, "date").Value,
            SplitPayment = reader.ReadBoolean(body, "split_payment").Value,
            ReverseCharge = reader.ReadBoolean(body, "reverse_charge").Value,
            VatPayability = reader.ReadString(body, "vat_payability").Value,
            StampDutyChargedToCustomer = reader.ReadBoolean(body, "stamp_duty_charged_to_customer").Value,
            Items = items is null ? null : [.. items.Select((item, index) => Item(reader, item, index))],
            Fund = Option(reader, body, "fund", FundKeys, o => new FiscalPreviewFund
            {
                Type = reader.ReadString(o, "type", "fund.type").Value,
                Percent = reader.ReadDecimal(o, "percent", "fund.percent").Value,
                VatRate = reader.ReadDecimal(o, "vat_rate", "fund.vat_rate").Value,
                Nature = reader.ReadString(o, "natura", "fund.natura").Value,
                WithholdingApplies = reader.ReadBoolean(o, "withholding_applies", "fund.withholding_applies").Value,
            }),
            Withholding = Option(reader, body, "withholding", WithholdingKeys, o => new FiscalPreviewWithholding
            {
                Type = reader.ReadString(o, "type", "withholding.type").Value,
                Reason = reader.ReadString(o, "reason", "withholding.reason").Value,
                Rate = reader.ReadDecimal(o, "rate", "withholding.rate").Value,
                TaxablePercent = reader.ReadDecimal(o, "taxable_percent", "withholding.taxable_percent").Value,
                IncludesFund = reader.ReadBoolean(o, "includes_fund", "withholding.includes_fund").Value,
            }),
            Enasarco = Option(reader, body, "enasarco", EnasarcoKeys, o => new FiscalPreviewEnasarco
            {
                Enabled = reader.ReadBoolean(o, "enabled", "enasarco.enabled").Value,
                Rate = reader.ReadDecimal(o, "rate", "enasarco.rate").Value,
                Reason = reader.ReadString(o, "reason", "enasarco.reason").Value,
            }),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    private static FiscalPreviewItem Item(JsonFieldReader reader, JsonElement line, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"items.{index}.");
        return new FiscalPreviewItem
        {
            Description = reader.ReadString(line, "description", prefix + "description").Value,
            Quantity = reader.ReadDecimal(line, "quantity", prefix + "quantity").Value,
            UnitPrice = reader.ReadDecimal(line, "unit_price", prefix + "unit_price").Value,
            TaxRate = reader.ReadDecimal(line, "tax_rate", prefix + "tax_rate").Value,
            DiscountPercentage = reader.ReadDecimal(line, "discount_percentage", prefix + "discount_percentage").Value,
            Nature = reader.ReadString(line, "natura", prefix + "natura").Value,
            WithholdingApplies = reader.ReadBoolean(line, "withholding_applies", prefix + "withholding_applies").Value,
            FundApplies = reader.ReadBoolean(line, "fund_applies", prefix + "fund_applies").Value,
        };
    }

    private static Optional<T?> Option<T>(JsonFieldReader reader, JsonElement body, string name, string[] keys, Func<JsonElement, T> read)
        where T : class
    {
        var structure = reader.ReadStructure(body, name);
        if (!structure.HasValue)
        {
            return default;
        }

        if (structure.Value is not { } value)
        {
            return new Optional<T?>(value: null);
        }

        var known = value.ValueKind == JsonValueKind.Object && keys.Any(k => value.TryGetProperty(k, out _));

        // A non-empty fund or withholding is validated even without a known key (Laravel "required_with").
        var validated = known || (!IsEmpty(value) && !string.Equals(name, "enasarco", StringComparison.Ordinal));
        return validated ? new Optional<T?>(read(value)) : default;
    }

    private static bool IsEmpty(JsonElement value) =>
        value.ValueKind == JsonValueKind.Array ? value.GetArrayLength() == 0 : value.GetPropertyCount() == 0;
}
