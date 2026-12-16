// <copyright file="GetCaseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Gets a collection case with its invoices, strategy, actions, promises and disputes.</summary>
/// <param name="Id">The case.</param>
public sealed record GetCaseQuery(Guid Id) : IQuery<CollectionCaseDto>;
