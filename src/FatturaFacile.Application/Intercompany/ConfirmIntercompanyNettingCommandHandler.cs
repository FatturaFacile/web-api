// <copyright file="ConfirmIntercompanyNettingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ConfirmIntercompanyNettingCommand"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="netting">The netting.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ConfirmIntercompanyNettingCommandHandler(
    IntercompanyNettingAccess access,
    IntercompanyNettingService netting,
    IntercompanyNettingPresenter presenter)
    : IRequestHandler<ConfirmIntercompanyNettingCommand, IntercompanyNettingRunDto>
{
    /// <inheritdoc />
    public Task<IntercompanyNettingRunDto> Handle(ConfirmIntercompanyNettingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyNettingRunDto> HandleCoreAsync(ConfirmIntercompanyNettingCommand request, CancellationToken cancellationToken)
    {
        var run = await access.GetAsync(request.Id, request.ExpectedVersion, cancellationToken).ConfigureAwait(false);
        await netting.ConfirmAsync(run, cancellationToken).ConfigureAwait(false);
        return await presenter.RunAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
