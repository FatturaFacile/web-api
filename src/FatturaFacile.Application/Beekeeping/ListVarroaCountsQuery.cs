// <copyright file="ListVarroaCountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The latest 200 mite drop counts, optionally of one hive.
/// </summary>
/// <param name="HiveId">The hive filter.</param>
public sealed record ListVarroaCountsQuery(string? HiveId) : IQuery<IReadOnlyList<VarroaCountDto>>;
