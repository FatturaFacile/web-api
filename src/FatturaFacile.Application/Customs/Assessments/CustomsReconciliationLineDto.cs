// <copyright file="CustomsReconciliationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>One document compared with the ledger.</summary>
/// <param name="Mrn">The movement reference number.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="Version">The latest version.</param>
/// <param name="Assessed">What customs assessed.</param>
/// <param name="Ledger">What the customs payable account holds.</param>
/// <param name="Difference">Assessed less ledger.</param>
/// <param name="Matches">Whether they agree.</param>
public sealed record CustomsReconciliationLineDto(string Mrn, string DocumentType, int Version, decimal Assessed, decimal Ledger, decimal Difference, bool Matches);
