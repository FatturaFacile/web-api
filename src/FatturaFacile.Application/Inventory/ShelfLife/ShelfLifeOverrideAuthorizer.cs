// <copyright file="ShelfLifeOverrideAuthorizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Finds the manager who stands behind an override (the legacy "PickShelfLifeService::authorizer"): the person who picks when they hold the
/// permission, else the named supervisor after a password check.
/// </summary>
/// <param name="access">The permission gate.</param>
/// <param name="accounts">The accounts, which check the password of the supervisor.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ShelfLifeOverrideAuthorizer(InventoryManagerAccess access, IAccountGateway accounts, ICurrentUserService currentUser)
{
    /// <summary>
    /// The permission to authorise an exception to the first-expired-first-out sequence or to a minimum residual shelf life.
    /// </summary>
    public const string Permission = "inventory.override-fefo";

    /// <summary>
    /// Finds the manager who authorises an override.
    /// </summary>
    /// <param name="input">The override.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The manager.</returns>
    /// <exception cref="ShelfLifeViolationException">Nobody who may authorise it stands behind the override.</exception>
    public Task<Guid> AuthorizeAsync(ShelfLifeOverrideInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return AuthorizeCoreAsync(input, cancellationToken);
    }

    private async Task<Guid> AuthorizeCoreAsync(ShelfLifeOverrideInput input, CancellationToken cancellationToken)
    {
        var operatorId = currentUser.UserId;
        if (input.AuthorizerId is null || input.AuthorizerId == operatorId)
        {
            return operatorId is { } own && await access.UserHoldsAsync(own, Permission, cancellationToken).ConfigureAwait(false)
                ? own
                : throw ShelfLifeViolationException.NotAuthorized();
        }

        var supervisor = input.AuthorizerId.Value;
        var password = input.AuthorizerPassword ?? string.Empty;
        var known = password.Length > 0
            && await accounts.FindByIdAsync(supervisor, cancellationToken).ConfigureAwait(false) is not null
            && await accounts.CheckPasswordAsync(supervisor, password, cancellationToken).ConfigureAwait(false);
        return known && await access.UserHoldsAsync(supervisor, Permission, cancellationToken).ConfigureAwait(false)
            ? supervisor
            : throw ShelfLifeViolationException.NotAuthorized();
    }
}
