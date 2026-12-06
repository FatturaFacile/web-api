// <copyright file="GetGrIrClosingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Handles <see cref="GetGrIrClosingQuery"/>.
/// </summary>
/// <param name="loader">The closing finder.</param>
public sealed class GetGrIrClosingQueryHandler(GrIrClosingLoader loader) : IRequestHandler<GetGrIrClosingQuery, GrIrClosingRunDto>
{
    /// <inheritdoc/>
    public Task<GrIrClosingRunDto> Handle(GetGrIrClosingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GrIrClosingRunDto> HandleCoreAsync(GetGrIrClosingQuery request, CancellationToken cancellationToken)
    {
        var run = await loader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GrIrClosingErrors.ClosingMissing();
        return GrIrClosingPresenter.MapRun(run, await loader.LinesAsync(run.Id, cancellationToken).ConfigureAwait(false));
    }
}
