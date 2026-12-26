// <copyright file="OpenReceivable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>An issued receivable not yet collected in full.</summary>
/// <param name="Id">The invoice.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Number">The number of the invoice.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="OpenAmount">The open amount.</param>
/// <param name="Currency">The currency.</param>
public sealed record OpenReceivable(Guid Id, Guid CustomerId, string Number, DateOnly DueDate, decimal OpenAmount, string Currency);
