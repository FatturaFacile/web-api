// <copyright file="SiemDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Settings.TenantUsers;

namespace FatturaFacile.Application.Siem;

/// <summary>Names the users of a page with one read.</summary>
/// <param name="members">The member directory.</param>
public sealed class SiemDirectory(IMemberDirectory members)
{
    /// <summary>Looks the users up.</summary>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The users by identifier.</returns>
    public async Task<IReadOnlyDictionary<Guid, SiemUserDto>> LookupAsync(IEnumerable<Guid?> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.OfType<Guid>().Distinct().ToList();
        if (wanted.Count == 0)
        {
            return new Dictionary<Guid, SiemUserDto>();
        }

        var accounts = await members.ListAsync(wanted, cancellationToken).ConfigureAwait(false);
        return accounts.ToDictionary(a => a.Id, a => new SiemUserDto { Id = a.Id, Name = a.Name, Email = a.Email });
    }
}
