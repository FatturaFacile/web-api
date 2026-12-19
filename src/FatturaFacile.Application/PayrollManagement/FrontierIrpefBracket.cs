// <copyright file="FrontierIrpefBracket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A bracket of the IRPEF scale.</summary>
/// <param name="Upto">The upper limit in euro, or <see langword="null"/> for the last bracket.</param>
/// <param name="Rate">The rate in percent.</param>
public sealed record FrontierIrpefBracket(decimal? Upto, decimal Rate);
