// <copyright file="GetClmContractQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Gets the 360 degree view of a contract: its clauses, obligations, versions, links and signature workflows, the days left
/// to the notice deadline and the financial summary.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record GetClmContractQuery(Guid Id) : IQuery<ClmContractDetailDto>;
