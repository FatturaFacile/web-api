// <copyright file="GoodsReceivingAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The authorization rules of the goods receipts (Laravel "GoodsReceiptPolicy"): reading and writing belong to the members of
/// the "procurement" module (checked by the endpoints); the tolerance and quality-control settings and the authorisation of an
/// out-of-tolerance delivery belong to the buyers.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class GoodsReceivingAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly IReadOnlyList<string> BuyerRoles = [TenantRoles.Owner, TenantRoles.Admin, "procurement_manager"];

    /// <summary>
    /// Determines whether the caller is a buyer of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> for an owner, an administrator or a procurement manager.</returns>
    public Task<bool> IsBuyerAsync(CancellationToken cancellationToken) => IsBuyerCoreAsync(cancellationToken);

    /// <summary>
    /// Fails unless the caller is a buyer.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the caller is a buyer.</returns>
    /// <exception cref="ForbiddenAccessException">The caller is not a buyer.</exception>
    public Task EnsureBuyerAsync(CancellationToken cancellationToken) => EnsureBuyerCoreAsync(cancellationToken);

    /// <summary>
    /// Works out what the caller may do with a receipt.
    /// </summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="isBuyer">Whether the caller is a buyer.</param>
    /// <returns>The abilities.</returns>
    public GoodsReceiptAbilitiesDto Abilities(GoodsReceivingReceipt receipt, bool isBuyer)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        var draft = Is(receipt, ReceiptStatuses.Draft);
        var pending = Is(receipt, ReceiptStatuses.PendingToleranceApproval);
        var inInspection = Is(receipt, ReceiptStatuses.InQualityInspection);
        var posted = Is(receipt, ReceiptStatuses.Posted);
        var decides = pending && isBuyer && currentUser.UserId is { } user && receipt.CreatedBy != user;
        return new GoodsReceiptAbilitiesDto(draft, draft, draft, decides, decides, inInspection, inInspection || posted, draft || pending, posted || inInspection);
    }

    /// <summary>
    /// Fails unless the caller may do something with a receipt (Laravel "Gate::authorize" on the receipt policy).
    /// </summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="ability">Picks the ability to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the caller may.</returns>
    /// <exception cref="ForbiddenAccessException">The caller may not.</exception>
    public Task EnsureAsync(GoodsReceivingReceipt receipt, Func<GoodsReceiptAbilitiesDto, bool> ability, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(ability);
        return EnsureCoreAsync(receipt, ability, cancellationToken);
    }

    private static bool Is(GoodsReceivingReceipt receipt, string status) => string.Equals(receipt.Status, status, StringComparison.Ordinal);

    private async Task<bool> IsBuyerCoreAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            return false;
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Any(m => BuyerRoles.Contains(m.Role, StringComparer.Ordinal));
    }

    private async Task EnsureCoreAsync(GoodsReceivingReceipt receipt, Func<GoodsReceiptAbilitiesDto, bool> ability, CancellationToken cancellationToken)
    {
        var isBuyer = await IsBuyerCoreAsync(cancellationToken).ConfigureAwait(false);
        if (!ability(Abilities(receipt, isBuyer)))
        {
            throw new ForbiddenAccessException();
        }
    }

    private async Task EnsureBuyerCoreAsync(CancellationToken cancellationToken)
    {
        if (!await IsBuyerCoreAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }
}
