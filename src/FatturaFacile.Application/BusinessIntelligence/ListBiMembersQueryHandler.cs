// <copyright file="ListBiMembersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lists the active members of the company.</summary>
/// <param name="access">Who reaches what.</param>
public sealed class ListBiMembersQueryHandler(BiAccess access) : IRequestHandler<ListBiMembersQuery, IReadOnlyList<BiMemberDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BiMemberDto>> Handle(ListBiMembersQuery request, CancellationToken cancellationToken) =>
        access.MembersAsync(cancellationToken);
}
