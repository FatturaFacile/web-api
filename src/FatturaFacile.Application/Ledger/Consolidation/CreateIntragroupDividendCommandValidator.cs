// <copyright file="CreateIntragroupDividendCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="CreateIntragroupDividendCommand"/> (Laravel "StoreIntragroupDividendRequest"): payer and receiver are two members of
/// the group, the date is required, the amount is above 0 with at most four decimals and both accounts are required.
/// </summary>
public sealed class CreateIntragroupDividendCommandValidator : AbstractValidator<CreateIntragroupDividendCommand>
{
    private readonly ConsolidationMemberCheck _members;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateIntragroupDividendCommandValidator"/> class.
    /// </summary>
    /// <param name="members">The member check.</param>
    public CreateIntragroupDividendCommandValidator(ConsolidationMemberCheck members)
    {
        _members = members;
        _ = RuleFor(c => c.PayerTenantId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The payer tenant id field is required.")
            .MustAsync(IsMemberAsync)
            .WithMessage(ConsolidationErrors.NotAMemberMessage)
            .OverridePropertyName("payer_tenant_id");
        _ = RuleFor(c => c.ReceiverTenantId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The receiver tenant id field is required.")
            .Must((command, receiver) => receiver != command.PayerTenantId)
            .WithMessage("The receiver tenant id field and payer tenant id must be different.")
            .MustAsync(IsMemberAsync)
            .WithMessage(ConsolidationErrors.NotAMemberMessage)
            .OverridePropertyName("receiver_tenant_id");
        _ = RuleFor(c => c.DividendDate)
            .NotNull()
            .WithMessage("The dividend date field is required.")
            .OverridePropertyName("dividend_date");
        _ = RuleFor(c => c.Amount)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The amount field is required.")
            .Must(value => value > 0m)
            .WithMessage("The amount field must be greater than 0.")
            .Must(value => decimal.Round(value!.Value, IntragroupDividend.AmountDecimals, MidpointRounding.AwayFromZero) == value)
            .WithMessage("The amount field must have 0-4 decimal places.")
            .OverridePropertyName("amount");
        _ = RuleFor(c => c.IncomeAccountId)
            .NotNull()
            .WithMessage("The income account id field is required.")
            .OverridePropertyName("income_account_id");
        _ = RuleFor(c => c.EquityAccountId)
            .NotNull()
            .WithMessage("The equity account id field is required.")
            .OverridePropertyName("equity_account_id");
    }

    private Task<bool> IsMemberAsync(CreateIntragroupDividendCommand command, Guid? tenantId, CancellationToken cancellationToken) =>
        _members.IsMemberOrGroupMissingAsync(command.GroupId, tenantId, cancellationToken);
}
