// <copyright file="RebateContributionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Rebates;
using FluentValidation.Results;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// The field rules of the contribution form, worded like the Laravel "ContributionRequest". A creation requires every field, a change
/// only validates the fields it sends.
/// </summary>
public static class RebateContributionRules
{
    private const decimal MaxAmount = 9_999_999_999_999m;

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="description">The description.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="dueOn">The due date.</param>
    /// <param name="creating">Whether the contribution is created (every field is required) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, Optional<string?> kind, Optional<string?> description, Optional<decimal?> amount, Optional<DateOnly?> dueOn, bool creating)
    {
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.OneOf(failures, "kind", kind, presence, RebateContributionKinds.All);
        ContractRules.Text(failures, "description", description, presence, RebateContribution.DescriptionMaxLength);
        ContractRules.Amount(failures, "amount", amount, presence, 0m, MaxAmount, minExclusive: true);
        _ = ContractRules.Filled(failures, "due_on", dueOn, presence);
    }
}
