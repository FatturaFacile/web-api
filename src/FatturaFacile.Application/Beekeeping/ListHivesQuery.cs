// <copyright file="ListHivesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The hives by code, optionally of one apiary or status.
/// </summary>
/// <param name="ApiaryId">The apiary filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListHivesQuery(string? ApiaryId, string? Status) : IQuery<IReadOnlyList<HiveDto>>;
