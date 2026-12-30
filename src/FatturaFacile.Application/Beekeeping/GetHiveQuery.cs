// <copyright file="GetHiveQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// One hive.
/// </summary>
/// <param name="Id">The hive.</param>
public sealed record GetHiveQuery(Guid Id) : IQuery<HiveDto>;
