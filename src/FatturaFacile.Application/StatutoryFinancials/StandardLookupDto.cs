// <copyright file="StandardLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>An accounting standard of the screens.</summary>
public sealed record StandardLookupDto
{
    /// <summary>Gets the value.</summary>
    public string Value { get; init; } = string.Empty;

    /// <summary>Gets IT or CH.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets ord, abb or micro.</summary>
    public string Scheme { get; init; } = string.Empty;

    /// <summary>Gets the legal reference.</summary>
    public string LegalReference { get; init; } = string.Empty;

    /// <summary>Gets the translated name.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the translated description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the income statement methods.</summary>
    public IReadOnlyList<string> IncomeStatementMethods { get; init; } = [];

    /// <summary>Gets the cash flow methods.</summary>
    public IReadOnlyList<string> CashFlowMethods { get; init; } = [];

    /// <summary>Gets "OIC 10" or "FER 4".</summary>
    public string CashFlowLabel { get; init; } = string.Empty;

    /// <summary>Gets the PDF/A profile.</summary>
    public string PdfaProfile { get; init; } = string.Empty;

    /// <summary>Gets the structure of the notes.</summary>
    public NoteStructureDto Notes { get; init; } = new([], []);
}
