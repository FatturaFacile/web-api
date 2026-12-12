// <copyright file="ListRmaPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Policies;

/// <summary>
/// Lists the return policies of the company ("GET /api/v1/rma-engine/policies", Laravel "PolicyController@index").
/// </summary>
public sealed record ListRmaPoliciesQuery : IQuery<IReadOnlyList<RmaPolicyDto>>;
