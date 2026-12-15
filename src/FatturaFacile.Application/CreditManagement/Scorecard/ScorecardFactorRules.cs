// <copyright file="ScorecardFactorRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FluentValidation.Results;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>The rules of a scorecard factor (Laravel "ScorecardFactorRequest").</summary>
public static class ScorecardFactorRules
{
    private const int MaxCodeLength = 40;
    private const int MaxSortOrder = 65_000;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">The presence of the mandatory fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, IScorecardFactorBody body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "code", body.Code, presence, MaxCodeLength);
        if (body.Code.Value is { Length: > 0 and <= MaxCodeLength } code && !IsCode(code))
        {
            ContractRules.Add(failures, "code", "The code field format is invalid.");
        }

        ContractRules.Text(failures, "name", body.Name, presence, 120);
        ContractRules.OneOf(failures, "source", body.Source, presence, ScorecardFactorSources.All);
        ContractRules.Amount(failures, "weight", body.Weight, presence, 0m, 100m, minExclusive: true);
        if (body.SortOrder.Value is { } order && (order < 0 || order > MaxSortOrder))
        {
            ContractRules.Add(failures, "sort_order", $"The sort order field must be between 0 and {MaxSortOrder.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>Copies the sent fields to a factor.</summary>
    /// <param name="factor">The factor.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(CreditScorecardFactor factor, IScorecardFactorBody body)
    {
        ArgumentNullException.ThrowIfNull(factor);
        ArgumentNullException.ThrowIfNull(body);
        factor.Code = body.Code.Value ?? factor.Code;
        factor.Name = body.Name.Value ?? factor.Name;
        factor.Source = body.Source.Value ?? factor.Source;
        factor.Weight = body.Weight.Value ?? factor.Weight;
        factor.IsActive = body.IsActive.Value ?? factor.IsActive;
        factor.SortOrder = body.SortOrder.Value ?? factor.SortOrder;
    }

    private static bool IsCode(string code) =>
        char.IsAsciiLetterLower(code[0]) && code.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '_');
}
