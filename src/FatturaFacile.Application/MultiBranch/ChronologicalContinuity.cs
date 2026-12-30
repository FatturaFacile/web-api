// <copyright file="ChronologicalContinuity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The date rules of a new number of a sequence.</summary>
public static class ChronologicalContinuity
{
    /// <summary>Refuses a date outside the fiscal year and, with the strict lock, a date before the newest document.</summary>
    /// <param name="strict">Whether the chronological lock is on.</param>
    /// <param name="lastIssued">The date of the newest document.</param>
    /// <param name="documentDate">The date of the new document.</param>
    /// <param name="lastNumber">The last number as printed.</param>
    /// <param name="fiscalYear">The fiscal year of the sequence.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The date is outside the fiscal year.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The date is before the newest document.</exception>
    public static void Ensure(bool strict, DateOnly? lastIssued, DateOnly documentDate, string lastNumber, int fiscalYear)
    {
        if (documentDate.Year != fiscalYear)
        {
            throw MultiBranchErrors.DocumentDateOutsideFiscalYear(documentDate, fiscalYear);
        }

        if (strict && lastIssued is { } last && documentDate < last)
        {
            throw MultiBranchErrors.ChronologicalOrderViolated(documentDate, last, lastNumber);
        }
    }
}
