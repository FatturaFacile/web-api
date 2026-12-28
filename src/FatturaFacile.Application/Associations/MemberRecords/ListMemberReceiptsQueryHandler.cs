// <copyright file="ListMemberReceiptsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Handles <see cref="ListMemberReceiptsQuery"/>.</summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="receipts">The receipts.</param>
public sealed class ListMemberReceiptsQueryHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationReceipt> receipts)
    : IRequestHandler<ListMemberReceiptsQuery, IReadOnlyList<AreaReceiptDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AreaReceiptDto>> Handle(ListMemberReceiptsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AreaReceiptDto>> HandleCoreAsync(ListMemberReceiptsQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var memberId = access.Subject(request.MemberId).Id;
        var rows = await receipts.ListAsync(r => r.MemberId == memberId, cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderByDescending(r => r.IssuedOn).ThenByDescending(r => r.SequentialNumber);
        return [.. ordered.Select(r => new AreaReceiptDto(r.Id, r.Number, r.Kind, r.IssuedOn, r.Amount, r.Description, r.CancelledAt))];
    }
}
