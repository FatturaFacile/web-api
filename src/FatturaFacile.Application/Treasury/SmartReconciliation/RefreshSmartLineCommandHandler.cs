// <copyright file="RefreshSmartLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Refreshes a line.</summary>
/// <param name="data">The repositories.</param>
/// <param name="store">The proposal store.</param>
/// <param name="settings">The preferences.</param>
public sealed class RefreshSmartLineCommandHandler(SmartRepositories data, SmartProposalStore store, SmartSettingsReader settings)
    : IRequestHandler<RefreshSmartLineCommand, SmartLineDto>
{
    /// <inheritdoc/>
    public Task<SmartLineDto> Handle(RefreshSmartLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.LineId, cancellationToken);
    }

    private async Task<SmartLineDto> HandleCoreAsync(Guid lineId, CancellationToken cancellationToken)
    {
        var line = await data.Lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false) ?? throw SmartReconciliationErrors.LineNotFound();
        var tuning = await settings.ReadAsync(cancellationToken).ConfigureAwait(false);
        return SmartPresenter.Present(line, await store.RefreshAsync(line, tuning, cancellationToken).ConfigureAwait(false));
    }
}
