// <copyright file="ItalianPayrollPeriodSaved.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The result of opening a period: the period, and whether it was created now or already existed.</summary>
/// <param name="Period">The period.</param>
/// <param name="Created">True when the period was created by the request.</param>
public sealed record ItalianPayrollPeriodSaved(ItalianPayrollPeriodDto Period, bool Created);
