// <copyright file="ListDueExportSchedulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The schedules of the current company that are due.</summary>
public sealed record ListDueExportSchedulesQuery : IQuery<IReadOnlyList<Guid>>;
