// <copyright file="GovControlTestInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The result of a test of a control.</summary>
/// <param name="TestedOn">The day of the test.</param>
/// <param name="Result">pass, partial or fail.</param>
/// <param name="SampleSize">The items sampled.</param>
/// <param name="ExceptionsFound">The exceptions found.</param>
/// <param name="Notes">The notes.</param>
/// <param name="EvidenceDocumentIds">The DMS documents used as evidence.</param>
/// <param name="RaiseFinding">Whether a failed or partial test raises a finding.</param>
public sealed record GovControlTestInput(
    DateOnly? TestedOn,
    string? Result,
    int? SampleSize = null,
    int? ExceptionsFound = null,
    string? Notes = null,
    IReadOnlyList<Guid>? EvidenceDocumentIds = null,
    bool? RaiseFinding = null);
