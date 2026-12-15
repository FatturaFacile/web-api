// <copyright file="CreatePickingWaveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Handles <see cref="CreatePickingWaveCommand"/>.</summary>
/// <param name="resolver">The plan resolver.</param>
/// <param name="generator">The generator.</param>
/// <param name="lifecycle">The life cycle.</param>
/// <param name="guard">The guard.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePickingWaveCommandHandler(
    PickingWavePlanResolver resolver,
    PickingWaveGenerator generator,
    PickingWaveLifecycle lifecycle,
    PickingWaveGuard guard,
    PickingWaveReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePickingWaveCommand, PickingWaveDto>
{
    /// <inheritdoc />
    public Task<PickingWaveDto> Handle(CreatePickingWaveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWaveDto> HandleCoreAsync(CreatePickingWaveCommand command, CancellationToken cancellationToken)
    {
        if (command.AssignedUserId is { } userId)
        {
            await guard.EnsureMemberAsync(userId, "assigned_user_id", cancellationToken).ConfigureAwait(false);
        }

        var input = await resolver.ResolveAsync(command.Filters, cancellationToken).ConfigureAwait(false);
        var wave = await generator.GenerateAsync(input, command, cancellationToken).ConfigureAwait(false);
        if (command.AutoRelease ?? input.Rule?.AutoRelease ?? false)
        {
            lifecycle.Offer(wave);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(wave, cancellationToken).ConfigureAwait(false);
    }
}
