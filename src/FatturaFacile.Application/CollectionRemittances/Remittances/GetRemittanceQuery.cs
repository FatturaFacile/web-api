// <copyright file="GetRemittanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Gets a remittance with its receivables and returns.</summary>
/// <param name="Id">The remittance.</param>
public sealed record GetRemittanceQuery(Guid Id) : IQuery<RemittanceBatchDto>;
