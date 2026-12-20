// <copyright file="GetOcrConfigurationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Handles <see cref="GetOcrConfigurationQuery"/>.</summary>
/// <param name="store">The configuration store.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetOcrConfigurationQueryHandler(OcrConfigurationStore store, OcrConfigurationPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<GetOcrConfigurationQuery, OcrConfigurationDto>
{
    /// <inheritdoc/>
    public Task<OcrConfigurationDto> Handle(GetOcrConfigurationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<OcrConfigurationDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var configuration = await store.GetOrAddAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(configuration);
    }
}
