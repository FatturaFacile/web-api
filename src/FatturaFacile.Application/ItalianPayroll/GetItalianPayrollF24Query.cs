// <copyright file="GetItalianPayrollF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Summarizes the taxes and contributions of a month of payroll to pay with the F24 form.</summary>
/// <param name="PeriodId">The period.</param>
public sealed record GetItalianPayrollF24Query(Guid PeriodId) : IQuery<ItalianPayrollF24SummaryDto>;
