// <copyright file="ListMentionableUsersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="ListMentionableUsersQuery"/>.</summary>
/// <param name="members">The members.</param>
public sealed class ListMentionableUsersQueryHandler(CollaborationMembers members)
    : IRequestHandler<ListMentionableUsersQuery, IReadOnlyList<CollaborationMentionableUserDto>>
{
    private const int Limit = 20;

    /// <inheritdoc/>
    public Task<IReadOnlyList<CollaborationMentionableUserDto>> Handle(ListMentionableUsersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CollaborationMentionableUserDto>> HandleCoreAsync(ListMentionableUsersQuery request, CancellationToken cancellationToken)
    {
        var accounts = await members.ActiveAsync(cancellationToken).ConfigureAwait(false);
        var term = request.Term?.Trim();
        var matches = accounts
            .Where(a => string.IsNullOrEmpty(term) || a.Name.Contains(term, StringComparison.OrdinalIgnoreCase) || a.Email.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(a => a.Id)
            .Take(Limit)
            .Select(a => new CollaborationMentionableUserDto(a.Id, a.Name, a.Email));
        return [.. matches];
    }
}
