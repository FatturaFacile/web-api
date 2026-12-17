// <copyright file="QualityComplaintTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>End-to-end behaviour of the customer complaints of the quality module.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityComplaintTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/quality";
    private const string List = $"{Root}/complaints";

    [Fact]
    public async Task Complaints_AreRegistered_Listed_AndChanged()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityComplaint");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var first = await client.CreateAsync(List, new { customer_name = "Acme", description = "Broken seal", severity = "major", received_at = "2030-01-02" });
        var second = (await client.CreateAsync(List, new { customer_name = "Beta", description = "Late", channel = "phone" })).Id();
        using var invalid = await client.PostAsJsonAsync(List, new { channel = "x", severity = "x", owner_id = Guid.NewGuid(), contact_id = Guid.NewGuid() });
        using var denied = await reader.PostAsJsonAsync(List, new { customer_name = "x", description = "x" });
        using var changed = await client.PutAsJsonAsync($"{List}/{first.Id()}", new { reference = "PO-1", owner_id = world.Owner });
        using var blank = await client.PutAsJsonAsync($"{List}/{first.Id()}", new { customer_name = string.Empty, received_at = (string?)null });
        using var filtered = await client.GetAtAsync($"{List}?open=1&severity=major&status=received&owner_id={world.Owner}");
        using var unknownOwner = await client.GetAtAsync($"{List}?owner_id=zz");
        using var missing = await client.GetAtAsync($"{List}/{Guid.NewGuid()}");
        using var shown = await reader.GetAtAsync($"{List}/{second}");

        Assert.EndsWith("-0001", first.GetProperty("number").GetString(), StringComparison.Ordinal);
        Assert.Equal("received", first.GetProperty("status").GetString());
        Assert.Equal("email", first.GetProperty("channel").GetString());
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "customer_name", "description", "channel", "severity", "owner_id", "contact_id" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("PO-1", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("reference").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await unknownOwner.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
    }

    [Fact]
    public async Task Complaints_AreInvestigated_Linked_Answered_AndClosed()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityComplaintFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var complaint = $"{List}/{(await client.CreateAsync(List, new { customer_name = "Acme", description = "Broken" })).Id()}";

        using var tooEarly = await client.PostAsJsonAsync($"{complaint}/reply", new { reply_text = "Sorry" });
        using var investigated = await client.PostAsJsonAsync($"{complaint}/investigate", new { owner_id = world.Owner });
        using var again = await client.PostAtAsync($"{complaint}/investigate");
        using var noCause = await client.PostAsJsonAsync($"{complaint}/root-cause", new { });
        using var raised = await client.PostAtAsync($"{complaint}/raise-nonconformity");
        using var raisedTwice = await client.PostAtAsync($"{complaint}/raise-nonconformity");
        using var empty = await client.PostAsJsonAsync($"{complaint}/link", new { });
        using var unknown = await client.PostAsJsonAsync($"{complaint}/link", new { nonconformity_id = Guid.NewGuid(), capa_action_id = Guid.NewGuid() });
        using var replied = await client.PostAsJsonAsync($"{complaint}/reply", new { reply_text = "Sorry" });
        using var withoutCause = await client.PostAtAsync($"{complaint}/close");
        using var cause = await client.PostAsJsonAsync($"{complaint}/root-cause", new { root_cause = "Seal" });
        using var stillOpen = await client.PostAtAsync($"{complaint}/close");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooEarly.StatusCode);
        Assert.Equal("investigating", (await investigated.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCause.StatusCode);
        Assert.Equal(HttpStatusCode.OK, raised.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, raisedTwice.StatusCode);
        var errors = await empty.ReadJsonAsync();
        Assert.True(errors.HasError("nonconformity_id"));
        Assert.True(errors.HasError("capa_action_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal("replied", (await replied.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutCause.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cause.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stillOpen.StatusCode);

        var other = (await client.CreateAsync($"{Root}/nonconformities", new { title = "Other", source = "internal" })).Id();
        var action = (await client.CreateAsync($"{Root}/capa-actions", new { title = "Fix", owner_id = world.Owner, due_date = "2030-01-01", nonconformity_id = other })).Id();
        using var mismatched = await client.PostAsJsonAsync($"{complaint}/link", new { capa_action_id = action });
        using var relinked = await client.PostAsJsonAsync($"{complaint}/link", new { nonconformity_id = other, capa_action_id = action });
        using var cancelled = await client.PostAsJsonAsync($"{Root}/nonconformities/{other}/cancel", new { reason = "Duplicate" });
        using var closed = await client.PostAsJsonAsync($"{complaint}/close", new { closure_notes = "Done" });
        using var locked = await client.PutAsJsonAsync(complaint, new { reference = "late" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatched.StatusCode);
        Assert.Equal(action, (await relinked.ReadJsonAsync()).GetProperty("data").GetProperty("capa_action_id").GetString());
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("closed", (await closed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
    }

    [Fact]
    public async Task UnjustifiedComplaints_AreRejected_WithTheReason()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityComplaintReject");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var complaint = $"{List}/{(await client.CreateAsync(List, new { customer_name = "Acme", description = "Noise" })).Id()}";

        using var noReason = await client.PostAsJsonAsync($"{complaint}/reject", new { });
        using var rejected = await client.PostAsJsonAsync($"{complaint}/reject", new { reason = "Not justified" });
        using var linked = await client.PostAtAsync($"{complaint}/raise-nonconformity");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", data.GetProperty("status").GetString());
        Assert.Equal("Not justified", data.GetProperty("closure_notes").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, linked.StatusCode);
    }
}
