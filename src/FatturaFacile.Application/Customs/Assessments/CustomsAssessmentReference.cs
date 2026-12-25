// <copyright file="CustomsAssessmentReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>A decision a channel lists.</summary>
/// <param name="Mrn">The movement reference number.</param>
/// <param name="Version">The version.</param>
/// <param name="DocumentType">The document type.</param>
public sealed record CustomsAssessmentReference(string Mrn, int Version, string DocumentType);
