// <copyright file="GetChainQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Gets the full graph of a chain: plan, links with the per-VAT breakdown, deposits, deduction lines, matrix and ledger entries.
/// </summary>
/// <param name="ChainId">The chain.</param>
public sealed record GetChainQuery(Guid ChainId) : IQuery<ChainDetailDto>;
