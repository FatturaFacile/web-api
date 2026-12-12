// <copyright file="TreasuryF24Payload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Treasury.F24;
using FluentValidation;

namespace FatturaFacile.Api.Treasury;

/// <summary>Reads the JSON bodies of the F24 forms.</summary>
public static class TreasuryF24Payload
{
    /// <summary>Reads a new delegation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateF24DelegationCommand> CreateAsync(JsonElement body, IValidator<CreateF24DelegationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new CreateF24DelegationCommand(ReadInput(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the new data of a delegation.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateF24DelegationCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateF24DelegationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new UpdateF24DelegationCommand(id, ReadInput(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads a ravvedimento preview.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<PreviewF24RavvedimentoQuery> RavvedimentoAsync(JsonElement body, IValidator<PreviewF24RavvedimentoQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewF24RavvedimentoQuery
        {
            Section = reader.ReadString(body, "section"),
            TaxCode = reader.ReadString(body, "tax_code"),
            Installment = reader.ReadString(body, "installment"),
            ReferenceYear = reader.ReadString(body, "reference_year"),
            Amount = reader.ReadDecimal(body, "amount"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            PaymentDate = reader.ReadDateOnly(body, "payment_date"),
            LegalInterestPercent = reader.ReadDecimal(body, "legal_interest_percent"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    private static F24DelegationInput ReadInput(JsonFieldReader reader, JsonElement body)
    {
        var lines = reader.ReadArray(body, "lines");
        return new F24DelegationInput
        {
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            HasComplianceVisto = reader.ReadBoolean(body, "has_compliance_visto"),
            TaxpayerFiscalCode = reader.ReadString(body, "taxpayer_fiscal_code"),
            TaxpayerName = reader.ReadString(body, "taxpayer_name"),
            TaxpayerFirstName = reader.ReadString(body, "taxpayer_first_name"),
            TaxpayerBirthDate = reader.ReadDateOnly(body, "taxpayer_birth_date"),
            TaxpayerBirthPlace = reader.ReadString(body, "taxpayer_birth_place"),
            TaxpayerBirthProvince = reader.ReadString(body, "taxpayer_birth_province"),
            TaxpayerGender = reader.ReadString(body, "taxpayer_gender"),
            PaymentDate = reader.ReadDateOnly(body, "payment_date"),
            Lines = lines.Select((line, index) => ReadLine(reader, line, index)),
        };
    }

    private static F24LineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new F24LineInput
        {
            Section = reader.ReadString(line, "section", prefix + "section"),
            TaxCode = reader.ReadString(line, "tax_code", prefix + "tax_code"),
            InstitutionCode = reader.ReadString(line, "institution_code", prefix + "institution_code"),
            ReferenceNumber = reader.ReadString(line, "reference_number", prefix + "reference_number"),
            Installment = reader.ReadString(line, "installment", prefix + "installment"),
            ReferencePeriod = reader.ReadString(line, "reference_period", prefix + "reference_period"),
            ReferencePeriodTo = reader.ReadString(line, "reference_period_to", prefix + "reference_period_to"),
            ReferenceYear = reader.ReadString(line, "reference_year", prefix + "reference_year"),
            DebitAmount = reader.ReadDecimal(line, "debit_amount", prefix + "debit_amount"),
            CreditAmount = reader.ReadDecimal(line, "credit_amount", prefix + "credit_amount"),
            LineKind = reader.ReadString(line, "line_kind", prefix + "line_kind"),
            SourceType = reader.ReadString(line, "source_type", prefix + "source_type"),
            SourceId = reader.ReadGuid(line, "source_id", prefix + "source_id"),
            Description = reader.ReadString(line, "description", prefix + "description"),
            ImuFlags = ReadFlags(reader, line, prefix + "imu_flags"),
        };
    }

    private static F24ImuFlags? ReadFlags(JsonFieldReader reader, JsonElement line, string key)
    {
        return reader.ReadStructure(line, "imu_flags", key).Value is not { } flags
            ? null
            : new F24ImuFlags(
                reader.ReadBoolean(flags, "ravvedimento", key + ".ravvedimento").Value,
                reader.ReadBoolean(flags, "changed_properties", key + ".changed_properties").Value,
                reader.ReadBoolean(flags, "advance", key + ".advance").Value,
                reader.ReadBoolean(flags, "balance", key + ".balance").Value,
                reader.ReadInt(flags, "properties_count", key + ".properties_count").Value,
                reader.ReadDecimal(flags, "deduction", key + ".deduction").Value);
    }
}
