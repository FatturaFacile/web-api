// <copyright file="InvitationAccountGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// <see cref="IInvitationAccountGateway"/> over ASP.NET Core Identity.
/// </summary>
/// <param name="users">The user manager.</param>
/// <param name="clock">The clock.</param>
public sealed class InvitationAccountGateway(UserManager<ApplicationUser> users, IDateTimeProvider clock) : IInvitationAccountGateway
{
    /// <inheritdoc/>
    public Task<AccountCreationResult> CreateAsync(NewAccountRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CreateCoreAsync(request);
    }

    /// <inheritdoc/>
    public Task AdoptTenantIfNoneAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken) =>
        AdoptCoreAsync(userId, tenantId);

    private async Task<AccountCreationResult> CreateCoreAsync(NewAccountRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            EmailConfirmed = request.EmailConfirmed,
            Name = request.Name,
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsActive = true,
            ActiveTenantId = request.TenantId == Guid.Empty ? null : request.TenantId,
            PasswordChangedAt = clock.UtcNow,
        };
        var result = await users.CreateAsync(user, request.Password).ConfigureAwait(false);
        return result.Succeeded
            ? new AccountCreationResult(user.Id, [])
            : new AccountCreationResult(UserId: null, Errors: [.. result.Errors.Select(e => e.Description)]);
    }

    private async Task AdoptCoreAsync(Guid userId, Guid tenantId)
    {
        var user = await users.FindByIdAsync(userId.ToString("D", CultureInfo.InvariantCulture)).ConfigureAwait(false);
        if (user is { ActiveTenantId: null })
        {
            user.ActiveTenantId = tenantId;
            _ = await users.UpdateAsync(user).ConfigureAwait(false);
        }
    }
}
