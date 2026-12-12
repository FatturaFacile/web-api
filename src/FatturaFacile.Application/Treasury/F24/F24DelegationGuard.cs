// <copyright file="F24DelegationGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The states that allow a change.</summary>
public static class F24DelegationGuard
{
    /// <summary>Tells whether the flow has been exported and waits for its outcome.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <returns><see langword="true"/> for a generated or submitted delegation.</returns>
    public static bool IsExported(F24Delegation delegation)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        return string.Equals(delegation.Status, F24DelegationStatuses.Generated, StringComparison.Ordinal)
            || string.Equals(delegation.Status, F24DelegationStatuses.Submitted, StringComparison.Ordinal);
    }

    /// <summary>Tells whether a delegation is a draft or validated.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <returns><see langword="true"/> when it can be changed.</returns>
    public static bool IsEditable(F24Delegation delegation)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        return string.Equals(delegation.Status, F24DelegationStatuses.Draft, StringComparison.Ordinal)
            || string.Equals(delegation.Status, F24DelegationStatuses.Validated, StringComparison.Ordinal);
    }

    /// <summary>Refuses the change of a delegation that is generated or later.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The delegation is not editable.</exception>
    public static void EnsureEditable(F24Delegation delegation)
    {
        if (!IsEditable(delegation))
        {
            throw F24Errors.NotEditable();
        }
    }
}
