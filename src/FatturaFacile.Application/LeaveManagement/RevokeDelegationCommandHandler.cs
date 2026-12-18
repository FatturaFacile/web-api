// <copyright file="RevokeDelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="RevokeDelegationCommand"/>: the delegator revokes the own delegation, a manager any.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class RevokeDelegationCommandHandler(IRepository<LmApprovalDelegation> delegations, LmActors actors, IUnitOfWork unitOfWork, IMapper mapper, TimeProvider clock)
    : IRequestHandler<RevokeDelegationCommand, LmDelegationDto>
{
    /// <inheritdoc/>
    public Task<LmDelegationDto> Handle(RevokeDelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmDelegationDto> HandleCoreAsync(RevokeDelegationCommand request, CancellationToken cancellationToken)
    {
        var me = actors.RequireUserId();
        var delegation = await delegations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.DelegationNotFound();
        if (delegation.DelegatorUserId != me)
        {
            await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }

        if (delegation.RevokedAt is null)
        {
            delegation.RevokedAt = clock.GetUtcNow().UtcDateTime;
            delegations.Update(delegation);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<LmDelegationDto>(delegation) with { IsActive = LmViews.IsActiveAt(delegation, DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)) };
    }
}
