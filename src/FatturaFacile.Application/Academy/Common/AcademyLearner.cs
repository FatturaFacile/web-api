// <copyright file="AcademyLearner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Academy.Common;

/// <summary>
/// The caller of the Academy: user, active tenant and language.
/// </summary>
/// <param name="currentUser">The caller.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class AcademyLearner(ICurrentUserService currentUser, ITenantProvider tenantProvider)
{
    /// <summary>Gets the user.</summary>
    /// <returns>The user.</returns>
    /// <exception cref="UnauthenticatedException">There is no user.</exception>
    public Guid RequireUserId() => currentUser.UserId ?? throw new UnauthenticatedException();

    /// <summary>Gets the active tenant.</summary>
    /// <returns>The tenant.</returns>
    /// <exception cref="ForbiddenAccessException">There is no tenant.</exception>
    public Guid RequireTenantId() => tenantProvider.TenantId ?? throw new ForbiddenAccessException("tenant_context_required", "A tenant is required.");

    /// <summary>
    /// Resolves the language of the answer: the requested one, else the one of the user, else the one of the request.
    /// </summary>
    /// <param name="requested">The requested locale.</param>
    /// <returns>The content locale.</returns>
    public string Locale(string? requested)
    {
        var value = string.IsNullOrWhiteSpace(requested) ? currentUser.Locale : requested;
        return AcademyLocales.FromInput(string.IsNullOrWhiteSpace(value) ? CultureInfo.CurrentUICulture.Name : value);
    }
}
