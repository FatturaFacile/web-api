// <copyright file="IGlobalRecordEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// Tenant entity that may also hold shared rows with a <see langword="null"/> tenant (lookups, translations,
/// catalogs, shared legal data; Laravel "AllowsGlobalRecords").
/// </summary>
/// <remarks>
/// Reads see the rows of the active tenant plus the global rows; without an active tenant only the global rows are
/// visible. Global rows are read-only for tenant users and can be written only by platform administrators or by a
/// global (system) scope.
/// </remarks>
public interface IGlobalRecordEntity : ITenantEntity;
