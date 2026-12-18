// <copyright file="TimeNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Reads the names of the users whose working time is reported.</summary>
/// <param name="users">The users.</param>
public sealed class TimeNames(IUserDirectory users)
{
    /// <summary>Reads the names of users.</summary>
    /// <param name="userIds">The users.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by user; a user without account has no entry.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> ForAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return ForCoreAsync(userIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> ForCoreAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        foreach (var userId in userIds.Distinct())
        {
            if (await users.FindAsync(userId, cancellationToken).ConfigureAwait(false) is { } user)
            {
                names[userId] = user.Name;
            }
        }

        return names;
    }
}
