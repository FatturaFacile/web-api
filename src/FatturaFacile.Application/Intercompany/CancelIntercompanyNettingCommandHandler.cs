// <copyright file="CancelIntercompanyNettingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="CancelIntercompanyNettingCommand"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="netting">The netting.</param>
/// <param name="presenter">The presenter.</param>
public sealed class CancelIntercompanyNettingCommandHandler(
    IntercompanyNettingAccess access,
    IntercompanyNettingService netting,
    IntercompanyNettingPresenter presenter)
    : IRequestHandler<CancelIntercompanyNettingCommand, IntercompanyNettingRunDto>
{
    /// <inheritdoc />
    public Task<IntercompanyNettingRunDto> Handle(CancelIntercompanyNettingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyNettingRunDto> HandleCoreAsync(CancelIntercompanyNettingCommand request, CancellationToken cancellationToken)
    {
        var run = await access.GetAsync(request.Id, request.ExpectedVersion, cancellationToken).ConfigureAwait(false);
        await netting.CancelAsync(run, request.Reason!.Trim(), cancellationToken).ConfigureAwait(false);
        return await presenter.RunAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
