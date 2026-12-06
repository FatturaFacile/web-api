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
public sealed class HttpCurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    /// <inheritdoc/>
    public Guid? UserId => Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    /// <inheritdoc/>
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    /// <inheritdoc/>
    public string? Email => Principal?.FindFirstValue(ClaimTypes.Email);

    /// <inheritdoc/>
    public bool IsPlatformAdmin => IsTrue(FatturaFacileClaimTypes.IsPlatformAdmin);

    /// <inheritdoc/>
    public string? Locale => Principal?.FindFirstValue(FatturaFacileClaimTypes.Locale);

    /// <summary>
    /// Gets a value indicating whether the account is active; a principal without the claim is taken as active.
    /// </summary>
    public bool IsActive => Principal?.FindFirstValue(FatturaFacileClaimTypes.IsActive) is not { } value
        || !string.Equals(value, "false", StringComparison.OrdinalIgnoreCase);

    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    private bool IsTrue(string claimType) =>
        string.Equals(Principal?.FindFirstValue(claimType), "true", StringComparison.OrdinalIgnoreCase);
}
