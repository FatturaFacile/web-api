// <copyright file="SaveSalesTargetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Validates <see cref="SaveSalesTargetCommand"/> with the rules of Laravel "SaveSalesTargetRequest": the target belongs to a
/// representative or to a team, never to both; the period, the amount and the currency are required.
/// </summary>
public sealed class SaveSalesTargetCommandValidator : AbstractValidator<SaveSalesTargetCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveSalesTargetCommandValidator"/> class.
    /// </summary>
    /// <param name="representatives">The sales representatives of the tenant.</param>
    /// <param name="teams">The sales teams of the tenant.</param>
    public SaveSalesTargetCommandValidator(IRepository<SalesRepresentative> representatives, IRepository<SalesTeam> teams)
    {
        ArgumentNullException.ThrowIfNull(representatives);
        ArgumentNullException.ThrowIfNull(teams);

        _ = RuleFor(c => c.SalesRepresentativeId.Value)
            .NotNull()
            .When(c => c.SalesTeamId.Value is null)
            .WithMessage("The sales representative id field is required when sales team id is not present.")
            .OverridePropertyName("sales_representative_id");

        _ = RuleFor(c => c.SalesRepresentativeId.Value)
            .Cascade(CascadeMode.Stop)
            .Must((command, id) => id is null || command.SalesTeamId.Value is null)
            .WithMessage("The sales representative id field prohibits sales team id from being present.")
            .MustAsync(async (id, cancellationToken) => id is not { } value || await representatives.AnyAsync(r => r.Id == value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected sales representative id is invalid.")
            .OverridePropertyName("sales_representative_id");

        _ = RuleFor(c => c.SalesTeamId.Value)
            .MustAsync(async (id, cancellationToken) => id is not { } value || await teams.AnyAsync(t => t.Id == value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected sales team id is invalid.")
            .OverridePropertyName("sales_team_id");

        _ = RuleFor(c => c.PeriodStart.Value)
            .NotNull()
            .WithMessage("The period start field is required.")
            .OverridePropertyName("period_start");

        _ = RuleFor(c => c.PeriodEnd.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The period end field is required.")
            .Must((command, end) => command.PeriodStart.Value is not { } start || end >= start)
            .WithMessage("The period end field must be a date after or equal to period start.")
            .OverridePropertyName("period_end");

        _ = RuleFor(c => c.TargetAmount.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The target amount field is required.")
            .GreaterThan(0m)
            .WithMessage("The target amount field must be greater than 0.")
            .OverridePropertyName("target_amount");

        _ = RuleFor(c => c.Currency.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The currency field is required.")
            .Must(value => value!.Trim().Length == 3)
            .WithMessage("The currency field must be 3 characters.")
            .OverridePropertyName("currency");
    }
}
