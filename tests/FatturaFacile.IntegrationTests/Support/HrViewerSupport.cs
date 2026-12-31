// <copyright file="HrViewerSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A person who may read the human resources records without changing them.</summary>
public static class HrViewerSupport
{
    /// <summary>Signs in a new member of the company whose only grant is "hr.read".</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The signed-in client.</returns>
    public static Task<HttpClient> CreateHrViewerClientAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return CreateCoreAsync(factory, tenantId);
    }

    private static async Task<HttpClient> CreateCoreAsync(ApiFactory factory, Guid tenantId)
    {
        var (_, email) = await factory.AddMemberAsync(tenantId, "hr-viewer", TenantRoles.Member, "hr.read");
        return await factory.CreateBearerClientAsync(email);
    }
}
