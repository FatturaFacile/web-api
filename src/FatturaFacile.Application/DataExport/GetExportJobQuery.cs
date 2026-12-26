// <copyright file="GetExportJobQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Gets one export.</summary>
/// <param name="Id">The export.</param>
public sealed record GetExportJobQuery(Guid Id) : IRequest<ExportJobDto>;
