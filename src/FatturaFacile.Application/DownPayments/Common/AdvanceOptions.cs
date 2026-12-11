// <copyright file="AdvanceOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// What a caller states for the header of an advance invoice or pro-forma request: everything else comes from the chain.
/// </summary>
/// <param name="Date">The date of the document; today on the calendar of the company when omitted.</param>
/// <param name="DueDate">The due date; thirty days after the date when omitted.</param>
/// <param name="Label">The label of the line; the milestone of the installment, else the number of the chain, when omitted.</param>
public sealed record AdvanceOptions(DateOnly? Date, DateOnly? DueDate, string? Label);
