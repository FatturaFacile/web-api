// <copyright file="TreasuryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Treasury.BankAccounts;
using FatturaFacile.Application.Treasury.Iban;
using FatturaFacile.Application.Treasury.Movements;
using FluentValidation;

namespace FatturaFacile.Api.Treasury;

/// <summary>
/// Reads the JSON bodies of the treasury forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class TreasuryPayload
{
    /// <summary>Reads a new bank account.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateBankAccountCommand> CreateBankAccountAsync(JsonElement body, IValidator<CreateBankAccountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateBankAccountCommand
        {
            BankName = reader.ReadString(body, "bank_name"),
            BranchName = reader.ReadString(body, "branch_name"),
            Iban = reader.ReadString(body, "iban"),
            BicSwift = reader.ReadString(body, "bic_swift"),
            QrIban = reader.ReadString(body, "qr_iban"),
            QrIid = reader.ReadString(body, "qr_iid"),
            BesrId = reader.ReadString(body, "besr_id"),
            PreferredPainVersion = reader.ReadString(body, "preferred_pain_version"),
            ReconciliationTolerance = reader.ReadDecimal(body, "reconciliation_tolerance"),
            ReconciliationMaxFee = reader.ReadDecimal(body, "reconciliation_max_fee"),
            AccountNumber = reader.ReadString(body, "account_number"),
            Currency = reader.ReadString(body, "currency"),
            AccountType = reader.ReadString(body, "account_type"),
            GlAccountId = reader.ReadGuid(body, "gl_account_id"),
            OverdraftLimit = reader.ReadDecimal(body, "overdraft_limit"),
            CreditLineLimit = reader.ReadDecimal(body, "credit_line_limit"),
            OpeningBalance = reader.ReadDecimal(body, "opening_balance"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a bank account.</summary>
    /// <param name="id">The bank account.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateBankAccountCommand> UpdateBankAccountAsync(Guid id, JsonElement body, IValidator<UpdateBankAccountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateBankAccountCommand(id)
        {
            BankName = reader.ReadString(body, "bank_name"),
            BranchName = reader.ReadString(body, "branch_name"),
            Iban = reader.ReadString(body, "iban"),
            BicSwift = reader.ReadString(body, "bic_swift"),
            QrIban = reader.ReadString(body, "qr_iban"),
            QrIid = reader.ReadString(body, "qr_iid"),
            BesrId = reader.ReadString(body, "besr_id"),
            PreferredPainVersion = reader.ReadString(body, "preferred_pain_version"),
            ReconciliationTolerance = reader.ReadDecimal(body, "reconciliation_tolerance"),
            ReconciliationMaxFee = reader.ReadDecimal(body, "reconciliation_max_fee"),
            AccountNumber = reader.ReadString(body, "account_number"),
            Currency = reader.ReadString(body, "currency"),
            AccountType = reader.ReadString(body, "account_type"),
            GlAccountId = reader.ReadGuid(body, "gl_account_id"),
            OverdraftLimit = reader.ReadDecimal(body, "overdraft_limit"),
            CreditLineLimit = reader.ReadDecimal(body, "credit_line_limit"),
            OpeningBalance = reader.ReadDecimal(body, "opening_balance"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a transfer between two bank accounts.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<TransferBankFundsCommand> TransferAsync(JsonElement body, IValidator<TransferBankFundsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransferBankFundsCommand
        {
            FromBankAccountId = reader.ReadGuid(body, "from_bank_account_id"),
            ToBankAccountId = reader.ReadGuid(body, "to_bank_account_id"),
            Amount = reader.ReadDecimal(body, "amount"),
            TransferDate = reader.ReadDateOnly(body, "transfer_date"),
            Description = reader.ReadString(body, "description"),
            IdempotencyKey = reader.ReadString(body, "idempotency_key"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a bank fee or interest.</summary>
    /// <param name="id">The bank account.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<PostBankChargeCommand> ChargeAsync(Guid id, JsonElement body, IValidator<PostBankChargeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PostBankChargeCommand(id)
        {
            MovementType = reader.ReadString(body, "movement_type"),
            Amount = reader.ReadDecimal(body, "amount"),
            MovementDate = reader.ReadDateOnly(body, "movement_date"),
            Description = reader.ReadString(body, "description"),
            IdempotencyKey = reader.ReadString(body, "idempotency_key"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an IBAN to check.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<CheckIbanQuery> CheckIbanAsync(JsonElement body, IValidator<CheckIbanQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CheckIbanQuery { Iban = reader.ReadString(body, "iban") };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }
}
