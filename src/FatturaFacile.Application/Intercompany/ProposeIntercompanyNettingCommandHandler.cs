// <copyright file="ProposeIntercompanyNettingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ProposeIntercompanyNettingCommand"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="netting">The netting.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ProposeIntercompanyNettingCommandHandler(
    IntercompanyGroupScope scope,
    IntercompanyNettingService netting,
    IntercompanyNettingPresenter presenter)
    : IRequestHandler<ProposeIntercompanyNettingCommand, IntercompanyNettingRunDto>
{
    /// <inheritdoc />
    public Task<IntercompanyNettingRunDto> Handle(ProposeIntercompanyNettingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyNettingRunDto> HandleCoreAsync(ProposeIntercompanyNettingCommand request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var entities = await scope.EntityIdsAsync(group, cancellationToken).ConfigureAwait(false);
        if (!entities.Contains(request.EntityATenantId!.Value) || !entities.Contains(request.EntityBTenantId!.Value))
        {
            throw IntercompanyErrors.EntityNotInGroup();
        }

        if (request.EntityATenantId == request.EntityBTenantId)
        {
            throw IntercompanyErrors.SameEntity();
        }

        var run = await netting.ProposeAsync(group, request, cancellationToken).ConfigureAwait(false);
        return await presenter.RunAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
