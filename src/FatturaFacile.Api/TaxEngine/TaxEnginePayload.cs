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
        return reader.EnsureTypesAsync(Line(reader, body), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordTaxTransactionCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordTaxTransactionCommand> TransactionAsync(JsonElement body, IValidator<RecordTaxTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordTaxTransactionCommand
        {
            Line = Line(reader, body),
            DocumentNumber = reader.ReadString(body, "document_number").Value,
            DocumentType = reader.ReadString(body, "document_type").Value,
            InvoiceId = reader.ReadGuid(body, "invoice_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PreviewProRataSplitQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewProRataSplitQuery> ProRataAsync(JsonElement body, IValidator<PreviewProRataSplitQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewProRataSplitQuery
        {
            VatCode = reader.ReadString(body, "vat_code").Value,
            ServicePeriodStartDate = reader.ReadDateOnly(body, "service_period_start_date").Value,
            ServicePeriodEndDate = reader.ReadDateOnly(body, "service_period_end_date").Value,
            NetAmount = reader.ReadDecimal(body, "net_amount").Value,
            Currency = reader.ReadString(body, "currency").Value,
            AllocationMethod = reader.ReadString(body, "allocation_method").Value,
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveTaxSettingsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTaxSettingsCommand> SettingsAsync(JsonElement body, IValidator<SaveTaxSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveTaxSettingsCommand
        {
            FiscalCountry = reader.ReadString(body, "fiscal_country"),
            ViesActive = reader.ReadBoolean(body, "vies_active"),
            VatIdentificationNumber = reader.ReadString(body, "vat_identification_number"),
            OssVoluntaryOptIn = reader.ReadBoolean(body, "oss_voluntary_opt_in"),
            IossRegistered = reader.ReadBoolean(body, "ioss_registered"),
            IossNumber = reader.ReadString(body, "ioss_number"),
            ChMailOrderOptIn = reader.ReadBoolean(body, "ch_mail_order_opt_in"),
            ChMailOrderRegisteredAt = reader.ReadDateOnly(body, "ch_mail_order_registered_at"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveTaxVatRateIntervalCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="vatCodeId">The VAT code of the route.</param>
    /// <param name="intervalId">The interval of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTaxVatRateIntervalCommand> IntervalAsync(
        JsonElement body,
        Guid vatCodeId,
        Guid? intervalId,
        IValidator<SaveTaxVatRateIntervalCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveTaxVatRateIntervalCommand
        {
            VatCodeId = vatCodeId,
            IntervalId = intervalId,
            ValidFromDate = reader.ReadDateOnly(body, "valid_from_date").Value,
            ValidToDate = reader.ReadDateOnly(body, "valid_to_date").Value,
            PercentageRate = reader.ReadDecimal(body, "percentage_rate").Value,
            EstvFormCodeCh = reader.ReadString(body, "estv_form_code_ch").Value,
            SdiNaturaCodeIt = reader.ReadString(body, "sdi_natura_code_it").Value,
            ClosePrevious = reader.ReadBoolean(body, "close_previous").Value,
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

    private static DetermineTaxTreatmentCommand Line(JsonFieldReader reader, JsonElement body) =>
        new()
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
