// <copyright file="GetCostAllocationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Allocates the cost of a payroll run to the cost centers of the employees.</summary>
/// <param name="Id">The run.</param>
public sealed record GetCostAllocationQuery(Guid Id) : IQuery<PayrollCostAllocationDto>;
