// <copyright file="SupplierComplianceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the compliance dossiers and the emergency overrides.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierComplianceTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal";
    private const string Self = "/api/v1/supplier-self-service";

    /// <summary>Missing documents block, an override lifts the block for a while and the supplier sees only its own side.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dossier_BlocksUntilApprovedOrOverridden()
    {
        factory.AttachmentDirectory = Path.Combine(Path.GetTempPath(), "fatturafacile-spc-" + Guid.NewGuid().ToString("N"));
        var world = await factory.SeedInvoicingWorldAsync("SpCompliance");
        var stranger = await factory.SeedInvoicingWorldAsync("SpComplianceOther");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-C1");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "clerk", TenantRoles.Member, "supplier_portal.write");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var clerk = await factory.CreateBearerClientAsync(memberEmail);
        using var other = await factory.CreateBearerClientAsync(stranger.OwnerEmail);
        using var seeding = await client.PostJsonAsync($"{Staff}/document-requirements/seed-defaults", new { country = "CH" });
        _ = await seeding.ReadJsonExpectingAsync(HttpStatusCode.OK);
        var email = $"dossier-{Guid.NewGuid():N}@supplier.test";
        _ = await PostCreatedAsync(client, $"{Staff}/onboardings", new { supplier_id = supplier, invitation_email = email, country = "CH" });

        var catalogue = await DataAsync(client, $"{Staff}/compliance/catalogue");
        Assert.Contains(catalogue.EnumerateArray(), t => string.Equals(t.GetProperty("code").GetString(), "UID_EXTRACT", StringComparison.Ordinal) && t.GetProperty("exists").GetBoolean());
        Assert.Contains(catalogue.EnumerateArray(), t => string.Equals(t.GetProperty("code").GetString(), "DURC", StringComparison.Ordinal) && !t.GetProperty("exists").GetBoolean());

        var path = $"{Staff}/suppliers/{supplier}/compliance";
        var dossier = await DataAsync(client, path);
        Assert.True(dossier.GetProperty("summary").GetProperty("is_blocked").GetBoolean());
        Assert.Equal(13, dossier.GetProperty("rows").GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Staff}/compliance/suppliers?blocked=1")).GetArrayLength());
        Assert.Equal(0, (await DataAsync(client, $"{Staff}/compliance/suppliers?blocked=0")).GetArrayLength());
        using var hidden = await other.GetAsync(new Uri(path, UriKind.Relative));
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        var grant = new { supplier_id = supplier, scope = "BOTH", reason = "Urgent spare part", expires_at = DateTime.UtcNow.AddDays(5) };
        using var denied = await clerk.PostJsonAsync($"{Staff}/compliance/overrides", grant);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        using var past = await client.PostJsonAsync($"{Staff}/compliance/overrides", new { supplier_id = supplier, scope = "BOTH", reason = "Urgent spare part", expires_at = DateTime.UtcNow.AddDays(-1) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, past.StatusCode);
        using var far = await client.PostJsonAsync($"{Staff}/compliance/overrides", new { supplier_id = supplier, scope = "BOTH", reason = "Urgent spare part", expires_at = DateTime.UtcNow.AddDays(120) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, far.StatusCode);
        var granted = await PostCreatedAsync(client, $"{Staff}/compliance/overrides", grant);
        Assert.Equal(1, (await DataAsync(client, $"{Staff}/compliance/overrides?supplier_id={supplier}&active=1")).GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, path)).GetProperty("overrides").GetArrayLength());
        using var revoked = await client.PostJsonAsync($"{Staff}/compliance/overrides/{granted.Id()}/revoke", new { reason = "No longer needed" });
        _ = await revoked.ReadJsonExpectingAsync(HttpStatusCode.OK);
        using var again = await client.PostJsonAsync($"{Staff}/compliance/overrides/{granted.Id()}/revoke", new { });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        using var portal = factory.CreateHttpsClient();
        using var requested = await portal.PostJsonAsync($"{Self}/auth/login-request", new { email });
        var code = Assert.Single(factory.Mailer.Otps, o => string.Equals(o.RecipientEmail, email, StringComparison.Ordinal)).Code;
        using var verified = await portal.PostJsonAsync($"{Self}/auth/verify", new { email, code });
        var session = (await verified.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        portal.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.GetProperty("token").GetString());

        var own = await DataAsync(portal, $"{Self}/dossier");
        Assert.True(own.GetProperty("blocked_orders_warning").GetProperty("is_blocked").GetBoolean());
        var matrix = await DataAsync(portal, $"{Self}/compliance");
        Assert.All(matrix.EnumerateArray(), row => Assert.Equal("missing", row.GetProperty("state").GetString()));
        var requirement = matrix[0].GetProperty("requirement_id").GetString()!;
        using var form = new MultipartFormDataContent
        {
            { new StringContent(requirement), "requirement_id" },
            { new StringContent("2030-12-31"), "expires_at" },
            { new ByteArrayContent(Encoding.UTF8.GetBytes("%PDF-1.4 proof")), "file", "proof.pdf" },
        };
        using var sent = await portal.PostAsync(new Uri($"{Self}/documents", UriKind.Relative), form);
        var document = (await sent.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        Assert.Equal(1, (await DataAsync(client, $"{Staff}/compliance/documents?verification_status=PENDING_REVIEW&supplier_id={supplier}")).GetArrayLength());
        using var accepted = await client.PostJsonAsync($"{Staff}/documents/{document}/accept", new { reviewer_notes = "Checked at the register" });
        Assert.Equal("APPROVED", (await accepted.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("verification_status").GetString());

        var history = await DataAsync(client, $"{path}/requirements/{requirement}/history");
        Assert.Equal("Checked at the register", history[0].GetProperty("reviewer_notes").GetString());
        var visible = await DataAsync(portal, $"{Self}/dossier/requirements/{requirement}/history");
        Assert.DoesNotContain("Checked at the register", visible.GetRawText(), StringComparison.Ordinal);
        using var file = await portal.GetAsync(new Uri($"{Self}/dossier/documents/{document}/file", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        using var unknown = await portal.GetAsync(new Uri($"{Self}/dossier/documents/{Guid.NewGuid()}/file", UriKind.Relative));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
