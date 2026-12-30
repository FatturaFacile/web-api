// <copyright file="IntercompanySettingsStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the settings of a group, creating them with the defaults on first use.
/// </summary>
/// <param name="settings">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IntercompanySettingsStore(IRepository<IntercompanyGroupSettings> settings, IUnitOfWork unitOfWork)
{
    /// <summary>Gets the tracked settings of a group of the active tenant.</summary>
    /// <param name="group">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public Task<IntercompanyGroupSettings> ForGroupAsync(ConsolidationGroup group, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        return ForGroupCoreAsync(group, cancellationToken);
    }

    private async Task<IntercompanyGroupSettings> ForGroupCoreAsync(ConsolidationGroup group, CancellationToken cancellationToken)
    {
        var stored = (await settings.ListAsync(s => s.GroupId == group.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (stored is not null)
        {
            return (await settings.GetByIdAsync(stored.Id, cancellationToken).ConfigureAwait(false))!;
        }

        var created = new IntercompanyGroupSettings { GroupId = group.Id };
        created.AssignTenant(group.TenantId);
        await settings.AddAsync(created, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return created;
    }
}
