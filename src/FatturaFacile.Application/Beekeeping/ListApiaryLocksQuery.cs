// <copyright file="ListApiaryLocksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The hives of an apiary locked by a withdrawal period today, by hive code.
/// </summary>
/// <param name="ApiaryId">The apiary.</param>
public sealed record ListApiaryLocksQuery(Guid ApiaryId) : IQuery<IReadOnlyList<BeekeepingLockDto>>;
