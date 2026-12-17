// <copyright file="GetMesSyncPageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>Pulls the changes of a resource.</summary>
/// <param name="Credentials">The signed caller.</param>
/// <param name="Resource">The resource.</param>
/// <param name="AfterSeq">The cursor.</param>
/// <param name="UpdatedSince">The alternative cursor by time.</param>
/// <param name="Limit">The page size.</param>
public sealed record GetMesSyncPageQuery(MesCredentials Credentials, string Resource, long? AfterSeq, DateTimeOffset? UpdatedSince, int? Limit) : IQuery<MesSyncPageDto>;
