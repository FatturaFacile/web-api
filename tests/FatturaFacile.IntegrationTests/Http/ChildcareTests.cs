// <copyright file="ChildcareTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the first part of the childcare module.
/// </summary>
/// <param name="factory">The API factory with a capturing portal mailer.</param>
public sealed class ChildcareTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Root = "/api/v1/childcare";

    /// <summary>Each area has its own roles on top of the module access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Areas_AreRestrictedByRole()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareAuth");
        var (_, educator) = await factory.AddMemberAsync(world.Tenant, "CareEducator", "educator");
        var (_, accountant) = await factory.AddMemberAsync(world.Tenant, "CareAccountant", TenantRoles.Accountant);
        using var anonymous = factory.CreateClient();
        using var educatorClient = await factory.CreateBearerClientAsync(educator);
        using var accountantClient = await factory.CreateBearerClientAsync(accountant);

        using var anonymousResponse = await anonymous.GetAtAsync($"{Root}/children");
        using var educatorReads = await educatorClient.GetAtAsync($"{Root}/children");
        using var educatorWrites = await educatorClient.PostJsonAsync($"{Root}/groups", new { name = "A" });
        using var educatorFees = await educatorClient.GetAtAsync($"{Root}/fee-plans");
        using var accountantCare = await accountantClient.GetAtAsync($"{Root}/children");
        using var accountantFees = await accountantClient.GetAtAsync($"{Root}/fee-plans");

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, educatorReads.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, educatorWrites.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, educatorFees.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, accountantCare.StatusCode);
        Assert.Equal(HttpStatusCode.OK, accountantFees.StatusCode);
    }

    /// <summary>Enrolment encrypts the data, respects the capacity, admits from the waiting list and isolates tenants.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Children_EnrolmentCapacityAndIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareChildA");
        var other = await factory.SeedInvoicingWorldAsync("CareChildB");
        var contact = await factory.AddContactAsync(world.Tenant, "Family SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var group = await client.PostJsonAsync($"{Root}/groups", new { name = "Lions", capacity = 1 });
        var groupId = (await group.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();

        using var created = await client.PostJsonAsync($"{Root}/children", new { group_id = groupId, billing_contact_id = contact, first_name = "Mia", last_name = "Rossi", birth_date = "2022-03-04", allergies = "Nuts", subsidy_inputs = new { income = 50000.5 }, enrolled_on = "2026-01-01" });
        var child = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        var id = child.Id();
        Assert.StartsWith("CHI-", child.GetProperty("reference_code").GetString(), StringComparison.Ordinal);
        Assert.Equal("Nuts", child.GetProperty("allergies").GetString());
        Assert.Equal("Family SA", child.GetProperty("billing_contact_name").GetString());

        var stored = await factory.InGlobalScopeAsync(ctx => ctx.ChildcareChildren.IgnoreQueryFilters().SingleAsync(c => c.Id == Guid.Parse(id)));
        Assert.DoesNotContain("Mia", stored.FirstNameProtected, StringComparison.Ordinal);
        Assert.DoesNotContain("Nuts", stored.AllergiesProtected!, StringComparison.Ordinal);

        using var full = await client.PostJsonAsync($"{Root}/children", new { group_id = groupId, billing_contact_id = contact, first_name = "Leo", last_name = "Bianchi", enrolled_on = "2026-01-01" });
        using var invalid = await client.PostJsonAsync($"{Root}/children", new { first_name = "Only" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, full.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        using var waiting = await client.PostJsonAsync($"{Root}/children", new { group_id = groupId, billing_contact_id = contact, first_name = "Leo", last_name = "Bianchi", enrolled_on = "2026-01-02", status = "waiting" });
        var waitingId = (await waiting.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var list = await client.GetAtAsync($"{Root}/waiting-list");
        Assert.Equal(1, (await list.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data")[0].GetProperty("position").GetInt32());
        using var refused = await client.PostJsonAsync($"{Root}/children/{waitingId}/admit", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);

        using var left = await client.PutJsonAsync($"{Root}/children/{id}", new { status = "left", allergies = (string?)null });
        var changed = (await left.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("Mia", changed.GetProperty("first_name").GetString());
        using var admitted = await client.PostJsonAsync($"{Root}/children/{waitingId}/admit", new { });
        Assert.Equal("active", (await admitted.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString());

        using var groups = await client.GetAtAsync($"{Root}/groups");
        Assert.Equal(0, (await groups.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data")[0].GetProperty("places_left").GetInt32());
        using var active = await client.GetAtAsync($"{Root}/children?search=chi-");
        Assert.Equal(1, (await active.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());

        using var foreignShow = await otherClient.GetAtAsync($"{Root}/children/{id}");
        using var foreignUpdate = await otherClient.PutJsonAsync($"{Root}/children/{id}", new { first_name = "X" });
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
    }

    /// <summary>Reference persons, weekly plans, fees and the family portal link of a child.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ChildRecords_PersonsPlansFeesAndPortalAccess()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareRecords");
        var contact = await factory.AddContactAsync(world.Tenant, "Parent", configure: c => c.SetChannels("parent@family.example", null));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostJsonAsync($"{Root}/children", new { billing_contact_id = contact, first_name = "Mia", last_name = "Rossi", enrolled_on = "2026-01-01" });
        var id = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();

        using var person = await client.PostJsonAsync($"{Root}/children/{id}/reference-persons", new { full_name = "Anna Rossi", phone = "123", relationship = "mother", is_guardian = true, can_pick_up = true, portal_contact_id = contact });
        var personId = (await person.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var access = await client.PostJsonAsync($"{Root}/reference-persons/{personId}/portal-access", new { });
        Assert.Equal(HttpStatusCode.Accepted, access.StatusCode);
        Assert.Contains(factory.Mailer.MagicLinks, m => string.Equals(m.RecipientEmail, "parent@family.example", StringComparison.Ordinal));

        using var plan = await client.PostJsonAsync($"{Root}/children/{id}/weekly-plans", new { valid_from = "2026-01-01", days = new { mon = new { from = "08:00", to = "17:00", meals = new[] { "lunch" } } } });
        using var badPlan = await client.PostJsonAsync($"{Root}/children/{id}/weekly-plans", new { valid_from = "2026-01-01", days = new { funday = new { from = "8", to = "17:00" } } });
        Assert.Equal(HttpStatusCode.Created, plan.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPlan.StatusCode);

        using var feePlan = await client.PostJsonAsync($"{Root}/fee-plans", new { name = "Flat", basis = "monthly_flat", amount = 800, tax_rate = 0, currency = "chf" });
        var feePlanId = (await feePlan.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var fee = await client.PostJsonAsync($"{Root}/children/{id}/fees", new { fee_plan_id = feePlanId, valid_from = "2026-01-01" });
        using var unknownFee = await client.PostJsonAsync($"{Root}/children/{id}/fees", new { fee_plan_id = Guid.NewGuid(), valid_from = "2026-01-01" });
        using var unknownChild = await client.PostJsonAsync($"{Root}/children/{Guid.NewGuid()}/fees", new { fee_plan_id = feePlanId, valid_from = "2026-01-01" });
        Assert.Equal(HttpStatusCode.Created, fee.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownFee.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownChild.StatusCode);

        using var shown = await client.GetAtAsync($"{Root}/children/{id}");
        var data = (await shown.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("Anna Rossi", data.GetProperty("reference_persons")[0].GetProperty("full_name").GetString());
        Assert.Equal("08:00", data.GetProperty("weekly_plans")[0].GetProperty("days").GetProperty("mon").GetProperty("from").GetString());
    }
}
