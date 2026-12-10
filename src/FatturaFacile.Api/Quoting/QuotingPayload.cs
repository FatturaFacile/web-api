// <copyright file="QuotingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quoting.Conversion;
using FatturaFacile.Application.Quoting.Issuing;
using FatturaFacile.Application.Quoting.Quotes;
using FluentValidation;

namespace FatturaFacile.Api.Quoting;

/// <summary>
/// Reads the JSON bodies of the quoting endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class QuotingPayload
{
    /// <summary>Reads the body of a quote draft.</summary>
    /// <param name="id">The draft to update, or <see langword="null"/> to create a quote.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveCpqQuoteCommand> SaveAsync(Guid? id, JsonElement body, IValidator<SaveCpqQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCpqQuoteCommand(id)
        {
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            Locale = reader.ReadString(body, "locale"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            SalesRepId = reader.ReadGuid(body, "sales_rep_id"),
            CustomerName = reader.ReadString(body, "customer_name"),
            CustomerEmail = reader.ReadString(body, "customer_email"),
            CustomerPhone = reader.ReadString(body, "customer_phone"),
            BillingAddress = reader.ReadStructure(body, "billing_address"),
            ShippingAddress = reader.ReadStructure(body, "shipping_address"),
            Currency = reader.ReadString(body, "currency"),
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate"),
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
            PaymentTerms = reader.ReadString(body, "payment_terms"),
            Incoterms = reader.ReadString(body, "incoterms"),
            CoverLetter = reader.ReadString(body, "cover_letter"),
            TermsAndConditions = reader.ReadString(body, "terms_and_conditions"),
            HeaderDiscountPercent = reader.ReadDecimal(body, "header_discount_percent"),
            MinMarginPercent = reader.ReadDecimal(body, "min_margin_percent"),
            AutoConvert = reader.ReadBoolean(body, "auto_convert"),
            AutoConvertTarget = reader.ReadString(body, "auto_convert_target"),
            SignatureLevel = reader.ReadString(body, "signature_level"),
            Sections = reader.ReadArray(body, "sections").Select((row, index) => ReadSection(reader, row, "sections." + index.ToString(CultureInfo.InvariantCulture) + ".")),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadLine(reader, row, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".")),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a reorder.</summary>
    /// <param name="id">The draft.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReorderCpqQuoteCommand> ReorderAsync(Guid id, JsonElement body, IValidator<ReorderCpqQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReorderCpqQuoteCommand(id)
        {
            SectionOrder = reader.ReadStringList(body, "section_order"),
            LineOrder = reader.ReadArray(body, "line_order").Select((row, index) => ReadLineOrder(reader, row, "line_order." + index.ToString(CultureInfo.InvariantCulture) + ".")),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of an issue.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="overrideMarginGuardrail">Whether a manager overrides the margin guardrail.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<IssueCpqQuoteCommand> IssueAsync(Guid id, bool overrideMarginGuardrail, JsonElement body, IValidator<IssueCpqQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new IssueCpqQuoteCommand(id, overrideMarginGuardrail)
        {
            ValidityDays = reader.ReadInt(body, "validity_days"),
            UsePin = reader.ReadBoolean(body, "use_pin"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a conversion into an invoice.</summary>
    /// <param name="id">The accepted revision.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConvertCpqQuoteToInvoiceCommand> ConvertToInvoiceAsync(Guid id, JsonElement body, IValidator<ConvertCpqQuoteToInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConvertCpqQuoteToInvoiceCommand(id) { DownPaymentPercent = reader.ReadDecimal(body, "down_payment_percent") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static CpqSectionInput ReadSection(JsonFieldReader reader, JsonElement row, string prefix) =>
        new()
        {
            Id = reader.ReadGuid(row, "id", prefix + "id"),
            Key = reader.ReadString(row, "key", prefix + "key"),
            Title = reader.ReadString(row, "title", prefix + "title"),
            Description = reader.ReadString(row, "description", prefix + "description"),
            PageBreakBefore = reader.ReadBoolean(row, "page_break_before", prefix + "page_break_before"),
            DiscountPercent = reader.ReadDecimal(row, "discount_percent", prefix + "discount_percent"),
        };

    private static CpqLineOrderInput ReadLineOrder(JsonFieldReader reader, JsonElement row, string prefix) =>
        new()
        {
            Id = reader.ReadGuid(row, "id", prefix + "id"),
            SectionId = reader.ReadGuid(row, "section_id", prefix + "section_id"),
        };

    private static CpqTierInput ReadTier(JsonFieldReader reader, JsonElement row, string prefix) =>
        new()
        {
            MinQty = reader.ReadDecimal(row, "min_qty", prefix + "min_qty"),
            UnitPrice = reader.ReadDecimal(row, "unit_price", prefix + "unit_price"),
        };

    private static CpqLineInput ReadLine(JsonFieldReader reader, JsonElement row, string prefix) =>
        new()
        {
            Id = reader.ReadGuid(row, "id", prefix + "id"),
            SectionKey = reader.ReadString(row, "section_key", prefix + "section_key"),
            LineType = reader.ReadString(row, "line_type", prefix + "line_type"),
            SelectionMode = reader.ReadString(row, "selection_mode", prefix + "selection_mode"),
            AlternativeGroup = reader.ReadString(row, "alternative_group", prefix + "alternative_group"),
            IsDefaultSelected = reader.ReadBoolean(row, "is_default_selected", prefix + "is_default_selected"),
            ProductId = reader.ReadGuid(row, "product_id", prefix + "product_id"),
            Sku = reader.ReadString(row, "sku", prefix + "sku"),
            Description = reader.ReadString(row, "description", prefix + "description"),
            LongDescription = reader.ReadString(row, "long_description", prefix + "long_description"),
            Uom = reader.ReadString(row, "uom", prefix + "uom"),
            ResourceRole = reader.ReadString(row, "resource_role", prefix + "resource_role"),
            Quantity = reader.ReadDecimal(row, "quantity", prefix + "quantity"),
            UnitPrice = reader.ReadDecimal(row, "unit_price", prefix + "unit_price"),
            UnitCost = reader.ReadDecimal(row, "unit_cost", prefix + "unit_cost"),
            DiscountPercent = reader.ReadDecimal(row, "discount_percent", prefix + "discount_percent"),
            DiscountFixed = reader.ReadDecimal(row, "discount_fixed", prefix + "discount_fixed"),
            TierPrices = reader.ReadArray(row, "tier_prices", prefix + "tier_prices").Select((tier, index) => ReadTier(reader, tier, prefix + "tier_prices." + index.ToString(CultureInfo.InvariantCulture) + ".")),
            TaxRate = reader.ReadDecimal(row, "tax_rate", prefix + "tax_rate"),
        };
}
