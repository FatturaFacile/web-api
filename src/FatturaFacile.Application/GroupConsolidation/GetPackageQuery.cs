// <copyright file="GetPackageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the reporting package of an entity.</summary>
/// <param name="NodeId">The entity.</param>
public sealed record GetPackageQuery(Guid NodeId)
    : IQuery<PackageDto?>;
