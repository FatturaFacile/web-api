// <copyright file="GetLeaseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Gets one lease with its schedule versions.</summary>
/// <param name="Id">The lease.</param>
public sealed record GetLeaseQuery(Guid Id) : IQuery<LeaseContractDto>;
