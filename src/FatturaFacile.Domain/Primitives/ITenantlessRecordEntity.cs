// <copyright file="ITenantlessRecordEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// A tenant entity that may also be created while no tenant is active, for events that belong to no tenant (a failed
/// anonymous sign-in). Unlike <see cref="IGlobalRecordEntity"/> such a row is not shared: the tenant query filter hides
/// it from every tenant.
/// </summary>
public interface ITenantlessRecordEntity : ITenantEntity;
