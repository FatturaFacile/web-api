// <copyright file="OverrideCostAccountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Validates <see cref="OverrideCostAccountCommand"/> with the inline rules of Laravel
/// "SupplierCostRuleController::overrideCostAccount": the account exists, and every line identifier is a UUID of a line of the
/// document.
/// </summary>
public sealed class OverrideCostAccountCommandValidator : AbstractValidator<OverrideCostAccountCommand>
{
    private readonly IRepository<PassiveInvoiceLine> _lines;

    /// <summary>
    /// Initializes a new instance of the <see cref="OverrideCostAccountCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The chart of accounts lookup.</param>
    /// <param name="lines">The line repository.</param>
    public OverrideCostAccountCommandValidator(IChartAccountLookup accounts, IRepository<PassiveInvoiceLine> lines)
    {
        _lines = lines;
        _ = RuleFor(c => c.CostAccountId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The cost account id field is required.")
            .MustAsync((id, cancellationToken) => accounts.ExistsAsync(id!.Value, cancellationToken))
            .WithMessage("The selected cost account id is invalid.")
            .OverridePropertyName("cost_account_id");
        _ = RuleFor(c => c.LineIds)
            .CustomAsync(ValidateLineIdsAsync)
            .When(c => c.LineIds is not null);
    }

    private async Task ValidateLineIdsAsync(IReadOnlyList<string>? lineIds, ValidationContext<OverrideCostAccountCommand> context, CancellationToken cancellationToken)
    {
        for (var index = 0; index < lineIds!.Count; index++)
        {
            var key = "line_ids." + index.ToString(CultureInfo.InvariantCulture);
            if (!Guid.TryParse(lineIds[index], CultureInfo.InvariantCulture, out var lineId))
            {
                context.AddFailure(key, $"The {key} field must be a valid UUID.");
                continue;
            }

            var invoiceId = context.InstanceToValidate.Id;
            if (!await _lines.AnyAsync(line => line.Id == lineId && line.PassiveInvoiceId == invoiceId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key, $"The selected {key} is invalid.");
            }
        }
    }
}
