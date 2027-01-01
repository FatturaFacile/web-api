// <copyright file="InstallCrmCatalogCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="InstallCrmCatalogCommand"/>.</summary>
public sealed class InstallCrmCatalogCommandHandler(
    CrmPipelineSetup setup)
    : IRequestHandler<InstallCrmCatalogCommand, CrmCatalogResult>
{
    /// <inheritdoc/>
    public Task<CrmCatalogResult> Handle(InstallCrmCatalogCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmCatalogResult> HandleCoreAsync(InstallCrmCatalogCommand request, CancellationToken cancellationToken)
    {
        return new CrmCatalogResult { Created = await setup.InstallCatalogAsync(cancellationToken).ConfigureAwait(false) };
    }
}
