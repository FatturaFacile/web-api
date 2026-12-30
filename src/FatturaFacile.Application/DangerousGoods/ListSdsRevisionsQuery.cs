// <copyright file="ListSdsRevisionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the revisions of the sheet of a product.</summary>
/// <param name="ProductId">The ProductId.</param>
public sealed record ListSdsRevisionsQuery(Guid ProductId) : IQuery<IReadOnlyList<SdsRevisionDto>>;
