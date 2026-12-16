// <copyright file="UpdateParticipantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Handles <see cref="UpdateParticipantCommand"/> (Laravel "CashPoolService::updateParticipant"): the fields that are not sent keep their value.</summary>
/// <param name="reader">The pool reader.</param>
/// <param name="participants">The participants.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateParticipantCommandHandler(CashPoolReader reader, IRepository<FxCashPoolParticipant> participants, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateParticipantCommand, ParticipantDto>
{
    /// <inheritdoc/>
    public Task<ParticipantDto> Handle(UpdateParticipantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ParticipantDto> HandleCoreAsync(UpdateParticipantCommand request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.PoolId, cancellationToken).ConfigureAwait(false);
        var participant = await reader.FindParticipantAsync(pool.Id, request.ParticipantId, cancellationToken).ConfigureAwait(false);
        var floor = request.TargetFloor.HasValue ? request.TargetFloor.Value : participant.TargetFloor;
        var ceiling = request.TargetCeiling.HasValue ? request.TargetCeiling.Value : participant.TargetCeiling;
        if (floor is { } low && ceiling is { } high && low > high)
        {
            throw FxHedgingErrors.ParticipantBandInvalid();
        }

        participant.IntercompanyCurrentAccountId = request.IntercompanyCurrentAccountId.HasValue ? request.IntercompanyCurrentAccountId.Value : participant.IntercompanyCurrentAccountId;
        participant.Jurisdiction = request.Jurisdiction.Value?.ToUpperInvariant() ?? participant.Jurisdiction;
        participant.TargetFloor = floor is null ? null : FxFormat.Money(floor.Value);
        participant.TargetCeiling = ceiling is null ? null : FxFormat.Money(ceiling.Value);
        participant.IsActive = request.IsActive.Value ?? participant.IsActive;
        participants.Update(participant);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ParticipantDto>(participant);
    }
}
