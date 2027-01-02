// <copyright file="SupplierPortalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the supplier portal: access, onboarding and documents.</summary>
/// <param name="factory">The API factory, capturing mails and files.</param>
public sealed class SupplierPortalTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal";
    private const string Self = "/api/v1/supplier-self-service";

    /// <summary>A supplier is invited, signs in, provides its documents and is approved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Onboarding_FromInvitationToApproval()
    {
        factory.AttachmentDirectory = Path.Combine(Path.GetTempPath(), "fatturafacile-sp-" + Guid.NewGuid().ToString("N"));
        var world = await factory.SeedInvoicingWorldAsync("SpFlow");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var seeding = await client.PostJsonAsync($"{Staff}/document-requirements/seed-defaults", new { country = "CH" });
        var seeded = await seeding.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal(13, seeded.GetProperty("created").GetInt32());
        var custom = await PostCreatedAsync(client, $"{Staff}/document-requirements", new { code = "NDA", name = "NDA", is_mandatory = false });
        using var changed = await client.PutJsonAsync($"{Staff}/document-requirements/{custom.Id()}", new { name = "Non disclosure" });
        _ = await changed.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal(14, (await DataAsync(client, $"{Staff}/document-requirements?country=CH")).GetArrayLength());

        var email = $"owner-{Guid.NewGuid():N}@supplier.test";
        var onboarding = await PostCreatedAsync(client, $"{Staff}/onboardings", new { supplier_id = supplier, invitation_email = email, country = "CH" });
        var link = Assert.Single(factory.Mailer.MagicLinks, m => string.Equals(m.RecipientEmail, email, StringComparison.Ordinal)).VerifyUrl;
        var token = link[(link.IndexOf("magic=", StringComparison.Ordinal) + 6)..];

        using var portal = factory.CreateHttpsClient();
        using var read = await portal.GetAsync(new Uri($"{Self}/auth/exchange?token={token}", UriKind.Relative));
        Assert.False(read.IsSuccessStatusCode);
        var session = await PostAsync(portal, $"{Self}/auth/exchange", new { token });
        portal.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.GetProperty("token").GetString());
        using var reused = await portal.PostJsonAsync($"{Self}/auth/exchange", new { token });
        Assert.Equal(HttpStatusCode.Unauthorized, reused.StatusCode);

        var me = await DataAsync(portal, $"{Self}/me");
        Assert.True(me.GetProperty("can_edit").GetBoolean());
        _ = await DataAsync(portal, $"{Self}/auth/session");
        var registered = await PostAsync(portal, $"{Self}/registration", new { legal_name = "Supplier SA", country = "CH", vat_number = "CHE-123.456.788", address_line = "Via Uno 1", postal_code = "6900", city = "Lugano", contact_name = "Anna", contact_email = email });
        Assert.Equal("registration_submitted", registered.GetProperty("status").GetString());
        using var early = await portal.PostJsonAsync($"{Self}/submit-for-review", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);

        var documents = new List<string>();
        foreach (var requirement in me.GetProperty("requirements").EnumerateArray().Where(r => r.GetProperty("is_mandatory").GetBoolean()))
        {
            using var form = DocumentForm(requirement.Id(), "%PDF-1.4 proof");
            using var sent = await portal.PostAsync(new Uri($"{Self}/documents", UriKind.Relative), form);
            documents.Add((await sent.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id());
        }

        using var bad = DocumentForm(custom.Id(), "not a document");
        using var refused = await portal.PostAsync(new Uri($"{Self}/documents", UriKind.Relative), bad);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);

        var submitted = await PostAsync(portal, $"{Self}/submit-for-review", new { });
        Assert.Equal("under_review", submitted.GetProperty("status").GetString());
        using var blocked = await client.PostJsonAsync($"{Staff}/onboardings/{onboarding.Id()}/approve", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        foreach (var document in documents)
        {
            _ = await PostAsync(client, $"{Staff}/documents/{document}/accept", new { });
        }

        using var file = await client.GetAsync(new Uri($"{Staff}/documents/{documents[0]}/download", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        using var preview = await client.GetAsync(new Uri($"{Staff}/documents/{documents[0]}/preview", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(documents.Count, (await DataAsync(client, $"{Staff}/documents?supplier_id={supplier}&status=accepted")).GetArrayLength());

        using var unassessed = await client.PostJsonAsync($"{Staff}/onboardings/{onboarding.Id()}/approve", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unassessed.StatusCode);
        await SupplierPortalTestSupport.QualifyAsync(client, supplier, score: 9);
        var approved = await PostAsync(client, $"{Staff}/onboardings/{onboarding.Id()}/approve", new { notes = "ok" });
        Assert.Equal("approved", approved.GetProperty("status").GetString());
        _ = await DataAsync(client, $"{Staff}/onboardings?status=approved");
        _ = await DataAsync(client, $"{Staff}/onboardings/{onboarding.Id()}");
        _ = await DataAsync(client, $"{Staff}/activity-logs?supplier_id={supplier}&actor_type=supplier");

        _ = await PostAsync(client, $"{Staff}/onboardings/{onboarding.Id()}/block", new { reason = "Fraud check" });
        using var shut = await portal.GetAsync(new Uri($"{Self}/me", UriKind.Relative));
        Assert.Equal(HttpStatusCode.Unauthorized, shut.StatusCode);
    }

    /// <summary>Codes, profile changes, suspension and tenant isolation.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PortalUsers_SignInByCodeAndAreSuspended()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpUsers");
        var other = await factory.SeedInvoicingWorldAsync("SpUsersOther");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var email = $"anna-{Guid.NewGuid():N}@supplier.test";
        var user = await PostCreatedAsync(client, $"{Staff}/suppliers/{supplier}/portal-users", new { name = "Anna", email, org_role = "ADMIN" });
        _ = await PostAsync(client, $"{Staff}/portal-users/{user.Id()}/resend-invitation", new { });
        Assert.Equal(1, (await DataAsync(client, $"{Staff}/suppliers/{supplier}/portal-users")).GetArrayLength());
        using var hidden = await stranger.GetAsync(new Uri($"{Staff}/suppliers/{supplier}/portal-users", UriKind.Relative));
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        var issued = await PostCreatedAsync(client, $"{Staff}/magic-links", new { supplier_id = supplier, purpose = "login", email });
        var revoked = await PostAsync(client, $"{Staff}/magic-links/{issued.Id()}/revoke", new { });
        Assert.False(revoked.GetProperty("is_usable").GetBoolean());
        _ = await DataAsync(client, $"{Staff}/magic-links?supplier_id={supplier}");

        using var portal = factory.CreateHttpsClient();
        _ = await PostAsync(portal, $"{Self}/auth/login-request", new { email });
        var code = Assert.Single(factory.Mailer.Otps, o => string.Equals(o.RecipientEmail, email, StringComparison.Ordinal)).Code;
        using var wrong = await portal.PostJsonAsync($"{Self}/auth/verify", new { email, code = string.Equals(code, "000000", StringComparison.Ordinal) ? "111111" : "000000" });
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        var session = await PostAsync(portal, $"{Self}/auth/verify", new { email, code });
        portal.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.GetProperty("token").GetString());

        var change = await PostCreatedAsync(portal, $"{Self}/profile-changes", new { company_name = "Renamed supplier", reason = "Merger" });
        Assert.Equal(1, (await DataAsync(portal, $"{Self}/profile-changes")).GetArrayLength());
        _ = await DataAsync(client, $"{Staff}/profile-changes?status=pending");
        _ = await PostAsync(client, $"{Staff}/profile-changes/{change.Id()}/approve", new { });
        var profile = await DataAsync(portal, $"{Self}/profile");
        Assert.Equal("Renamed supplier", profile.GetProperty("company_name").GetString());
        using var decided = await client.PostJsonAsync($"{Staff}/profile-changes/{change.Id()}/reject", new { note = "late" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, decided.StatusCode);

        _ = await PostAsync(client, $"{Staff}/portal-users/{user.Id()}/suspend", new { });
        using var suspended = await portal.GetAsync(new Uri($"{Self}/me", UriKind.Relative));
        Assert.Equal(HttpStatusCode.Unauthorized, suspended.StatusCode);
        _ = await PostAsync(client, $"{Staff}/portal-users/{user.Id()}/reactivate", new { });
        _ = await DataAsync(portal, $"{Self}/activity");
        _ = await PostAsync(portal, $"{Self}/logout", new { });
        using var gone = await portal.GetAsync(new Uri($"{Self}/activity", UriKind.Relative));
        Assert.Equal(HttpStatusCode.Unauthorized, gone.StatusCode);
        using var ended = await portal.PostJsonAsync($"{Self}/auth/logout", new { });
        Assert.Equal(HttpStatusCode.Unauthorized, ended.StatusCode);
    }

    private static MultipartFormDataContent DocumentForm(string requirement, string content)
    {
        return new MultipartFormDataContent
        {
            { new StringContent(requirement), "requirement_id" },
            { new StringContent("2030-12-31"), "expires_at" },
            { new ByteArrayContent(Encoding.UTF8.GetBytes(content)), "file", "proof.pdf" },
        };
    }

    private static async Task<JsonElement> PostAsync(HttpClient client, string uri, object body)
    {
        using var response = await client.PostJsonAsync(uri, body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }
}
