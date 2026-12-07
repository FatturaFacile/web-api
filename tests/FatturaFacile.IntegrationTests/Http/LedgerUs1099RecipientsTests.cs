// <copyright file="LedgerUs1099RecipientsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.Us1099TestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerUs1099RecipientsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Recipient_IsCreatedAndListedByName()
    {
        using var world = await factory.SeedVatWorldAsync("U9RecList");

        using var created = await world.Client.PostAsJsonAsync(Us1099RecipientsRoot, RecipientBody("Zed Services"));
        var text = await created.Content.ReadAsStringAsync();
        _ = await world.Client.CreateRecipientAsync(RecipientBody("alpha Studio", tin: null));
        var list = await world.Client.ReadDataAsync(Us1099RecipientsRoot);

        var body = JsonElement.Parse(text);
        var data = body.GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("1099 recipient created successfully", body.GetProperty("message").GetString());
        Assert.Equal(("Zed Services", "Zed Services LLC", "ein", "6789", "TX", "1099-NEC", false, "2026-01-05"), (data.GetProperty("name").GetString(), data.GetProperty("business_name").GetString(), data.GetProperty("tin_type").GetString(), data.GetProperty("tin_last4").GetString(), data.GetProperty("state").GetString(), data.GetProperty("default_form").GetString(), data.GetProperty("is_exempt").GetBoolean(), data.GetProperty("w9_received_on").GetString()));
        Assert.DoesNotContain("3456789", text, StringComparison.Ordinal);
        Assert.False(data.TryGetProperty("tin", out _));
        Assert.Equal(["alpha Studio", "Zed Services"], list.EnumerateArray().Select(r => r.GetProperty("name").GetString()!));
        Assert.Equal(JsonValueKind.Null, list[0].GetProperty("tin_last4").ValueKind);
    }

    [Fact]
    public async Task Recipient_IsCreatedWithTheDefaultsAndTheContact()
    {
        using var world = await factory.SeedVatWorldAsync("U9RecDefaults");
        var contact = Guid.NewGuid();

        var minimal = await world.Client.CreateRecipientAsync(new { name = "Minimal", contact_id = contact });

        Assert.Equal(("ein", "1099-NEC", false, contact.ToString()), (minimal.GetProperty("tin_type").GetString(), minimal.GetProperty("default_form").GetString(), minimal.GetProperty("is_exempt").GetBoolean(), minimal.GetProperty("contact_id").GetString()));
    }

    [Fact]
    public async Task Recipient_IsUpdatedKeepingTheFieldsThatAreNotSent()
    {
        using var world = await factory.SeedVatWorldAsync("U9RecUpdate");
        var recipient = await world.Client.CreateRecipientAsync(RecipientBody());
        var path = $"{Us1099RecipientsRoot}/{recipient.Id()}";

        using var updated = await world.Client.PutAsJsonAsync(path, new { name = "Renamed", state = "ny", tin = "987-65-4321", tin_type = "ssn", default_form = "1099-MISC", is_exempt = true, contact_id = Guid.NewGuid() });
        var json = await updated.ReadJsonAsync();
        using var cleared = await world.Client.PutAsJsonAsync(path, new { tin = (string?)null, city = (string?)null, w9_received_on = (string?)null });
        var clearedJson = await cleared.ReadJsonAsync();
        using var untouched = await world.Client.PutAsJsonAsync(path, new { });

        var data = json.GetProperty("data");
        var after = clearedJson.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("1099 recipient updated successfully", json.GetProperty("message").GetString());
        Assert.Equal(("Renamed", "NY", "4321", "ssn", "1099-MISC", true, "Austin"), (data.GetProperty("name").GetString(), data.GetProperty("state").GetString(), data.GetProperty("tin_last4").GetString(), data.GetProperty("tin_type").GetString(), data.GetProperty("default_form").GetString(), data.GetProperty("is_exempt").GetBoolean(), data.GetProperty("city").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("contact_id").ValueKind);
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (after.GetProperty("tin_last4").ValueKind, after.GetProperty("city").ValueKind, after.GetProperty("w9_received_on").ValueKind));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
    }

    [Fact]
    public async Task Recipient_IsDeletedTogetherWithItsPayments()
    {
        using var world = await factory.SeedVatWorldAsync("U9RecDelete");
        var recipient = await world.Client.CreateRecipientAsync(RecipientBody());
        var other = await world.Client.CreateRecipientAsync(RecipientBody("Other"));
        _ = await world.Client.CreatePaymentAsync(PaymentBody(recipient.Id()));
        _ = await world.Client.CreatePaymentAsync(PaymentBody(other.Id()));

        using var deleted = await world.Client.DeleteAtAsync($"{Us1099RecipientsRoot}/{recipient.Id()}");
        var json = await deleted.ReadJsonAsync();
        using var again = await world.Client.DeleteAtAsync($"{Us1099RecipientsRoot}/{recipient.Id()}");
        var recipients = await world.Client.ReadDataAsync(Us1099RecipientsRoot);
        var payments = await world.Client.ReadDataAsync(Us1099PaymentsRoot);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("1099 recipient deleted successfully", json.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(other.Id(), Assert.Single(recipients.EnumerateArray()).Id());
        Assert.Equal(other.Id(), Assert.Single(payments.EnumerateArray()).GetProperty("recipient_id").GetString());
    }

    [Fact]
    public async Task Create_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("U9RecInvalid");

        using var empty = await world.Client.PostAsJsonAsync(Us1099RecipientsRoot, new { });
        using var badValues = await world.Client.PostAsJsonAsync(Us1099RecipientsRoot, new { name = "A", tin_type = "itin", tin = "123", state = "T", default_form = "1099-K" });
        using var tooLong = await world.Client.PostAsJsonAsync(Us1099RecipientsRoot, new { name = new string('n', 191), business_name = new string('b', 191), address_line = new string('a', 191), city = new string('c', 81), zip = new string('z', 11) });
        using var types = await world.Client.PostAsJsonAsync(Us1099RecipientsRoot, new { name = 1, contact_id = "x", is_exempt = "yes", w9_received_on = "soon" });

        Assert.All(new[] { empty, badValues, tooLong, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["name"], await Us1099ErrorKeysAsync(empty));
        Assert.Equal(["default_form", "state", "tin", "tin_type"], await Us1099ErrorKeysAsync(badValues));
        Assert.Equal(["address_line", "business_name", "city", "name", "zip"], await Us1099ErrorKeysAsync(tooLong));
        Assert.Equal(["contact_id", "is_exempt", "name", "w9_received_on"], await Us1099ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Update_RejectsInvalidBodiesAndUnknownIds()
    {
        using var world = await factory.SeedVatWorldAsync("U9RecUpdateInvalid");
        var recipient = await world.Client.CreateRecipientAsync(RecipientBody());
        var path = $"{Us1099RecipientsRoot}/{recipient.Id()}";

        using var blank = await world.Client.PutAsJsonAsync(path, new { name = string.Empty });
        using var badTin = await world.Client.PutAsJsonAsync(path, new { tin = "12-34", state = "TEX" });
        using var missing = await world.Client.PutAsJsonAsync($"{Us1099RecipientsRoot}/{Guid.NewGuid()}", new { name = "X" });
        using var missingDelete = await world.Client.DeleteAtAsync($"{Us1099RecipientsRoot}/{Guid.NewGuid()}");

        Assert.Equal(["name"], await Us1099ErrorKeysAsync(blank));
        Assert.Equal(["state", "tin"], await Us1099ErrorKeysAsync(badTin));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingDelete.StatusCode);
    }

    [Fact]
    public async Task Recipient_OfAnotherTenantIsInvisible()
    {
        using var world = await factory.SeedVatWorldAsync("U9RecIsolation");
        using var other = await factory.SeedVatWorldAsync("U9RecIsolationOther");
        var theirs = await other.Client.CreateRecipientAsync(RecipientBody());

        var own = await world.Client.ReadDataAsync(Us1099RecipientsRoot);
        using var update = await world.Client.PutAsJsonAsync($"{Us1099RecipientsRoot}/{theirs.Id()}", new { name = "Taken" });
        using var delete = await world.Client.DeleteAtAsync($"{Us1099RecipientsRoot}/{theirs.Id()}");
        using var payment = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, PaymentBody(theirs.Id()));

        Assert.Equal(0, own.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, payment.StatusCode);
    }
}
