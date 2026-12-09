// <copyright file="WaiverAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Tickets;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// Opens the public waiver with the token of a booking link: the public routes know only that unguessable token, so only the ticket
/// is read across tenants (by the token) and the request then switches to the company that owns it. Everything after that runs in
/// that company, so the repositories only see its records.
/// </summary>
/// <param name="tickets">The cross-tenant ticket reader.</param>
/// <param name="reader">Reads the tickets of the active tenant.</param>
/// <param name="tenantRecords">The tenants.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class WaiverAccess(
    ICrossTenantReader<Ticket> tickets,
    TicketReader reader,
    IRepository<Tenant> tenantRecords,
    ITenantProvider tenants)
{
    /// <summary>Opens the waiver of a booking.</summary>
    /// <param name="token">The public token of the booking link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket, tracked (the request now runs in the company of the ticket).</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The token matches no booking, or its company is gone.</exception>
    public Task<Ticket> OpenAsync(string? token, CancellationToken cancellationToken) => OpenCoreAsync(token, cancellationToken);

    private async Task<Ticket> OpenCoreAsync(string? token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw AdventureParksErrors.InvalidLink();
        }

        var value = token.Trim();
        var found = (await tickets.ListAsync(t => t.PublicToken == value, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var tenantId = found?.TenantId ?? throw AdventureParksErrors.InvalidLink();
        tenants.SetTenant(tenantId);
        _ = await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) ?? throw AdventureParksErrors.InvalidLink();
        return await reader.RequireAsync(found.Id, cancellationToken).ConfigureAwait(false);
    }
}
