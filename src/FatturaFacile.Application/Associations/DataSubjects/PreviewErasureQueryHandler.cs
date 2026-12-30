// <copyright file="PreviewErasureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Handles <see cref="PreviewErasureQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="requests">The requests.</param>
/// <param name="members">The people.</param>
/// <param name="erasure">The erasure.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class PreviewErasureQueryHandler(
    AssociationCapabilityGate gate,
    DataSubjectRequests requests,
    IRepository<AssociationMember> members,
    MemberErasureService erasure,
    TimeProvider timeProvider)
    : IRequestHandler<PreviewErasureQuery, ErasurePreviewDto>
{
    /// <inheritdoc/>
    public Task<ErasurePreviewDto> Handle(PreviewErasureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ErasurePreviewDto> HandleCoreAsync(PreviewErasureQuery request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var entry = await requests.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var member = entry.MemberId is { } memberId
            ? await members.GetByIdAsync(memberId, cancellationToken).ConfigureAwait(false)
            : null;
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        return new ErasurePreviewDto(member is null ? [] : await erasure.HoldsAsync(member, today, cancellationToken).ConfigureAwait(false));
    }
}
