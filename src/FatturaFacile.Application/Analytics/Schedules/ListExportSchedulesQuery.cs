// <copyright file="ListExportSchedulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The schedules the caller sees.</summary>
public sealed record ListExportSchedulesQuery : IQuery<IReadOnlyList<ExportScheduleDto>>;
