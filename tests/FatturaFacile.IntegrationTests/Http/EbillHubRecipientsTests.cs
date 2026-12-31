// <copyright file="EbillHubRecipientsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>What the eBill networks say about the customers, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class EbillHubRecipientsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Recipients = EbillHubTestSupport.Root + "/recipients";

    /// <summary>A look-up keeps the answer of the network as the subscription and in the directory of the customer, and a recent answer is trusted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookup_KeepsTheAnswerOfTheNetwork()
    {
        var (_, owner, customer, _, _) = await factory.SeedEbillWorldAsync("HubLookup");
        using var client = owner;
        var biller = await client.CreateBillerAsync(body => body["standing_approval_enabled"] = true);

        using var first = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = customer });
        var found = await first.HubDataAsync();
        using var cached = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = customer });
        using var refreshed = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = customer, force_refresh = true });
        using var listed = await client.GetAtAsync(Recipients);
        using var active = await client.GetAtAsync(Recipients + "?filter[subscription_status][]=active");
        using var blocked = await client.GetAtAsync(Recipients + "?filter[subscription_status][]=blocked");
        using var byCustomer = await client.GetAtAsync($"{Recipients}/by-customer/{customer}");

        Assert.Equal("active", found.GetProperty("subscription_status").GetString());
        Assert.Equal(customer.ToString(), found.GetProperty("customer_id").GetString());
        Assert.Equal(biller, found.GetProperty("biller_profile_id").GetString());
        Assert.StartsWith("41", found.GetProperty("ebill_account_id").GetString(), StringComparison.Ordinal);
        Assert.True(found.GetProperty("standing_approval_active").GetBoolean());
        Assert.NotEqual(JsonValueKind.Null, found.GetProperty("last_verified_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, found.GetProperty("lookup_email").ValueKind);
        Assert.StartsWith("CHE", found.GetProperty("lookup_uid").GetString(), StringComparison.Ordinal);
        var contact = await factory.InGlobalScopeAsync(ctx => ctx.Set<Contact>().IgnoreQueryFilters().AsNoTracking().SingleAsync(c => c.Id == customer));
        Assert.Equal("enrolled", contact.EbillStatus);
        Assert.Equal(found.GetProperty("ebill_account_id").GetString(), contact.EbillRecipientId);
        var again = await cached.HubDataAsync();
        Assert.Equal(found.Id(), again.Id());
        Assert.Equal(found.GetProperty("last_verified_at").GetDateTime(), again.GetProperty("last_verified_at").GetDateTime());
        var forced = await refreshed.HubDataAsync();
        Assert.Equal(found.Id(), forced.Id());
        Assert.True(forced.GetProperty("last_verified_at").GetDateTime() >= again.GetProperty("last_verified_at").GetDateTime());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, (await active.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await blocked.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(found.Id(), (await byCustomer.HubDataAsync()).Id());
    }

    /// <summary>A look-up by e-mail address, UID or eBill account is answered without being stored, and the status of the network becomes the subscription status.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookup_AnswersByEmailUidAndAccountWithoutStoringIt()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubLookupLoose");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var biller = await client.CreateBillerAsync();

        using var enrolled = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, email = "ebill.user@example.ch" });
        using var pending = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, email = "optin.user@example.ch" });
        using var suspended = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, email = "suspended.user@example.ch" });
        using var unknown = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, email = "nobody@example.ch" });
        using var byUid = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, uid = "CHE-109.322.551" });
        using var byUidNotEnrolled = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, uid = "CHE-109.322.568" });
        using var byAccount = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, ebill_account_id = EbillHubTestSupport.BillerId });
        using var listed = await client.GetAtAsync(Recipients);

        var active = await enrolled.HubDataAsync();
        Assert.Equal("active", active.GetProperty("subscription_status").GetString());
        Assert.Equal(JsonValueKind.Null, active.GetProperty("id").ValueKind);
        Assert.Equal(JsonValueKind.Null, active.GetProperty("customer_id").ValueKind);
        Assert.Equal("ebill.user@example.ch", active.GetProperty("lookup_email").GetString());
        Assert.False(active.GetProperty("standing_approval_active").GetBoolean());
        Assert.Equal("pending_consent", (await pending.HubDataAsync()).GetProperty("subscription_status").GetString());
        Assert.Equal("blocked", (await suspended.HubDataAsync()).GetProperty("subscription_status").GetString());
        var none = await unknown.HubDataAsync();
        Assert.Equal("not_subscribed", none.GetProperty("subscription_status").GetString());
        Assert.Equal(JsonValueKind.Null, none.GetProperty("ebill_account_id").ValueKind);
        Assert.Equal("active", (await byUid.HubDataAsync()).GetProperty("subscription_status").GetString());
        Assert.Equal("not_subscribed", (await byUidNotEnrolled.HubDataAsync()).GetProperty("subscription_status").GetString());
        var account = await byAccount.HubDataAsync();
        Assert.Equal("active", account.GetProperty("subscription_status").GetString());
        Assert.Equal(EbillHubTestSupport.BillerId, account.GetProperty("ebill_account_id").GetString());
        Assert.Equal(0, (await listed.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    /// <summary>A customer is looked up by what is known of it: its eBill account, its UID or its e-mail address, in that order.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookup_UsesWhatIsKnownOfTheCustomer()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubLookupCustomer");
        var withAccount = await factory.AddContactAsync(world.Tenant, "Account AG", configure: c => c.RecordEbillDirectory(EbillHubTestSupport.BillerId, "unknown", null, DateTime.UtcNow));
        var withEmail = await factory.AddContactAsync(world.Tenant, "Email AG", configure: c => c.SetChannels("ebill.customer@example.ch", null));
        var bare = await factory.AddContactAsync(world.Tenant, "Bare AG");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var biller = await client.CreateBillerAsync();

        using var account = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = withAccount });
        using var email = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = withEmail });
        using var nothing = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = bare });

        Assert.Equal("active", (await account.HubDataAsync()).GetProperty("subscription_status").GetString());
        var byEmail = await email.HubDataAsync();
        Assert.Equal("active", byEmail.GetProperty("subscription_status").GetString());
        Assert.Equal("ebill.customer@example.ch", byEmail.GetProperty("lookup_email").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.True((await nothing.ReadJsonAsync()).HasError("customer_id"));
    }

    /// <summary>The look-up is validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookup_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubLookupInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var biller = await client.CreateBillerAsync();

        using var empty = await client.PostJsonAsync(Recipients + "/lookup", new { });
        using var invalid = await client.PostJsonAsync(Recipients + "/lookup", new
        {
            biller_profile_id = biller,
            email = "not-an-email",
            uid = new string('9', 21),
            ebill_account_id = new string('a', 41),
            force_refresh = "maybe",
        });
        using var longEmail = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, email = new string('e', 190) + "@example.ch" });
        using var badUid = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, uid = "XYZ" });
        using var unknownBiller = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = Guid.NewGuid(), email = "ebill@example.ch" });
        using var unknownCustomer = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, customer_id = Guid.NewGuid() });
        using var badAccount = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, ebill_account_id = "   " });
        using var badEmail = await client.PostJsonAsync(Recipients + "/lookup", new { biller_profile_id = biller, email = "a@b" });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("biller_profile_id") && emptyBody.HasError("customer_id"));
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.True(invalidBody.HasError("email") && invalidBody.HasError("uid") && invalidBody.HasError("ebill_account_id") && invalidBody.HasError("force_refresh"));
        Assert.True((await longEmail.ReadJsonAsync()).HasError("email"));
        Assert.True((await badUid.ReadJsonAsync()).HasError("uid"));
        Assert.True((await unknownBiller.ReadJsonAsync()).HasError("biller_profile_id"));
        Assert.True((await unknownCustomer.ReadJsonAsync()).HasError("customer_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badAccount.StatusCode);
        Assert.True((await badEmail.ReadJsonAsync()).HasError("email"));
    }

    /// <summary>A customer that does not exist, or has no subscription, is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ByCustomer_IsNotFoundWithoutASubscription()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubByCustomer");
        var customer = await factory.AddContactAsync(world.Tenant, "No Subscription AG");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await client.GetAtAsync($"{Recipients}/by-customer/{Guid.NewGuid()}");
        using var none = await client.GetAtAsync($"{Recipients}/by-customer/{customer}");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("ebill_hub_customer_not_found", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("ebill_hub_subscription_not_found", (await none.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>The routes need a session and the module, a look-up needs write access, and another company's customers are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Recipients_AreProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("HubRecipientsAccess");
        var foreignCustomer = await factory.AddContactAsync(world.Foreign, "Foreign Customer AG");
        var deniedEmail = await factory.AddHubDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Recipients);
        using var forbidden = await denied.GetAtAsync(Recipients);
        using var forbiddenLookup = await denied.PostJsonAsync(Recipients + "/lookup", new { email = "ebill@example.ch" });
        using var readOnlyLookup = await reader.PostJsonAsync(Recipients + "/lookup", new { email = "ebill@example.ch" });
        using var read = await reader.GetAtAsync(Recipients);
        using var other = await owner.GetAtAsync($"{Recipients}/by-customer/{foreignCustomer}");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenLookup.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyLookup.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }
}
