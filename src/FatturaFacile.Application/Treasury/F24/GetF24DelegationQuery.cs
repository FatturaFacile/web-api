// <copyright file="GetF24DelegationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Gets a delegation with its lines.</summary>
/// <param name="Id">The delegation.</param>
public sealed record GetF24DelegationQuery(Guid Id) : IQuery<F24DelegationDto>;
