// <copyright file="GetRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="GetRunQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="views">The views.</param>
public sealed class GetRunQueryHandler(RunWriter runs, RunViews views)
    : IRequestHandler<GetRunQuery, RunDetailDto>
{
    /// <inheritdoc/>
    public Task<RunDetailDto> Handle(GetRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDetailDto> HandleCoreAsync(GetRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
