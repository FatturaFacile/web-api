// <copyright file="PromoteCatalogItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Creates or links the product of an article.</summary>
/// <param name="Id">The id.</param>
/// <param name="Input">The input.</param>
public sealed record PromoteCatalogItemCommand(Guid Id, PromoteCatalogItemInput Input) : IRequest<CatalogPromotionDto>, ITransactionalRequest;
