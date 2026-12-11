// <copyright file="UpdateSubscriptionPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Validates <see cref="UpdateSubscriptionPlanCommand"/>, worded like the Laravel "UpdatePlanRequest".
/// </summary>
public sealed class UpdateSubscriptionPlanCommandValidator : AbstractValidator<UpdateSubscriptionPlanCommand>
{
    private const int MaxTrialDays = 730;

    private const decimal MaxPercent = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSubscriptionPlanCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The ledger accounts.</param>
    public UpdateSubscriptionPlanCommandValidator(IRepository<LedgerAccount> accounts)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.RequiredWhenSent, SubscriptionPlan.NameMaxLength);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, SubscriptionPlan.DescriptionMaxLength);
            _ = ContractRules.Filled(failures, "is_active", command.IsActive, Presence.RequiredWhenSent);
            ContractRules.Amount(failures, "tax_rate", command.TaxRate, Presence.Optional, 0m, MaxPercent);
            ClmValidation.Whole(failures, "trial_period_days", command.TrialPeriodDays, Presence.RequiredWhenSent, 0, MaxTrialDays);
            ContractRules.Amount(failures, "renewal_price_increase_percent", command.RenewalPriceIncreasePercent, Presence.RequiredWhenSent, 0m, MaxPercent);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await CheckAccountAsync(accounts, failures, "revenue_account_id", command.RevenueAccountId, cancellationToken).ConfigureAwait(false);
            await CheckAccountAsync(accounts, failures, "deferred_revenue_account_id", command.DeferredRevenueAccountId, cancellationToken).ConfigureAwait(false);
        });
    }

    private static async Task CheckAccountAsync(IRepository<LedgerAccount> accounts, ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        if (value.Value is { } id && !await accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }
}
