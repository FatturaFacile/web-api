// <copyright file="ListLoadingDocksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to list loading docks.</summary>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="IsActive">The is active.</param>
public sealed record ListLoadingDocksQuery(Guid? WarehouseId, bool? IsActive) : IQuery<IReadOnlyList<LoadingDockDto>>;
