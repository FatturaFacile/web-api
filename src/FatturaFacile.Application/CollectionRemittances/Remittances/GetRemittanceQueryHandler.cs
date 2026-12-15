// <copyright file="GetRemittanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="GetRemittanceQuery"/>.</summary>
/// <param name="presenter">The presenter.</param>
public sealed class GetRemittanceQueryHandler(RemittancePresenter presenter) : IRequestHandler<GetRemittanceQuery, RemittanceBatchDto>
{
    /// <inheritdoc/>
    public Task<RemittanceBatchDto> Handle(GetRemittanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RemittanceBatchDto> HandleCoreAsync(GetRemittanceQuery request, CancellationToken cancellationToken)
    {
        var batch = await presenter.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
