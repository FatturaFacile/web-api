// <copyright file="IStatutoryStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The rules of a jurisdiction for the statutory statements.</summary>
public interface IStatutoryStrategy
{
    /// <summary>Gets the jurisdiction: IT or CH.</summary>
    public string Jurisdiction { get; }

    /// <summary>Gets the article of the profit allocation.</summary>
    public string AllocationArticle { get; }

    /// <summary>Gets the PDF/A profile of the documents.</summary>
    public string PdfAProfile { get; }

    /// <summary>Gets the name of the cash flow statement rule.</summary>
    public string CashFlowLabel { get; }

    /// <summary>Gets the version of the taxonomy.</summary>
    public string TaxonomyVersion { get; }

    /// <summary>Gets the taxonomy of the XBRL instance.</summary>
    public XbrlTaxonomy Taxonomy { get; }

    /// <summary>Gets the income statement methods of a standard.</summary>
    /// <param name="standard">The standard.</param>
    /// <returns>The methods.</returns>
    public IReadOnlyList<string> IncomeStatementMethods(string standard);

    /// <summary>Tells whether the cash flow statement is mandatory.</summary>
    /// <param name="standard">The standard.</param>
    /// <param name="metrics">The size figures.</param>
    /// <returns><see langword="true"/> when mandatory.</returns>
    public bool CashFlowRequired(string standard, EntityMetricsDto metrics);

    /// <summary>Checks the dimensional thresholds.</summary>
    /// <param name="metrics">The size figures.</param>
    /// <param name="standard">The chosen standard.</param>
    /// <returns>The check.</returns>
    public EligibilityDto EvaluateEligibility(EntityMetricsDto metrics, string standard);

    /// <summary>Gets the rounding lines.</summary>
    /// <param name="method">The income statement method.</param>
    /// <returns>The codes.</returns>
    public RoundingCodes RoundingCodes(string method);

    /// <summary>Gets the structure of the notes.</summary>
    /// <param name="standard">The standard.</param>
    /// <returns>The sections and tables.</returns>
    public NoteStructureDto NoteStructure(string standard);
}
