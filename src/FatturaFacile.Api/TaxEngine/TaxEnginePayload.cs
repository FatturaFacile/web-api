// <copyright file="TaxEnginePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.TaxEngine;
using FluentValidation;

namespace FatturaFacile.Api.TaxEngine;

/// <summary>Reads the bodies of the requests of the international tax engine.</summary>
public static class TaxEnginePayload
{
    /// <summary>The most rates read from one request; one more makes the validator refuse the request.</summary>
    private const int RateReadLimit = 1001;

    /// <summary>Reads the body of <see cref="DetermineTaxTreatmentCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DetermineTaxTreatmentCommand> DetermineAsync(JsonElement body, IValidator<DetermineTaxTreatmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DetermineTaxTreatmentCommand
        {
            SellerCountry = reader.ReadString(body, "seller_country").Value,
            ShipFromCountry = reader.ReadString(body, "ship_from_country").Value,
            ShipToCountry = reader.ReadString(body, "ship_to_country").Value,
            BuyerType = reader.ReadString(body, "buyer_type").Value,
            ProductTaxGroup = reader.ReadString(body, "product_tax_group").Value,
            NetAmount = reader.ReadDecimal(body, "net_amount").Value,
            Currency = reader.ReadString(body, "currency").Value,
            InvoiceDate = reader.ReadDateOnly(body, "invoice_date").Value,
            ServicePeriodStartDate = reader.ReadDateOnly(body, "service_period_start_date").Value,
            ServicePeriodEndDate = reader.ReadDateOnly(body, "service_period_end_date").Value,
            BuyerViesValid = reader.ReadBoolean(body, "buyer_vies_valid").Value,
            BuyerVatNumber = reader.ReadString(body, "buyer_vat_number").Value,
            DocumentLocale = reader.ReadString(body, "document_locale").Value,
            OssThresholdExceeded = reader.ReadBoolean(body, "oss_threshold_exceeded").Value,
            ChMailOrderThresholdExceeded = reader.ReadBoolean(body, "ch_mail_order_threshold_exceeded").Value,
            ConsignmentValueEur = reader.ReadDecimal(body, "consignment_value_eur").Value,
            ConsignmentTaxChf = reader.ReadDecimal(body, "consignment_tax_chf").Value,
            AllocationMethod = reader.ReadString(body, "allocation_method").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ImportExchangeRatesCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportExchangeRatesCommand> RatesAsync(JsonElement body, IValidator<ImportExchangeRatesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "rates").Value;
        var command = new ImportExchangeRatesCommand
        {
            Rates = items?.Take(RateReadLimit).Select((item, index) => Rate(reader, item, index)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CompileOssReturnCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompileOssReturnCommand> CompileAsync(JsonElement body, IValidator<CompileOssReturnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompileOssReturnCommand
        {
            RegimeType = reader.ReadString(body, "regime_type").Value,
            QuarterPeriod = reader.ReadString(body, "quarter_period").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static ExchangeRateEntry Rate(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"rates.{index}.");
        return new ExchangeRateEntry
        {
            RateDate = reader.ReadDateOnly(item, "rate_date", prefix + "rate_date").Value,
            Currency = reader.ReadString(item, "currency", prefix + "currency").Value,
            RatePerEur = reader.ReadDecimal(item, "rate_per_eur", prefix + "rate_per_eur").Value,
        };
    }
}
