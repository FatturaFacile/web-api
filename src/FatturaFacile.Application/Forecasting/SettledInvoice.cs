// <copyright file="SettledInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>A receivable settled in full.</summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="SettledAt">The day the last payment arrived.</param>
public sealed record SettledInvoice(Guid CustomerId, DateOnly DueDate, DateOnly SettledAt);
