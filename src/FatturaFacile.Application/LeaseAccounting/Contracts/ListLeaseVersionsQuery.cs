// <copyright file="ListLeaseVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>The measurements of a lease, oldest first.</summary>
/// <param name="Id">The lease.</param>
public sealed record ListLeaseVersionsQuery(Guid Id) : IQuery<IReadOnlyList<LeaseVersionDto>>;
