// <copyright file="GroupJournalRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The rules a manual adjustment follows.</summary>
public static class GroupJournalRules
{
    /// <summary>Requires at least two one-sided lines of entities of the perimeter that balance.</summary>
    /// <param name="inputs">The lines.</param>
    /// <param name="known">The entities of the perimeter.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">A line is not valid or the journal does not balance.</exception>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">A line names an entity outside the perimeter.</exception>
    public static void Check(IReadOnlyList<JournalLineInput> inputs, IReadOnlySet<Guid> known)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(known);
        if (inputs.Count < 2)
        {
            throw GroupConsolidationErrors.JournalLinesMissing();
        }

        for (var index = 0; index < inputs.Count; index++)
        {
            var debit = GroupMath.Round(inputs[index].Debit ?? 0m);
            var credit = GroupMath.Round(inputs[index].Credit ?? 0m);
            if (debit < 0m || credit < 0m || (debit > 0m) == (credit > 0m))
            {
                throw GroupConsolidationErrors.JournalLineInvalid(index + 1);
            }

            if (inputs[index].NodeId is { } node && !known.Contains(node))
            {
                throw GroupConsolidationErrors.NodeNotFound();
            }
        }

        var debits = inputs.Sum(l => GroupMath.Round(l.Debit ?? 0m));
        var credits = inputs.Sum(l => GroupMath.Round(l.Credit ?? 0m));
        if (debits != credits)
        {
            throw GroupConsolidationErrors.JournalUnbalanced(GroupMath.Text(debits), GroupMath.Text(credits));
        }
    }
}
