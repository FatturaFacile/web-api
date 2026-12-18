// <copyright file="CreateDelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="CreateDelegationCommand"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateDelegationCommandHandler(IRepository<LmApprovalDelegation> delegations, LmActors actors, IUnitOfWork unitOfWork, IMapper mapper, TimeProvider clock)
    : IRequestHandler<CreateDelegationCommand, LmDelegationDto>
{
    /// <inheritdoc/>
    public Task<LmDelegationDto> Handle(CreateDelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmDelegationDto> HandleCoreAsync(CreateDelegationCommand request, CancellationToken cancellationToken)
    {
        var me = actors.RequireUserId();
        var delegator = request.DelegatorUserId ?? me;
        if (delegator != me)
        {
            await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }

        var delegateUser = request.DelegateUserId!.Value;
        var from = request.ValidFrom!.Value;
        var to = request.ValidTo!.Value;
        if (delegator == delegateUser
            || to < from
            || !await actors.IsMemberAsync(delegator, cancellationToken).ConfigureAwait(false)
            || !await actors.IsMemberAsync(delegateUser, cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.DelegationInvalid();
        }

        var delegation = new LmApprovalDelegation
        {
            DelegatorUserId = delegator,
            DelegateUserId = delegateUser,
            ValidFrom = from,
            ValidTo = to,
            Reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim(),
        };
        await delegations.AddAsync(delegation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LmDelegationDto>(delegation) with { IsActive = LmViews.IsActiveAt(delegation, DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)) };
    }
}
