// <copyright file="ImportPagoPaFdrFlowCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="ImportPagoPaFdrFlowCommand"/>.</summary>
/// <param name="configs">The configurations.</param>
/// <param name="importer">The importer of the flows.</param>
/// <param name="reader">The reader of the flows.</param>
public sealed class ImportPagoPaFdrFlowCommandHandler(PagoPaConfigStore configs, PagoPaFlowImporter importer, PagoPaFlowReader reader)
    : IRequestHandler<ImportPagoPaFdrFlowCommand, PagoPaFdrFlowDto>
{
    /// <inheritdoc/>
    public Task<PagoPaFdrFlowDto> Handle(ImportPagoPaFdrFlowCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaFdrFlowDto> HandleCoreAsync(ImportPagoPaFdrFlowCommand request, CancellationToken cancellationToken)
    {
        var config = await configs.FindAsync(request.ConfigId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false) ?? throw PagoPaErrors.InvalidConfig();
        var flow = await importer.ImportAsync(config, request.Payload!, request.Format, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(flow, cancellationToken).ConfigureAwait(false);
    }
}
