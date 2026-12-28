// <copyright file="GetMemberFeesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Handles <see cref="GetMemberFeesQuery"/>.</summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="standings">The standing service.</param>
/// <param name="assignments">The fee assignments.</param>
/// <param name="instalments">The instalments.</param>
public sealed class GetMemberFeesQueryHandler(
    AssociationAreaTokenService areaTokens,
    AssociationFeeStandingService standings,
    IRepository<AssociationFeeAssignment> assignments,
    IRepository<AssociationFeeInstalment> instalments)
    : IRequestHandler<GetMemberFeesQuery, AreaFeesDto>
{
    /// <inheritdoc/>
    public Task<AreaFeesDto> Handle(GetMemberFeesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AreaFeesDto> HandleCoreAsync(GetMemberFeesQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var memberId = access.Subject(request.MemberId).Id;
        var standing = await standings.GetStandingAsync(memberId, courseId: null, cancellationToken).ConfigureAwait(false);
        var fees = await assignments.ListAsync(a => a.MemberId == memberId, cancellationToken).ConfigureAwait(false);
        var feeIds = fees.Select(a => a.Id).ToHashSet();
        var rows = feeIds.Count == 0
            ? []
            : await instalments.ListAsync(i => feeIds.Contains(i.FeeAssignmentId), cancellationToken).ConfigureAwait(false);
        var byFee = rows.ToLookup(i => i.FeeAssignmentId);
        var color = standing switch
        {
            AssociationFeeStandingService.Settled => "green",
            AssociationFeeStandingService.Overdue => "red",
            _ => "orange",
        };

        List<AreaFeeAssignmentDto> rowsByFee = [];
        foreach (var fee in fees.OrderByDescending(a => a.StartsOn))
        {
            var lines = byFee[fee.Id]
                .OrderBy(i => i.Sequence)
                .Select(i => new AreaFeeInstalmentDto(i.Id, i.Sequence, i.DueOn, i.Amount, i.PaidAmount, i.Status));
            rowsByFee.Add(new AreaFeeAssignmentDto(
                fee.Id,
                fee.Description,
                fee.StartsOn,
                fee.EndsOn,
                fee.GrossAmount,
                fee.DiscountAmount,
                fee.NetAmount,
                fee.LessonsRemaining,
                fee.Status,
                [.. lines]));
        }

        return new AreaFeesDto(standing, color, rowsByFee);
    }
}
