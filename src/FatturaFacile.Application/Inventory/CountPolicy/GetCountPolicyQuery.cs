// <copyright file="GetCountPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.CountPolicy;

/// <summary>
/// Gets the counting policy of the tenant (the defaults while the tenant has not saved one).
/// </summary>
public sealed record GetCountPolicyQuery : IQuery<CountPolicyDto>;
