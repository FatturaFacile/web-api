// <copyright file="GetBulkCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Lists the entities with their fields and the options of the engine.</summary>
public sealed record GetBulkCatalogQuery : IRequest<BulkCatalogDto>;
