// <copyright file="ListGovMembersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovMembersQuery"/>.</summary>
/// <param name="directory">The members.</param>
public sealed class ListGovMembersQueryHandler(GovernanceDirectory directory) : IRequestHandler<ListGovMembersQuery, IReadOnlyList<GovMemberDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GovMemberDto>> Handle(ListGovMembersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return directory.ListAsync(cancellationToken);
    }
}
