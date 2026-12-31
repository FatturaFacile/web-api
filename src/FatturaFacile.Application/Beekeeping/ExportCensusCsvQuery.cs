// <copyright file="ExportCensusCsvQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Exports a census declaration as CSV.
/// </summary>
/// <param name="Id">The declaration.</param>
public sealed record ExportCensusCsvQuery(Guid Id) : IRequest<BeekeepingFile>;
