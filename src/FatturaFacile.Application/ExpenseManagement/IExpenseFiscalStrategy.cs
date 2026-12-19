// <copyright file="IExpenseFiscalStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The fiscal rules of the expense reports of a jurisdiction (Italy: nota spese, Switzerland: Spesenreglement).</summary>
public interface IExpenseFiscalStrategy
{
    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; }

    /// <summary>Gets the codes of the fiscal notices the client shows.</summary>
    public IReadOnlyList<string> NoticeCodes { get; }

    /// <summary>Assesses an expense line: VAT recovery, traceability and violations.</summary>
    /// <param name="facts">The facts of the line.</param>
    /// <returns>The assessment.</returns>
    public ExpenseLineAssessment AssessLine(ExpenseLineFacts facts);

    /// <summary>Finds the cost per kilometre of a journey.</summary>
    /// <param name="request">The question.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    public Task<ExpenseResolvedMileageRate> ResolveMileageRateAsync(ExpenseMileageRateRequest request, CancellationToken cancellationToken);

    /// <summary>Works out the per-diem allowance of a trip.</summary>
    /// <param name="facts">The facts of the trip.</param>
    /// <returns>The allowance.</returns>
    public ExpensePerDiemResult CalculatePerDiem(ExpensePerDiemFacts facts);
}
