// <copyright file="CustomsParsedAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>What the module reads out of an assessment decision.</summary>
public sealed record CustomsParsedAssessment
{
    /// <summary>Gets the document type.</summary>
    public required string DocumentType { get; init; }

    /// <summary>Gets the movement reference number.</summary>
    public required string Mrn { get; init; }

    /// <summary>Gets the version.</summary>
    public required int Version { get; init; }

    /// <summary>Gets the day of the document.</summary>
    public required DateOnly DocumentDate { get; init; }

    /// <summary>Gets the declaration number of the trader.</summary>
    public string? TraderDeclarationNumber { get; init; }

    /// <summary>Gets the duty assessed.</summary>
    public decimal DutyAmount { get; init; }

    /// <summary>Gets the VAT assessed.</summary>
    public decimal VatAmount { get; init; }

    /// <summary>Gets a value indicating whether the amount is not collected.</summary>
    public bool AmountNotCharged { get; init; }

    /// <summary>Gets the VAT of the goods items by rate.</summary>
    public IReadOnlyList<CustomsVatGroup> VatByRate { get; init; } = [];

    /// <summary>Gets where the document departs from the published schema.</summary>
    public IReadOnlyList<string> SchemaErrors { get; init; } = [];
}
