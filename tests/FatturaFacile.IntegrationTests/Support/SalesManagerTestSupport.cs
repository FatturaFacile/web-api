// <copyright file="SalesManagerTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the member that may write in the invoicing module without being a sales manager.
/// </summary>
public static class SalesManagerTestSupport
{
    /// <summary>
    /// Adds an accountant: allowed to write in the invoicing module, but not a sales manager (the owner is one).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant the accountant belongs to.</param>
    /// <param name="label">A label to keep the e-mail address unique.</param>
    /// <returns>The e-mail address of the accountant.</returns>
    public static Task<string> AddAccountantAsync(this ApiFactory factory, Guid tenantId, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, $"{label}-accountant-{suffix}@api.test", activeTenantId: tenantId);
            await TestData.AddMembershipAsync(ctx, tenantId, user.Id, TenantRoles.Accountant);
            return user.Email!;
        });
    }
}
