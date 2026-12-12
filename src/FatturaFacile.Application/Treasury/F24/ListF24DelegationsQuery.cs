// <copyright file="ListF24DelegationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Lists the delegations, newest payment date first, without lines.</summary>
/// <param name="Status">The status to keep.</param>
public sealed record ListF24DelegationsQuery(string? Status) : IQuery<IReadOnlyList<F24DelegationDto>>;
