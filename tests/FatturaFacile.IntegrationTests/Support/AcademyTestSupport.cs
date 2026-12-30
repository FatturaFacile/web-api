// <copyright file="AcademyTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Domain.Platform;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared set-up of the Academy tests: sandbox and production tenants and ERP events.
/// </summary>
public static class AcademyTestSupport
{
    /// <summary>The route of the Academy.</summary>
    public const string Root = "/api/v1/academy";

    /// <summary>Seeds a tenant with an owner and two members.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">The unique label of the world.</param>
    /// <param name="sandbox">Whether the tenant is a sandbox.</param>
    /// <returns>The world.</returns>
    public static Task<AcademyWorld> SeedAcademyWorldAsync(this ApiFactory factory, string label, bool sandbox = true) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var tenant = await TestData.AddTenantAsync(context, label);
            if (sandbox)
            {
                tenant.MergeSettings(new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["sandbox"] = JsonSerializer.SerializeToElement(true) });
                await context.SaveChangesAsync();
            }

            var slug = label.ToLowerInvariant();
            var emails = new[] { $"owner@{slug}.academy.test", $"student@{slug}.academy.test", $"peer@{slug}.academy.test" };
            var roles = new[] { TenantRoles.Owner, TenantRoles.Member, TenantRoles.Member };
            for (var index = 0; index < emails.Length; index++)
            {
                var user = await TestData.AddUserAsync(context, emails[index]);
                // The academy tests read its content in Italian, the language of the users
                user.Locale = "it-CH";
                await TestData.AddMembershipAsync(context, tenant.Id, user.Id, roles[index]);
            }

            return new AcademyWorld(tenant.Id, emails[0], emails[1], emails[2]);
        });

    /// <summary>Publishes an ERP event the way a module would.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="eventName">The event.</param>
    /// <returns>A task that completes when the event is handled.</returns>
    public static Task PublishErpEventAsync(this ApiFactory factory, Guid tenantId, string eventName)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return PublishCoreAsync(factory, tenantId, eventName);
    }

    private static async Task PublishCoreAsync(ApiFactory factory, Guid tenantId, string eventName)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
        await scope.ServiceProvider.GetRequiredService<IPublisher>()
            .Publish(new AcademyErpEventNotification(tenantId, eventName, JsonSerializer.SerializeToElement(new { })));
    }
}
