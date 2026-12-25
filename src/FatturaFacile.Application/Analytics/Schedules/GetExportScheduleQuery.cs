// <copyright file="GetExportScheduleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>One schedule.</summary>
/// <param name="Id">The schedule.</param>
public sealed record GetExportScheduleQuery(Guid Id) : IQuery<ExportScheduleDto>;
