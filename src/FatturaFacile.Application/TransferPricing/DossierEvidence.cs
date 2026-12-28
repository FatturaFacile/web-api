// <copyright file="DossierEvidence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The evidence attached to the dossier.</summary>
/// <param name="InvoiceSchedule">The invoices.</param>
/// <param name="Contracts">The contracts.</param>
/// <param name="Runs">The runs.</param>
public sealed record DossierEvidence(
    IReadOnlyList<DossierInvoiceRow> InvoiceSchedule,
    IReadOnlyList<DossierContract> Contracts,
    IReadOnlyList<DossierRunSummary> Runs);
