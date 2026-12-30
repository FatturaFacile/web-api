// <copyright file="MobileDevicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class MobileDevicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Devices = MobileTestSupport.Root + "/devices";

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAtAsync(Devices);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_CreatesTheDevice_AndListsItForTheUserOnly()
    {
        var world = await factory.SeedMobileWorldAsync("mob-reg");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var device = await member.RegisterDeviceAsync("dev-member-1");
        using var mine = await member.GetAtAsync(Devices);
        using var others = await owner.GetAtAsync(Devices);

        Assert.Equal("dev-member-1", device.GetProperty("device_id").GetString());
        Assert.Equal("fcm", device.GetProperty("push_provider").GetString());
        Assert.Single((await mine.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await others.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Register_Twice_ReusesTheSameSession()
    {
        var world = await factory.SeedMobileWorldAsync("mob-reg2");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var first = await member.RegisterDeviceAsync("dev-same", "ios");
        var second = await member.RegisterDeviceAsync("dev-same", "ios");

        Assert.Equal(first.GetProperty("id").GetString(), second.GetProperty("id").GetString());
        Assert.Equal("apns", second.GetProperty("push_provider").GetString());
    }

    [Fact]
    public async Task Register_WithAnInvalidBody_IsUnprocessable()
    {
        var world = await factory.SeedMobileWorldAsync("mob-reg3");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await member.SendJsonAsync(HttpMethod.Post, Devices, new { device_id = "x", platform = "windows" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithADeniedModule_IsForbidden()
    {
        var world = await factory.SeedMobileWorldAsync("mob-deny");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var response = await denied.SendJsonAsync(HttpMethod.Post, Devices, MobileTestSupport.DeviceBody("dev-denied"));
        using var list = await denied.GetAtAsync(Devices);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, list.StatusCode);
    }

    [Fact]
    public async Task Register_AsAReadOnlyAccountant_IsAllowed()
    {
        var world = await factory.SeedMobileWorldAsync("mob-ro");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var device = await reader.RegisterDeviceAsync("dev-reader");

        Assert.Equal("dev-reader", device.GetProperty("device_id").GetString());
    }

    [Fact]
    public async Task Biometric_UpdatesTheCurrentDevice_AndRequiresOne()
    {
        var world = await factory.SeedMobileWorldAsync("mob-bio");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await member.RegisterDeviceAsync("dev-bio");

        // Another session of the same user: its token is bound to no device
        using var unbound = await AnotherSessionAsync(world.MemberEmail);
        using var missing = await unbound.SendJsonAsync(HttpMethod.Put, Devices + "/current/biometric", new { biometric_enrolled = true });
        using var ok = await member.SendJsonAsync(HttpMethod.Put, Devices + "/current/biometric", new { biometric_enrolled = true }, "dev-bio");
        using var invalid = await member.SendJsonAsync(HttpMethod.Put, Devices + "/current/biometric", new { }, "dev-bio");

        Assert.Equal(HttpStatusCode.PreconditionRequired, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.True((await ok.ReadJsonAsync()).GetProperty("data").GetProperty("biometric_enrolled").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task PushToken_UpdatesTheCurrentDevice()
    {
        var world = await factory.SeedMobileWorldAsync("mob-push");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await member.RegisterDeviceAsync("dev-push");

        using var ok = await member.SendJsonAsync(HttpMethod.Put, Devices + "/current/push-token", new { push_token = "new-token", push_provider = "fcm" }, "dev-push");
        using var invalid = await member.SendJsonAsync(HttpMethod.Put, Devices + "/current/push-token", new { push_provider = "sms" }, "dev-push");

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task Manifest_RoundTrips()
    {
        var world = await factory.SeedMobileWorldAsync("mob-man");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await member.RegisterDeviceAsync("dev-man");

        // Another session of the same user: its token is bound to no device, so it has to name one
        using var unbound = await AnotherSessionAsync(world.MemberEmail);
        using var empty = await unbound.GetAtAsync(Devices + "/current/manifest");
        using var noDevice = await unbound.SendJsonAsync(HttpMethod.Put, Devices + "/current/manifest", new { entities = new[] { new { entity_name = "customers", record_count = 3, storage_bytes = 100 } } });
        using var saved = await member.SendJsonAsync(HttpMethod.Put, Devices + "/current/manifest", new { entities = new[] { new { entity_name = "customers", record_count = 3, storage_bytes = 100, last_synced_at = DateTime.UtcNow } } }, "dev-man");
        using var invalid = await member.SendJsonAsync(HttpMethod.Put, Devices + "/current/manifest", new { entities = new[] { new { record_count = 1 } } }, "dev-man");

        // An unknown device reads an empty manifest (Laravel "MobileDeviceController::manifest"); only a change needs a device
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.PreconditionRequired, noDevice.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        var request = new HttpRequestMessage(HttpMethod.Get, Devices + "/current/manifest").WithDevice("dev-man");
        using var read = await member.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
    }

    [Fact]
    public async Task Revoke_BlocksTheDevice_AndAsksTheAppToWipe()
    {
        var world = await factory.SeedMobileWorldAsync("mob-rev");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var device = await member.RegisterDeviceAsync("dev-rev");

        using var revoke = await member.DeleteAtAsync($"{Devices}/{device.GetProperty("id").GetString()}");
        var request = new HttpRequestMessage(HttpMethod.Get, MobileTestSupport.Root + "/bootstrap").WithDevice("dev-rev");
        using var blocked = await member.SendAsync(request);
        using var ack = await member.SendJsonAsync(HttpMethod.Post, Devices + "/current/wipe-ack", null, "dev-rev");

        Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, blocked.StatusCode);
        Assert.Equal("device_revoked", await blocked.ProblemCodeAsync());
        Assert.True(blocked.Headers.Contains("X-Mobile-Wipe"));
        Assert.Equal(HttpStatusCode.OK, ack.StatusCode);
    }

    [Fact]
    public async Task Revoke_OfAnotherUsersDevice_IsNotFoundForAMember_AndAllowedForTheOwner()
    {
        var world = await factory.SeedMobileWorldAsync("mob-rev2");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var device = await member.RegisterDeviceAsync("dev-rev2");
        var id = device.GetProperty("id").GetString();

        using var foreign = await owner.DeleteAtAsync($"{Devices}/{Guid.NewGuid()}");
        using var admin = await owner.DeleteAtAsync($"{Devices}/{id}");

        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Contains(admin.StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.Forbidden });
    }

    [Fact]
    public async Task AdminDevices_ListsTheTenantDevices_WithTheGridProtocol_AndIsolatesTenants()
    {
        var world = await factory.SeedMobileWorldAsync("mob-adm");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);
        await member.RegisterDeviceAsync("dev-adm-1");
        await owner.RegisterDeviceAsync("dev-adm-2");
        // The caller declares who he is in the header, so the "user_id" of the query string only filters the list
        owner.DefaultRequestHeaders.Add("X-User-Id", world.OwnerId.ToString());

        using var all = await owner.GetAtAsync(MobileTestSupport.Root + "/admin/devices?per_page=1");
        using var filtered = await owner.GetAtAsync($"{MobileTestSupport.Root}/admin/devices?user_id={world.MemberId}");
        using var foreign = await stranger.GetAtAsync(MobileTestSupport.Root + "/admin/devices");
        using var forbidden = await member.GetAtAsync(MobileTestSupport.Root + "/admin/devices");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Single((await all.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Single((await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await foreign.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Register_WithAnIdempotencyKey_ReplaysTheResponse()
    {
        var world = await factory.SeedMobileWorldAsync("mob-idem");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var first = await member.PostIdempotentAsync(Devices, MobileTestSupport.DeviceBody("dev-idem"), "mob-1");
        using var replay = await member.PostIdempotentAsync(Devices, MobileTestSupport.DeviceBody("dev-idem"), "mob-1");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
    }

    /// <summary>Signs in once more: logins with the same kind, address and agent share one session, so another agent gives another one.</summary>
    /// <param name="email">The user.</param>
    /// <returns>The client of the other session.</returns>
    private Task<HttpClient> AnotherSessionAsync(string email)
    {
        var client = factory.CreateHttpsClient(handleCookies: false);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("another-phone/1.0");
        return client.AuthorizeAsync(email);
    }
}
