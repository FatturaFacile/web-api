// <copyright file="PayrollSetupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The outcome of the set up of the Swiss payroll of the company.</summary>
/// <param name="Changed">Whether something was created.</param>
public sealed record PayrollSetupDto(bool Changed);
