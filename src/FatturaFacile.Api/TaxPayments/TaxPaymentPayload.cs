// <copyright file="TaxPaymentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Api.TaxPayments;

/// <summary>Reads the bodies of the requests of the tax payment compliance module.</summary>
public static class TaxPaymentPayload
{
    /// <summary>Reads the body of <see cref="SaveTaxCreditCommand"/>.</summary>
    /// <param name="id">The credit to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTaxCreditCommand> CreditAsync(Guid? id, JsonElement body, IValidator<SaveTaxCreditCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveTaxCreditCommand
        {
            Id = id,
            TaxCode = reader.ReadString(body, "tax_code"),
            CreditType = reader.ReadString(body, "credit_type"),
            CreditYear = reader.ReadInt(body, "credit_year"),
            Description = reader.ReadString(body, "description"),
            OriginalAmount = reader.ReadDecimal(body, "original_amount"),
            AvailableFrom = reader.ReadDateOnly(body, "available_from"),
            ExpiresOn = reader.ReadDateOnly(body, "expires_on"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveTaxpayerProfileCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTaxpayerProfileCommand> ProfileAsync(JsonElement body, IValidator<SaveTaxpayerProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveTaxpayerProfileCommand
        {
            Country = reader.ReadString(body, "country"),
            FiscalCode = reader.ReadString(body, "fiscal_code"),
            VatNumber = reader.ReadString(body, "vat_number"),
            TaxpayerName = reader.ReadString(body, "taxpayer_name"),
            CantonCode = reader.ReadString(body, "canton_code"),
            SwissVatMethod = reader.ReadString(body, "swiss_vat_method"),
            SwissUid = reader.ReadString(body, "swiss_uid"),
            OverdueTaxRollsAmount = reader.ReadDecimal(body, "overdue_tax_rolls_amount"),
            DebtorIban = reader.ReadString(body, "debtor_iban"),
            InpsMatricola = reader.ReadString(body, "inps_matricola"),
            InpsOfficeCode = reader.ReadString(body, "inps_office_code"),
            InailOfficeCode = reader.ReadString(body, "inail_office_code"),
            InailPosition = reader.ReadString(body, "inail_position"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveTaxF24Command"/>.</summary>
    /// <param name="id">The delegation to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTaxF24Command> F24Async(Guid? id, JsonElement body, IValidator<SaveTaxF24Command> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "lines");
        Optional<IReadOnlyList<TaxF24LineInput>?> lines = default;
        if (items.HasValue)
        {
            IReadOnlyList<TaxF24LineInput>? inputs = items.Value is null ? null : [.. items.Value.Select((item, index) => Line(reader, item, index))];
            lines = new Optional<IReadOnlyList<TaxF24LineInput>?>(inputs);
        }

        var command = new SaveTaxF24Command
        {
            Id = id,
            ModelType = reader.ReadString(body, "model_type").Value,
            PaymentDueDate = reader.ReadDateOnly(body, "payment_due_date").Value,
            TaxpayerFiscalCode = reader.ReadString(body, "taxpayer_fiscal_code").Value,
            VatNumber = reader.ReadString(body, "vat_number").Value,
            TaxpayerName = reader.ReadString(body, "taxpayer_name").Value,
            TransmissionChannel = reader.ReadString(body, "transmission_channel").Value,
            BankAccountId = reader.ReadGuid(body, "bank_account_id").Value,
            Lines = lines,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static TaxF24LineInput Line(JsonFieldReader reader, JsonElement item, int index)
    {
        string Key(string name) => string.Create(CultureInfo.InvariantCulture, $"lines.{index}.{name}");
        string? Text(string name) => reader.ReadString(item, name, Key(name)).Value;
        return new TaxF24LineInput
        {
            Section = Text("section"),
            TaxCode = Text("tax_code"),
            EntityCode = Text("entity_code"),
            Installment = Text("installment"),
            ReferenceNumber = Text("reference_number"),
            ReferenceYear = Text("reference_year"),
            DebitAmount = reader.ReadDecimal(item, "debit_amount", Key("debit_amount")).Value,
            CreditAmount = reader.ReadDecimal(item, "credit_amount", Key("credit_amount")).Value,
            TaxCreditId = reader.ReadGuid(item, "tax_credit_id", Key("tax_credit_id")).Value,
            RavvedimentoReferenceId = reader.ReadGuid(item, "ravvedimento_reference_id", Key("ravvedimento_reference_id")).Value,
            Source = Text("source"),
            SourceId = reader.ReadGuid(item, "source_id", Key("source_id")).Value,
        };
    }
}
