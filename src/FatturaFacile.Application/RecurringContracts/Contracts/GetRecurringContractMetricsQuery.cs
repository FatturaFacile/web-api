// <copyright file="GetRecurringContractMetricsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Gets the counts and the recurring revenue (MRR, ARR) of the contracts.
/// </summary>
public sealed record GetRecurringContractMetricsQuery : IQuery<RecurringContractMetricsDto>;
