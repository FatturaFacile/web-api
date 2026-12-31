// <copyright file="IPartnerArchive.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.MasterData;

/// <summary>Reads partners of the tenant, archived ones included.</summary>
public interface IPartnerArchive
{
    /// <summary>Lists the partners with the identifiers.</summary>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The partners.</returns>
    public Task<IReadOnlyList<Contact>> ListAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken);
}
