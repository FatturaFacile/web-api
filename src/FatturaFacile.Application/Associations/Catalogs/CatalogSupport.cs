// <copyright file="CatalogSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The collaborators every catalog shares.</summary>
/// <param name="References">The reference check.</param>
/// <param name="Grid">The grid engine.</param>
/// <param name="Protector">The field protection.</param>
/// <param name="Tenants">The active company.</param>
/// <param name="Options">The association options.</param>
/// <param name="UnitOfWork">The unit of work.</param>
public sealed record CatalogSupport(
    CatalogReferences References,
    IGridQuery Grid,
    ISecretProtector Protector,
    ITenantProvider Tenants,
    IOptions<AssociationOptions> Options,
    IUnitOfWork UnitOfWork);
