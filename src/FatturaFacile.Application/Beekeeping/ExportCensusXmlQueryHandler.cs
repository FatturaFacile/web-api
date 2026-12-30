// <copyright file="ExportCensusXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ExportCensusXmlQuery"/>.
/// </summary>
/// <param name="declarations">The declarations.</param>
public sealed class ExportCensusXmlQueryHandler(IRepository<CensusDeclaration> declarations)
    : IRequestHandler<ExportCensusXmlQuery, BeekeepingFile>
{
    /// <inheritdoc/>
    public Task<BeekeepingFile> Handle(ExportCensusXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BeekeepingFile> HandleCoreAsync(ExportCensusXmlQuery request, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw BeekeepingErrors.CensusNotFound();
        var name = string.Create(CultureInfo.InvariantCulture, $"census-{declaration.Country}-{declaration.CensusYear}.xml");
        return new BeekeepingFile(CensusExport.Xml(declaration), BeekeepingFile.Xml, name);
    }
}
