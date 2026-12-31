// <copyright file="MeetingDeliveryPages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Reads the delivery attempts of a notice or of minutes.</summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="protector">The field protection.</param>
/// <param name="grid">The grid.</param>
public sealed class MeetingDeliveryPages(IRepository<AssociationDelivery> deliveries, ISecretProtector protector, IGridQuery grid)
{
    private static readonly GridColumnMap<AssociationDelivery> Columns = new GridColumnMap<AssociationDelivery>()
        .Add("attempted_at", x => x.AttemptedAt)
        .Add("channel", x => x.Channel)
        .Add("status", x => x.Status);

    /// <summary>Reads a page, the newest attempt first.</summary>
    /// <param name="subjectId">The delivered record.</param>
    /// <param name="request">The page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The attempts.</returns>
    public Task<GridResult<MeetingDeliveryDto>> ReadAsync(Guid subjectId, GridRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReadCoreAsync(subjectId, request, cancellationToken);
    }

    private async Task<GridResult<MeetingDeliveryDto>> ReadCoreAsync(Guid subjectId, GridRequest request, CancellationToken cancellationToken)
    {
        var result = await grid.ExecuteAsync(
            deliveries.Query().Where(d => d.SubjectId == subjectId).OrderByDescending(d => d.AttemptedAt).ThenByDescending(d => d.Id),
            Columns,
            request,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(d => new MeetingDeliveryDto(
            d.Id,
            d.SubjectType,
            d.SubjectId,
            d.MemberId,
            d.Channel,
            d.RecipientProtected is null ? null : protector.Unprotect(d.RecipientProtected),
            d.Driver,
            d.Status,
            d.ProviderReference,
            d.Error,
            d.SentBy,
            d.AttemptedAt));
    }
}
