// <copyright file="GetMesSyncManifestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>Lists the revisions of a resource.</summary>
/// <param name="Credentials">The signed caller.</param>
/// <param name="Resource">The resource.</param>
/// <param name="Cursor">The cursor.</param>
/// <param name="Limit">The page size.</param>
public sealed record GetMesSyncManifestQuery(MesCredentials Credentials, string Resource, string? Cursor, int? Limit) : IQuery<MesSyncManifestDto>;
