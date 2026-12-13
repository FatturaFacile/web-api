// <copyright file="CollectionRemittancesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CollectionRemittances.CreditLines;
using FatturaFacile.Application.CollectionRemittances.Mandates;
using FluentValidation;

namespace FatturaFacile.Api.CollectionRemittances;

/// <summary>Reads the JSON bodies of the collection forms, reporting values of the wrong type with the validation errors.</summary>
public static class CollectionRemittancesPayload
{
    /// <summary>Reads a new credit line.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateCreditLineCommand> CreditLineAsync(JsonElement body, IValidator<CreateCreditLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCreditLineCommand
        {
            CompanyBankAccountId = reader.ReadGuid(body, "company_bank_account_id"),
            FacilityType = reader.ReadString(body, "facility_type"),
            GrantedLimitAmount = reader.ReadDecimal(body, "granted_limit_amount"),
            InterestRatePercentage = reader.ReadDecimal(body, "interest_rate_percentage"),
            CommissionFeeAmount = reader.ReadDecimal(body, "commission_fee_amount"),
            AdvancePercentage = reader.ReadDecimal(body, "advance_percentage"),
            Currency = reader.ReadString(body, "currency"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a credit line.</summary>
    /// <param name="id">The line.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateCreditLineCommand> CreditLineChangeAsync(Guid id, JsonElement body, IValidator<UpdateCreditLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCreditLineCommand
        {
            Id = id,
            CompanyBankAccountId = reader.ReadGuid(body, "company_bank_account_id"),
            FacilityType = reader.ReadString(body, "facility_type"),
            GrantedLimitAmount = reader.ReadDecimal(body, "granted_limit_amount"),
            InterestRatePercentage = reader.ReadDecimal(body, "interest_rate_percentage"),
            CommissionFeeAmount = reader.ReadDecimal(body, "commission_fee_amount"),
            AdvancePercentage = reader.ReadDecimal(body, "advance_percentage"),
            Currency = reader.ReadString(body, "currency"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new mandate.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateMandateCommand> MandateAsync(JsonElement body, IValidator<CreateMandateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateMandateCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            CompanyBankAccountId = reader.ReadGuid(body, "company_bank_account_id"),
            SchemeType = reader.ReadString(body, "scheme_type"),
            UniqueMandateReference = reader.ReadString(body, "unique_mandate_reference"),
            CreditorIdentifier = reader.ReadString(body, "creditor_identifier"),
            DebtorIban = reader.ReadString(body, "debtor_iban"),
            DebtorBic = reader.ReadString(body, "debtor_bic"),
            DebtorName = reader.ReadString(body, "debtor_name"),
            DebtorAddress = reader.ReadString(body, "debtor_address"),
            SequenceType = reader.ReadString(body, "sequence_type"),
            SignedAt = reader.ReadDateOnly(body, "signed_at"),
            EsrQrrReferencePrefix = reader.ReadString(body, "esr_qrr_reference_prefix"),
            BankMandateRegistered = reader.ReadBoolean(body, "bank_mandate_registered"),
            DebtorIsBusiness = reader.ReadBoolean(body, "debtor_is_business"),
            EbillDirectDebitActive = reader.ReadBoolean(body, "ebill_direct_debit_active"),
            EbillTransitionStatus = reader.ReadString(body, "ebill_transition_status"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a mandate.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateMandateCommand> MandateChangeAsync(Guid id, JsonElement body, IValidator<UpdateMandateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateMandateCommand
        {
            Id = id,
            CustomerId = reader.ReadGuid(body, "customer_id"),
            CompanyBankAccountId = reader.ReadGuid(body, "company_bank_account_id"),
            SchemeType = reader.ReadString(body, "scheme_type"),
            UniqueMandateReference = reader.ReadString(body, "unique_mandate_reference"),
            CreditorIdentifier = reader.ReadString(body, "creditor_identifier"),
            DebtorIban = reader.ReadString(body, "debtor_iban"),
            DebtorBic = reader.ReadString(body, "debtor_bic"),
            DebtorName = reader.ReadString(body, "debtor_name"),
            DebtorAddress = reader.ReadString(body, "debtor_address"),
            SequenceType = reader.ReadString(body, "sequence_type"),
            SignedAt = reader.ReadDateOnly(body, "signed_at"),
            EsrQrrReferencePrefix = reader.ReadString(body, "esr_qrr_reference_prefix"),
            BankMandateRegistered = reader.ReadBoolean(body, "bank_mandate_registered"),
            DebtorIsBusiness = reader.ReadBoolean(body, "debtor_is_business"),
            EbillDirectDebitActive = reader.ReadBoolean(body, "ebill_direct_debit_active"),
            EbillTransitionStatus = reader.ReadString(body, "ebill_transition_status"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a revocation.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RevokeMandateCommand> RevocationAsync(Guid id, JsonElement body, IValidator<RevokeMandateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new RevokeMandateCommand(id, reader.ReadString(body, "reason")), validator, cancellationToken);
    }
}
