// <copyright file="GetProductDangerousProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Reads the dangerous profile of a product.</summary>
/// <param name="ProductId">The ProductId.</param>
public sealed record GetProductDangerousProfileQuery(Guid ProductId) : IQuery<ProductDangerousProfileDto?>;
