// <copyright file="ListHiveInspectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The inspection history of a hive, newest first.
/// </summary>
/// <param name="HiveId">The hive.</param>
public sealed record ListHiveInspectionsQuery(Guid HiveId) : IQuery<IReadOnlyList<HiveInspectionDto>>;
