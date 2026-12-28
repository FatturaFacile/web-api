// <copyright file="RunDataExportJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Builds the file of a queued export; a failure is stored on the export.</summary>
/// <param name="Id">The export.</param>
public sealed record RunDataExportJobCommand(Guid Id) : IRequest<bool>;
