// <copyright file="PostLeasePeriodsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LeaseAccounting.Common;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>Handles <see cref="PostLeasePeriodsCommand"/>.</summary>
/// <param name="access">The posting permission.</param>
/// <param name="periods">The period poster.</param>
public sealed class PostLeasePeriodsCommandHandler(LeaseAccess access, LeasePeriodPoster periods)
    : IRequestHandler<PostLeasePeriodsCommand, IReadOnlyList<LeasePostingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LeasePostingDto>> Handle(PostLeasePeriodsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LeasePostingDto>> HandleCoreAsync(PostLeasePeriodsCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanPostAsync(cancellationToken).ConfigureAwait(false);
        var posted = new List<LeasePostingDto>();
        await periods.PostThroughAsync(request.Id, request.ThroughDate.Value!.Value, posted, cancellationToken).ConfigureAwait(false);
        return posted;
    }
}
