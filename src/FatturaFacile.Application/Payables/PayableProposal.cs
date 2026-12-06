// <copyright file="PayableProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The plan of a payment run and what it was drawn from.
/// </summary>
/// <param name="Plan">The plan.</param>
/// <param name="Candidates">The invoices the criteria select (before the ticked items narrow them down).</param>
/// <param name="Credits">The open credit notes of the suppliers of those invoices.</param>
/// <param name="InRun">The due invoices that another run already reserves.</param>
public sealed record PayableProposal(
    PaymentRunPlan Plan,
    IReadOnlyList<PayableOpenItem> Candidates,
    IReadOnlyList<PayableOpenItem> Credits,
    IReadOnlyList<PayableOpenItem> InRun);
