// <copyright file="GetItalianPayrollPeriodQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Reads an Italian payroll period.</summary>
/// <param name="Id">The period.</param>
public sealed record GetItalianPayrollPeriodQuery(Guid Id) : IQuery<ItalianPayrollPeriodDto>;
