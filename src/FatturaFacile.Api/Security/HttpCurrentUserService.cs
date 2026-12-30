// <copyright file="HttpCurrentUserService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Claims;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Infrastructure.Identity;

namespace FatturaFacile.Api.Security;

/// <summary>
/// <see cref="ICurrentUserService"/> over the principal of the current HTTP request (cookie or bearer token); the
/// claims are issued by <see cref="ApplicationUserClaimsPrincipalFactory"/>.
/// </summary>
/// <param name="accessor">The HTTP context accessor.</param>
public sealed class HttpCurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService, IActingUser, IImpersonationContext
{
    private Guid? _actingAs;

    /// <inheritdoc/>
    public Guid? UserId => _actingAs ?? (Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null);

    /// <inheritdoc/>
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    /// <inheritdoc/>
    public string? Email => _actingAs is not null ? null : Principal?.FindFirstValue(ClaimTypes.Email);

    /// <inheritdoc/>
    public bool IsPlatformAdmin => _actingAs is null && IsTrue(FatturaFacileClaimTypes.IsPlatformAdmin);

    /// <inheritdoc/>
    public string? Locale => Principal?.FindFirstValue(FatturaFacileClaimTypes.Locale);

    /// <inheritdoc/>
    public Guid? ActorId => ReadGuid(FatturaFacileClaimTypes.Impersonator);

    /// <inheritdoc/>
    public Guid? ImpersonatedTenantId => ReadGuid(FatturaFacileClaimTypes.ImpersonationTenant);

    /// <inheritdoc/>
    public DateTime? ExpiresAt => long.TryParse(Principal?.FindFirstValue(FatturaFacileClaimTypes.ImpersonationExpiry), System.Globalization.CultureInfo.InvariantCulture, out var ticks)
        ? new DateTime(ticks, DateTimeKind.Utc)
        : null;

    /// <summary>
    /// Gets a value indicating whether the account is active; a principal without the claim is taken as active.
    /// </summary>
    public bool IsActive => Principal?.FindFirstValue(FatturaFacileClaimTypes.IsActive) is not { } value
        || !string.Equals(value, "false", StringComparison.OrdinalIgnoreCase);

    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    /// <inheritdoc/>
    public IDisposable ActAs(Guid userId)
    {
        var previous = _actingAs;
        _actingAs = userId;
        return new Restore(this, previous);
    }

    private Guid? ReadGuid(string claimType) => Guid.TryParse(Principal?.FindFirstValue(claimType), out var id) ? id : null;

    private bool IsTrue(string claimType) =>
        string.Equals(Principal?.FindFirstValue(claimType), "true", StringComparison.OrdinalIgnoreCase);

    private sealed class Restore(HttpCurrentUserService owner, Guid? previous) : IDisposable
    {
        public void Dispose() => owner._actingAs = previous;
    }
}
