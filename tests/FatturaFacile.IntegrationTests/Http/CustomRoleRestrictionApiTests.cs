// <copyright file="CustomRoleRestrictionApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Attribute-based rules and field policies of custom roles applied to module routes.</summary>
/// <param name="factory">The application factory.</param>
public sealed class CustomRoleRestrictionApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Roles = "/api/v1/settings/roles";

    private const string Employees = "/api/v1/hr/employees";

    /// <summary>A deny rule narrows the module access of the holder only, and field policies mask the response.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CustomRole_NarrowsAccessAndMasksFields()
    {
        var world = await factory.SeedCatalogWorldAsync("RoleNarrow");
        var (admin, adminEmail) = await factory.AddMemberAsync(world.Tenant, "narrow-admin", TenantRoles.Admin);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(adminEmail);
        using var hired = await owner.PostJsonAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = "ada@example.test", base_annual_salary = 52000, hire_date = "2026-01-01" });
        var employee = (await hired.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        using var role = await owner.PostJsonAsync(Roles, new { name = "Restricted", permissions = new[] { "crm.contacts.view" } });
        var id = (await role.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        using var rules = await owner.PutJsonAsync($"{Roles}/{id}/abac-rules", new { rules = new[] { new { permission = "crm.contacts.view", effect = "deny", conditions = new[] { new { attribute = "context.hour", @operator = ">=", value = 0 } } } } });
        using var policies = await owner.PutJsonAsync($"{Roles}/{id}/field-policies", new { policies = new[] { new { resource = "hr.employee", field = "base_annual_salary", visibility = "masked" }, new { resource = "hr.employee", field = "work_email", visibility = "hidden" } } });
        using var before = await member.GetAtAsync("/api/v1/crm/contacts");

        using var assigned = await owner.PostJsonAsync($"/api/v1/settings/users/{admin}/roles", new { role_ids = new[] { id } });
        using var denied = await member.GetAtAsync("/api/v1/crm/contacts");
        using var unaffected = await owner.GetAtAsync("/api/v1/crm/contacts");
        using var masked = await member.GetAtAsync($"{Employees}/{employee}");
        using var probing = await member.GetAtAsync($"{Employees}?sort=base_annual_salary");
        using var full = await owner.GetAtAsync($"{Employees}/{employee}");

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.True(assigned.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unaffected.StatusCode);
        var data = await masked.DataAsync();
        Assert.Equal("•••", data.GetProperty("base_annual_salary").GetString());
        Assert.False(data.TryGetProperty("work_email", out _));
        Assert.Equal(HttpStatusCode.Forbidden, probing.StatusCode);
        Assert.Equal(52000, (await full.DataAsync()).GetProperty("base_annual_salary").GetDecimal());
    }
}
