// <copyright file="ListPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Lists the dunning policies with their levels; a company without any gets the two standard ones first.</summary>
public sealed record ListPoliciesQuery : IQuery<IReadOnlyList<PolicyDto>>;
