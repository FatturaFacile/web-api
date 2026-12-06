// <copyright file="ListDelegationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Delegations;

/// <summary>
/// Lists the access delegations of the active tenant, latest start first.
/// </summary>
public sealed record ListDelegationsQuery : IQuery<IReadOnlyList<DelegationDto>>;
