// <copyright file="ExportCensusCsvQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ExportCensusCsvQuery"/>.
/// </summary>
/// <param name="declarations">The declarations.</param>
public sealed class ExportCensusCsvQueryHandler(IRepository<CensusDeclaration> declarations)
    : IRequestHandler<ExportCensusCsvQuery, BeekeepingFile>
{
    /// <inheritdoc/>
    public Task<BeekeepingFile> Handle(ExportCensusCsvQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BeekeepingFile> HandleCoreAsync(ExportCensusCsvQuery request, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw BeekeepingErrors.CensusNotFound();
        var name = string.Create(CultureInfo.InvariantCulture, $"census-{declaration.Country}-{declaration.CensusYear}.csv");
        return new BeekeepingFile(CensusExport.Csv(declaration), BeekeepingFile.Csv, name);
    }
}
