// <copyright file="RebatesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Accruals;
using FatturaFacile.Application.Rebates.Agreements;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Contributions;
using FatturaFacile.Application.Rebates.Promotions;
using FatturaFacile.Application.Rebates.Proposals;
using FatturaFacile.Application.Rebates.Runs;
using FatturaFacile.Application.Rebates.Settlements;
using FluentValidation;

namespace FatturaFacile.Api.Rebates;

/// <summary>
/// Reads the JSON bodies of the rebates forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class RebatesPayload
{
    /// <summary>Reads a new agreement.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRebateAgreementCommand> CreateAgreementAsync(JsonElement body, IValidator<CreateRebateAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRebateAgreementCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Direction = reader.ReadString(body, "direction"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            TierMode = reader.ReadString(body, "tier_mode"),
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            Currency = reader.ReadString(body, "currency"),
            Notes = reader.ReadString(body, "notes"),
            RebateType = reader.ReadString(body, "rebate_type"),
            SupplierContractId = reader.ReadGuid(body, "supplier_contract_id"),
            FixedBonusTarget = reader.ReadDecimal(body, "fixed_bonus_target"),
            FixedBonusAmount = reader.ReadDecimal(body, "fixed_bonus_amount"),
            AccrualFrequency = reader.ReadString(body, "accrual_frequency"),
            AccrualAccountId = reader.ReadGuid(body, "accrual_account_id"),
            IncomeAccountId = reader.ReadGuid(body, "income_account_id"),
            Tiers = Tiers(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an agreement.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRebateAgreementCommand> UpdateAgreementAsync(Guid id, JsonElement body, IValidator<UpdateRebateAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRebateAgreementCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Direction = reader.ReadString(body, "direction"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            TierMode = reader.ReadString(body, "tier_mode"),
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            Currency = reader.ReadString(body, "currency"),
            Notes = reader.ReadString(body, "notes"),
            RebateType = reader.ReadString(body, "rebate_type"),
            SupplierContractId = reader.ReadGuid(body, "supplier_contract_id"),
            FixedBonusTarget = reader.ReadDecimal(body, "fixed_bonus_target"),
            FixedBonusAmount = reader.ReadDecimal(body, "fixed_bonus_amount"),
            AccrualFrequency = reader.ReadString(body, "accrual_frequency"),
            AccrualAccountId = reader.ReadGuid(body, "accrual_account_id"),
            IncomeAccountId = reader.ReadGuid(body, "income_account_id"),
            Tiers = Tiers(reader, body),
            Version = reader.ReadInt(body, "version"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new contribution.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static CreateRebateContributionCommand CreateContribution(Guid agreementId, JsonElement body, IValidator<CreateRebateContributionCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRebateContributionCommand(agreementId)
        {
            Kind = reader.ReadString(body, "kind"),
            Description = reader.ReadString(body, "description"),
            Amount = reader.ReadDecimal(body, "amount"),
            DueOn = reader.ReadDateOnly(body, "due_on"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the change of a contribution.</summary>
    /// <param name="contributionId">The contribution.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static UpdateRebateContributionCommand UpdateContribution(Guid contributionId, JsonElement body, IValidator<UpdateRebateContributionCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRebateContributionCommand(contributionId)
        {
            Kind = reader.ReadString(body, "kind"),
            Description = reader.ReadString(body, "description"),
            Amount = reader.ReadDecimal(body, "amount"),
            DueOn = reader.ReadDateOnly(body, "due_on"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of a calculation: the optional date.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The body, empty when none was sent.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The validated command.</returns>
    public static CalculateRebateCommand Calculate(Guid id, JsonElement? body, IValidator<CalculateRebateCommand> validator)
    {
        var reader = new JsonFieldReader();
        var json = JsonBody.OrEmpty(body);
        var command = new CalculateRebateCommand(id) { AsOf = reader.ReadDateOnly(json, "as_of") };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of a settlement: the VAT rate, the date and the notes.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The body, empty when none was sent.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The validated command.</returns>
    public static SettleRebateCommand Settle(Guid id, JsonElement? body, IValidator<SettleRebateCommand> validator)
    {
        var reader = new JsonFieldReader();
        var json = JsonBody.OrEmpty(body);
        var command = new SettleRebateCommand(id)
        {
            TaxRate = reader.ReadDecimal(json, "tax_rate"),
            SettledOn = reader.ReadDateOnly(json, "settled_on"),
            Notes = reader.ReadString(json, "notes"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of an accrual run: the optional period.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The body, empty when none was sent.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The validated command.</returns>
    public static CreateRebateAccrualRunCommand CreateRun(Guid id, JsonElement? body, IValidator<CreateRebateAccrualRunCommand> validator)
    {
        var reader = new JsonFieldReader();
        var json = JsonBody.OrEmpty(body);
        var command = new CreateRebateAccrualRunCommand(id)
        {
            PeriodEnd = reader.ReadDateOnly(json, "period_end"),
            PeriodStart = reader.ReadDateOnly(json, "period_start"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of the reversal of an accrual run: the reason.</summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The body, empty when none was sent.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The validated command.</returns>
    public static ReverseRebateAccrualRunCommand ReverseRun(Guid id, JsonElement? body, IValidator<ReverseRebateAccrualRunCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new ReverseRebateAccrualRunCommand(id) { Reason = reader.ReadString(JsonBody.OrEmpty(body), "reason") };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of a settlement proposal.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ProposeRebateSettlementCommand> ProposeSettlementAsync(Guid id, JsonElement body, IValidator<ProposeRebateSettlementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ProposeRebateSettlementCommand(id)
        {
            ExecutionMode = reader.ReadString(body, "execution_mode"),
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
            PassiveInvoiceId = reader.ReadGuid(body, "passive_invoice_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the submission of a settlement proposal.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The body, empty when none was sent.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The validated command.</returns>
    public static SubmitRebateSettlementCommand SubmitSettlement(Guid id, JsonElement? body, IValidator<SubmitRebateSettlementCommand> validator)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypes(new SubmitRebateSettlementCommand(id) { Version = reader.ReadInt(JsonBody.OrEmpty(body), "version") }, validator);
    }

    /// <summary>Reads the body of the approval of a settlement proposal.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The body, empty when none was sent.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The validated command.</returns>
    public static ApproveRebateSettlementCommand ApproveSettlement(Guid id, JsonElement? body, IValidator<ApproveRebateSettlementCommand> validator)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypes(new ApproveRebateSettlementCommand(id) { Version = reader.ReadInt(JsonBody.OrEmpty(body), "version") }, validator);
    }

    /// <summary>Reads the body of the cancellation of a settlement proposal.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The body, empty when none was sent.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The validated command.</returns>
    public static CancelRebateSettlementCommand CancelSettlement(Guid id, JsonElement? body, IValidator<CancelRebateSettlementCommand> validator)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypes(new CancelRebateSettlementCommand(id) { Version = reader.ReadInt(JsonBody.OrEmpty(body), "version") }, validator);
    }

    /// <summary>Reads the body of the execution of a settlement proposal.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The body, empty when none was sent.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The validated command.</returns>
    public static ExecuteRebateSettlementCommand ExecuteSettlement(Guid id, JsonElement? body, IValidator<ExecuteRebateSettlementCommand> validator)
    {
        var reader = new JsonFieldReader();
        var json = JsonBody.OrEmpty(body);
        var command = new ExecuteRebateSettlementCommand(id)
        {
            Version = reader.ReadInt(json, "version"),
            ExecutedOn = reader.ReadDateOnly(json, "executed_on"),
            PayablesAccountId = reader.ReadGuid(json, "payables_account_id"),
            VatAccountId = reader.ReadGuid(json, "vat_account_id"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads a new promotion.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateRebatePromotionCommand> CreatePromotionAsync(JsonElement body, IValidator<CreateRebatePromotionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRebatePromotionCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            DiscountType = reader.ReadString(body, "discount_type"),
            DiscountValue = reader.ReadDecimal(body, "discount_value"),
            ProductId = reader.ReadGuid(body, "product_id"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            MinQuantity = reader.ReadDecimal(body, "min_quantity"),
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a promotion.</summary>
    /// <param name="id">The promotion.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateRebatePromotionCommand> UpdatePromotionAsync(Guid id, JsonElement body, IValidator<UpdateRebatePromotionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRebatePromotionCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            DiscountType = reader.ReadString(body, "discount_type"),
            DiscountValue = reader.ReadDecimal(body, "discount_value"),
            ProductId = reader.ReadGuid(body, "product_id"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            MinQuantity = reader.ReadDecimal(body, "min_quantity"),
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(int index, string field) => $"tiers.{index.ToString(CultureInfo.InvariantCulture)}.{field}";

    private static Optional<IReadOnlyList<RebateTierInput>?> Tiers(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "tiers").Select((item, index) => new RebateTierInput(
            reader.ReadDecimal(item, "threshold_amount", Path(index, "threshold_amount")),
            reader.ReadDecimal(item, "rate_percent", Path(index, "rate_percent")),
            reader.ReadDecimal(item, "flat_amount", Path(index, "flat_amount"))));
}
