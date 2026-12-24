// <copyright file="MultiCountryTaxPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.MultiCountryTaxEngine;
using FluentValidation;

namespace FatturaFacile.Api.TaxEngine;

/// <summary>Reads the bodies of the requests of the multi-country tax engine.</summary>
public static class MultiCountryTaxPayload
{
    /// <summary>Reads a request that describes a supply.</summary>
    /// <typeparam name="T">The type of the supply request.</typeparam>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<T> SupplyAsync<T>(JsonElement body, IValidator<T> validator, CancellationToken cancellationToken)
        where T : TaxSupplyCommand, new()
    {
        var reader = new JsonFieldReader();
        var command = new T
        {
            SellerCountry = reader.ReadString(body, "seller_country").Value,
            BuyerCountry = reader.ReadString(body, "buyer_country").Value,
            BuyerType = reader.ReadString(body, "buyer_type").Value,
            ProductCategory = reader.ReadString(body, "product_category").Value,
            SupplyDate = reader.ReadDateOnly(body, "supply_date").Value,
            NetAmount = reader.ReadDecimal(body, "net_amount").Value,
            RateType = reader.ReadString(body, "rate_type").Value,
            BuyerVatNumber = reader.ReadString(body, "buyer_vat_number").Value,
            EuDistanceSalesYtdEur = reader.ReadDecimal(body, "eu_distance_sales_ytd_eur").Value,
            ChMailOrderSalesYtdChf = reader.ReadDecimal(body, "ch_mail_order_sales_ytd_chf").Value,
            OssRegistered = reader.ReadBoolean(body, "oss_registered").Value,
            IossRegistered = reader.ReadBoolean(body, "ioss_registered").Value,
            InvoiceNumber = reader.ReadString(body, "invoice_number").Value,
            CurrencyCode = reader.ReadString(body, "currency_code").Value,
            IssueDate = reader.ReadDateOnly(body, "issue_date").Value,
            InvoiceId = reader.ReadGuid(body, "invoice_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ValidateVatCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ValidateVatCommand> ValidateVatAsync(JsonElement body, IValidator<ValidateVatCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ValidateVatCommand(reader.ReadString(body, "country_code").Value, reader.ReadString(body, "vat_number").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateTaxRateVersionCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTaxRateVersionCommand> RateVersionAsync(JsonElement body, IValidator<CreateTaxRateVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTaxRateVersionCommand
        {
            JurisdictionId = reader.ReadGuid(body, "jurisdiction_id").Value,
            RateType = reader.ReadString(body, "rate_type").Value,
            RatePercentage = reader.ReadDecimal(body, "rate_percentage").Value,
            Uncl5305CategoryCode = reader.ReadString(body, "uncl5305_category_code").Value,
            NaturaIvaCode = reader.ReadString(body, "natura_iva_code").Value,
            VatexCode = reader.ReadString(body, "vatex_code").Value,
            ValidFrom = reader.ReadDateOnly(body, "valid_from").Value,
            ValidTo = reader.ReadDateOnly(body, "valid_to").Value,
            DescriptionKey = reader.ReadString(body, "description_key").Value,
            LegalReference = reader.ReadString(body, "legal_reference").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateTaxMatrixRuleCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTaxMatrixRuleCommand> RuleAsync(JsonElement body, IValidator<CreateTaxMatrixRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTaxMatrixRuleCommand
        {
            RuleCode = reader.ReadString(body, "rule_code").Value,
            SellerCountry = reader.ReadString(body, "seller_country").Value,
            BuyerCountry = reader.ReadString(body, "buyer_country").Value,
            BuyerCountryGroup = reader.ReadString(body, "buyer_country_group").Value,
            BuyerType = reader.ReadString(body, "buyer_type").Value,
            VatValidationStatus = reader.ReadString(body, "vat_validation_status").Value,
            ProductCategory = reader.ReadString(body, "product_category").Value,
            Regime = reader.ReadString(body, "regime").Value,
            RateType = reader.ReadString(body, "rate_type").Value,
            Uncl5305CategoryCode = reader.ReadString(body, "uncl5305_category_code").Value,
            NaturaIvaCode = reader.ReadString(body, "natura_iva_code").Value,
            VatexCode = reader.ReadString(body, "vatex_code").Value,
            ExemptionReasonKey = reader.ReadString(body, "exemption_reason_key").Value,
            LegalNoticeKey = reader.ReadString(body, "legal_notice_key").Value,
            ThresholdAmount = reader.ReadDecimal(body, "threshold_amount").Value,
            ThresholdCurrency = reader.ReadString(body, "threshold_currency").Value,
            Priority = reader.ReadInt(body, "priority").Value,
            ValidFrom = reader.ReadDateOnly(body, "valid_from").Value,
            ValidTo = reader.ReadDateOnly(body, "valid_to").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
