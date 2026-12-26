// <copyright file="ListExportSchedulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Lists the recurring exports.</summary>
public sealed record ListExportSchedulesQuery : IRequest<IReadOnlyList<DataExportScheduleDto>>;
