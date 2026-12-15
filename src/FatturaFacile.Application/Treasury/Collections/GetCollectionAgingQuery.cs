// <copyright file="GetCollectionAgingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>Reads the aging of the open collections.</summary>
/// <param name="CompanyId">The company (with the collections of no company), or <see langword="null"/>.</param>
public sealed record GetCollectionAgingQuery(Guid? CompanyId) : IQuery<CollectionAgingDto>;
