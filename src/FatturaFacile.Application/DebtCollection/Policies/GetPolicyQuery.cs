// <copyright file="GetPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Gets a dunning policy with its levels.</summary>
/// <param name="Id">The policy.</param>
public sealed record GetPolicyQuery(Guid Id) : IQuery<PolicyDto>;
