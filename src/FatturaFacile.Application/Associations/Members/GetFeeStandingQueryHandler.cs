// <copyright file="GetFeeStandingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="GetFeeStandingQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="standings">The standing service.</param>
public sealed class GetFeeStandingQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    AssociationFeeStandingService standings)
    : IRequestHandler<GetFeeStandingQuery, FeeStandingDto>
{
    /// <inheritdoc/>
    public Task<FeeStandingDto> Handle(GetFeeStandingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeeStandingDto> HandleCoreAsync(GetFeeStandingQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var standing = await standings.GetStandingAsync(member.Id, request.CourseId, cancellationToken).ConfigureAwait(false);
        var color = standing switch
        {
            AssociationFeeStandingService.Settled => "green",
            AssociationFeeStandingService.Overdue => "red",
            _ => "orange",
        };
        return new FeeStandingDto(standing, color);
    }
}
