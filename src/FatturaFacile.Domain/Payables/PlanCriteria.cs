// <copyright file="PlanCriteria.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// The parameters that shape a payment run plan.
/// </summary>
/// <param name="Cutoff">The cutoff date: invoices due by then are proposed.</param>
/// <param name="Execution">The date the transfers are made: the cash discount is measured at it.</param>
/// <param name="IncludeSkonto">Whether the cash discount is taken when it is available.</param>
/// <param name="NetCredits">Whether supplier credit notes are offset against the invoices.</param>
/// <param name="Currency">The currency of the run.</param>
/// <param name="SelectAll">Whether every invoice given is taken, without testing its due date (the invoices were picked one by one).</param>
public sealed record PlanCriteria(DateOnly Cutoff, DateOnly Execution, bool IncludeSkonto, bool NetCredits, string Currency, bool SelectAll);
