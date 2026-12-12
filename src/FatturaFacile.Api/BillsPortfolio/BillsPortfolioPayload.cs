// <copyright file="BillsPortfolioPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.BillsPortfolio.AccountDefaults;
using FatturaFacile.Application.BillsPortfolio.Effects;
using FatturaFacile.Application.BillsPortfolio.StampRules;
using FluentValidation;

namespace FatturaFacile.Api.BillsPortfolio;

/// <summary>
/// Reads the JSON bodies of the portfolio forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class BillsPortfolioPayload
{
    /// <summary>Reads an effect to register.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RegisterEffectCommand> RegisterEffectAsync(JsonElement body, IValidator<RegisterEffectCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterEffectCommand
        {
            EffectType = reader.ReadString(body, "effect_type"),
            EffectNumber = reader.ReadString(body, "effect_number"),
            IssueDate = reader.ReadDateOnly(body, "issue_date"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            ReceivedOn = reader.ReadDateOnly(body, "received_on"),
            Amount = reader.ReadDecimal(body, "amount"),
            Currency = reader.ReadString(body, "currency"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            Allocations = reader.ReadArray(body, "allocations").Select((row, index) => Allocation(reader, row, index)),
            PaymentPlace = reader.ReadString(body, "payment_place"),
            DomicileBankName = reader.ReadString(body, "domicile_bank_name"),
            Abi = reader.ReadString(body, "abi"),
            Cab = reader.ReadString(body, "cab"),
            Iban = reader.ReadString(body, "iban"),
            SwissIid = reader.ReadString(body, "swiss_iid"),
            Bic = reader.ReadString(body, "bic"),
            DrawerName = reader.ReadString(body, "drawer_name"),
            DraweeName = reader.ReadString(body, "drawee_name"),
            PayeeName = reader.ReadString(body, "payee_name"),
            StampDutyDeclared = reader.ReadDecimal(body, "stamp_duty_declared"),
            ValueDays = reader.ReadInt(body, "value_days"),
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an effect.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateEffectCommand> UpdateEffectAsync(Guid id, JsonElement body, IValidator<UpdateEffectCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateEffectCommand
        {
            Id = id,
            PaymentPlace = reader.ReadString(body, "payment_place"),
            DomicileBankName = reader.ReadString(body, "domicile_bank_name"),
            Abi = reader.ReadString(body, "abi"),
            Cab = reader.ReadString(body, "cab"),
            Iban = reader.ReadString(body, "iban"),
            SwissIid = reader.ReadString(body, "swiss_iid"),
            Bic = reader.ReadString(body, "bic"),
            DrawerName = reader.ReadString(body, "drawer_name"),
            DraweeName = reader.ReadString(body, "drawee_name"),
            PayeeName = reader.ReadString(body, "payee_name"),
            StampDutyDeclared = reader.ReadDecimal(body, "stamp_duty_declared"),
            ValueDays = reader.ReadInt(body, "value_days"),
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a stamp duty calculation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<CalculateStampDutyQuery> CalculateStampDutyAsync(JsonElement body, IValidator<CalculateStampDutyQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CalculateStampDutyQuery
        {
            EffectType = reader.ReadString(body, "effect_type"),
            Amount = reader.ReadDecimal(body, "amount"),
            StampDutyDeclared = reader.ReadDecimal(body, "stamp_duty_declared"),
            IssueDate = reader.ReadDateOnly(body, "issue_date"),
            Country = reader.ReadString(body, "country"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a stamp rule to create.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateStampRuleCommand> CreateStampRuleAsync(JsonElement body, IValidator<CreateStampRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateStampRuleCommand
        {
            Country = reader.ReadString(body, "country"),
            EffectType = reader.ReadString(body, "effect_type"),
            RatePerMille = reader.ReadDecimal(body, "rate_per_mille"),
            RoundingUnit = reader.ReadDecimal(body, "rounding_unit"),
            MinAmount = reader.ReadDecimal(body, "min_amount"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            LegalReference = reader.ReadString(body, "legal_reference"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a stamp rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateStampRuleCommand> UpdateStampRuleAsync(Guid id, JsonElement body, IValidator<UpdateStampRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateStampRuleCommand
        {
            Id = id,
            Country = reader.ReadString(body, "country"),
            EffectType = reader.ReadString(body, "effect_type"),
            RatePerMille = reader.ReadDecimal(body, "rate_per_mille"),
            RoundingUnit = reader.ReadDecimal(body, "rounding_unit"),
            MinAmount = reader.ReadDecimal(body, "min_amount"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            LegalReference = reader.ReadString(body, "legal_reference"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the account of a posting role.</summary>
    /// <param name="role">The role.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SaveAccountDefaultCommand> SaveAccountDefaultAsync(string role, JsonElement body, IValidator<SaveAccountDefaultCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveAccountDefaultCommand
        {
            Role = role,
            AccountCode = reader.ReadString(body, "account_code"),
            AccountName = reader.ReadString(body, "account_name"),
            AccountType = reader.ReadString(body, "account_type"),
            NormalBalance = reader.ReadString(body, "normal_balance"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static EffectAllocationInput Allocation(JsonFieldReader reader, JsonElement row, int index)
    {
        var prefix = "allocations." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new EffectAllocationInput(
            reader.ReadGuid(row, "invoice_installment_id", prefix + "invoice_installment_id").Value,
            reader.ReadGuid(row, "ap_open_item_id", prefix + "ap_open_item_id").Value,
            reader.ReadDecimal(row, "amount", prefix + "amount").Value);
    }
}
