// <copyright file="SupplierPortalContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What most supplier portal handlers need around their repositories.</summary>
/// <param name="CurrentUser">The acting buyer.</param>
/// <param name="Clock">The clock.</param>
/// <param name="Paging">The paging.</param>
/// <param name="UnitOfWork">The unit of work.</param>
public sealed record SupplierPortalContext(ICurrentUserService CurrentUser, TimeProvider Clock, CatalogPaging Paging, IUnitOfWork UnitOfWork)
{
    /// <summary>Gets the current time.</summary>
    public DateTime Now => Clock.GetUtcNow().UtcDateTime;

    /// <summary>Gets the acting buyer.</summary>
    public Guid? UserId => CurrentUser.UserId;
}
