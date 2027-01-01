// <copyright file="RtiPortalHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using MediatR;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The account-less portal: the token of the mailed link is the credential and selects the company.</summary>
/// <param name="everyLink">The every link.</param>
/// <param name="requests">Pickup requests of the company.</param>
/// <param name="statements">Builds the statements.</param>
/// <param name="pickups">Registers the pickup requests.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="texts">Reads the seeded texts.</param>
/// <param name="tenants">Holds the company of the request.</param>
/// <param name="clock">Supplies the current time.</param>
[method: System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected dependencies.")]
public sealed class RtiPortalHandlers(
    ICrossTenantReader<RtiPortalLink> everyLink,
    IRepository<RtiPickupRequest> requests,
    RtiStatementService statements,
    RtiPickupService pickups,
    RtiViews views,
    RtiTexts texts,
    ITenantProvider tenants,
    IDateTimeProvider clock)
    : IRequestHandler<GetRtiPortalDictionaryQuery, IReadOnlyDictionary<string, string>>,
    IRequestHandler<GetRtiPortalStatementQuery, RtiStatementDto>,
    IRequestHandler<ListRtiPortalPickupsQuery, GridPagedResult<RtiPickupDto>>,
    IRequestHandler<CreateRtiPortalPickupCommand, RtiPickupDto>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, string>> Handle(GetRtiPortalDictionaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return texts.PortalAsync(request.Locale, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiStatementDto> Handle(GetRtiPortalStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<RtiPickupDto>> Handle(ListRtiPortalPickupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiPickupDto> Handle(CreateRtiPortalPickupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RtiPortalLink> OpenAsync(string token, CancellationToken cancellationToken)
    {
        var hash = RtiStatementService.Hash(token);
        var found = await everyLink.ListAsync(l => l.TokenHash == hash && l.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].TenantId is null)
        {
            throw RtiViolations.NotFound("PORTAL_LINK_INVALID");
        }

        var link = found[0];
        if (link.ExpiresAt < clock.UtcNow)
        {
            throw new GoneException(RtiViolations.CodePrefix + "PORTAL_LINK_EXPIRED", "The portal link has expired.");
        }

        tenants.SetTenant(link.TenantId);
        return link;
    }

    private async Task<RtiStatementDto> HandleCoreAsync(GetRtiPortalStatementQuery request, CancellationToken cancellationToken)
    {
        var link = await OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        return await statements.BuildAsync(link.CounterpartyType, link.CounterpartyId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<GridPagedResult<RtiPickupDto>> HandleCoreAsync(ListRtiPortalPickupsQuery request, CancellationToken cancellationToken)
    {
        var link = await OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var query = requests.Query()
            .Where(r => r.CounterpartyType == link.CounterpartyType && r.CounterpartyId == link.CounterpartyId)
            .OrderByDescending(r => r.RequestedPickupDate).ThenByDescending(r => r.RequestNumber);
        return await views.PageAsync(query, request.Page, request.PerPage, r => RtiPickupService.View(r, name: null), cancellationToken).ConfigureAwait(false);
    }

    private async Task<RtiPickupDto> HandleCoreAsync(CreateRtiPortalPickupCommand request, CancellationToken cancellationToken)
    {
        var link = await OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        return await pickups.CreateAsync(link.CounterpartyType, link.CounterpartyId, request.Input, "portal", cancellationToken).ConfigureAwait(false);
    }
}
