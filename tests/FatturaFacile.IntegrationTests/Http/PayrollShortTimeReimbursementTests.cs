// <copyright file="PayrollShortTimeReimbursementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The submission and the reimbursement of the short-time work claims over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollShortTimeReimbursementTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll/short-time";

    /// <summary>A claim is submitted and reimbursed once, in that order, and a submitted claim is no longer recalculated.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Claim_IsSubmitted_AndReimbursed()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollReimbursement");
        var other = await factory.SeedPurchasesWorldAsync("PayrollReimbursementOther");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        await factory.UpdateEmployeeAsync(anna, e => e.BaseAnnualSalary = 120_000m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var caseId = await CaseAsync(owner);
        var march = await ClaimAsync(owner, caseId, anna, 3);

        using var early = await owner.PostAsJsonAsync($"{Root}/claims/{march}/reimbursement", new { amount = 100 });
        using var submitted = await owner.PostAsync($"{Root}/claims/{march}/submit", content: null);
        var claim = (await submitted.ReadJsonAsync()).GetProperty("data");
        using var submittedAgain = await owner.PostAsync($"{Root}/claims/{march}/submit", content: null);
        using var recalculated = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { year = 2026, month = 3, employees = new[] { new { employee_id = anna } } });

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal("submitted", claim.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, claim.GetProperty("submitted_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, claim.GetProperty("reimbursed_amount").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, submittedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, recalculated.StatusCode);

        using var noAmount = await owner.PostAsync($"{Root}/claims/{march}/reimbursement", content: null);
        using var negative = await owner.PostAsJsonAsync($"{Root}/claims/{march}/reimbursement", new { amount = -1 });
        using var text = await owner.PostAsJsonAsync($"{Root}/claims/{march}/reimbursement", new { amount = "much", paid_on = "April" });
        var textErrors = await text.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAmount.StatusCode);
        Assert.True((await noAmount.ReadJsonAsync()).HasError("amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);
        Assert.True(textErrors.HasError("amount"));
        Assert.True(textErrors.HasError("paid_on"));

        using var foreignSubmit = await otherOwner.PostAsync($"{Root}/claims/{march}/submit", content: null);
        using var foreignReimbursement = await otherOwner.PostAsJsonAsync($"{Root}/claims/{march}/reimbursement", new { amount = 1 });
        Assert.Equal(HttpStatusCode.NotFound, foreignSubmit.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignReimbursement.StatusCode);

        using var reimbursed = await owner.PostAsJsonAsync($"{Root}/claims/{march}/reimbursement", new { amount = 2400.5, paid_on = "2026-04-15" });
        var paid = (await reimbursed.ReadJsonAsync()).GetProperty("data");
        using var reimbursedAgain = await owner.PostAsJsonAsync($"{Root}/claims/{march}/reimbursement", new { amount = 1 });
        using var submittedLate = await owner.PostAsync($"{Root}/claims/{march}/submit", content: null);
        using var shown = await owner.GetAsync($"{Root}/claims/{march}");
        var shownClaim = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, reimbursed.StatusCode);
        Assert.Equal("reimbursed", paid.GetProperty("status").GetString());
        Assert.Equal("2400.50", paid.GetProperty("reimbursed_amount").GetString());
        Assert.Equal("2026-04-15", paid.GetProperty("reimbursed_on").GetString());
        Assert.Equal(HttpStatusCode.Conflict, reimbursedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, submittedLate.StatusCode);
        Assert.Equal("2400.50", shownClaim.GetProperty("reimbursed_amount").GetString());

        var april = await ClaimAsync(owner, caseId, anna, 4);
        using var aprilSubmitted = await owner.PostAsync($"{Root}/claims/{april}/submit", content: null);
        using var aprilReimbursed = await owner.PostAsJsonAsync($"{Root}/claims/{april}/reimbursement", new { amount = 0 });
        var aprilClaim = (await aprilReimbursed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, aprilSubmitted.StatusCode);
        Assert.Equal("0.00", aprilClaim.GetProperty("reimbursed_amount").GetString());
        Assert.Equal(DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), aprilClaim.GetProperty("reimbursed_on").GetString());
    }

    /// <summary>A claim that was submitted can still be applied to the payroll, once, and keeps its status.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task SubmittedClaim_CanStillBeApplied()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollReimbursementApply");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        await factory.UpdateEmployeeAsync(anna, e => e.BaseAnnualSalary = 120_000m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var caseId = await CaseAsync(owner);
        var may = await ClaimAsync(owner, caseId, anna, 5);
        var june = await ClaimAsync(owner, caseId, anna, 6);

        using var submitted = await owner.PostAsync($"{Root}/claims/{may}/submit", content: null);
        using var applied = await owner.PostAsync($"{Root}/claims/{may}/apply", content: null);
        var claim = (await applied.ReadJsonAsync()).GetProperty("data");
        using var appliedAgain = await owner.PostAsync($"{Root}/claims/{may}/apply", content: null);
        using var appliedFirst = await owner.PostAsync($"{Root}/claims/{june}/apply", content: null);
        using var submittedAfterApply = await owner.PostAsync($"{Root}/claims/{june}/submit", content: null);
        var lateClaim = (await submittedAfterApply.ReadJsonAsync()).GetProperty("data");
        using var recalculated = await owner.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new { year = 2026, month = 6, employees = new[] { new { employee_id = anna } } });

        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
        Assert.Equal("submitted", claim.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, claim.GetProperty("applied_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, appliedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, appliedFirst.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submittedAfterApply.StatusCode);
        Assert.Equal("submitted", lateClaim.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, recalculated.StatusCode);
    }

    /// <summary>The routes answer 404, 403 and 401 as they should.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Routes_RejectStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollReimbursementErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var unknown = Guid.NewGuid();

        using var unknownSubmit = await owner.PostAsync($"{Root}/claims/{unknown}/submit", content: null);
        using var unknownReimbursement = await owner.PostAsJsonAsync($"{Root}/claims/{unknown}/reimbursement", new { amount = 1 });
        using var forbiddenSubmit = await member.PostAsync($"{Root}/claims/{unknown}/submit", content: null);
        using var forbiddenReimbursement = await member.PostAsJsonAsync($"{Root}/claims/{unknown}/reimbursement", new { amount = 1 });
        using var unauthorizedSubmit = await anonymous.PostAsync($"{Root}/claims/{unknown}/submit", content: null);
        using var unauthorizedReimbursement = await anonymous.PostAsJsonAsync($"{Root}/claims/{unknown}/reimbursement", new { amount = 1 });

        Assert.Equal(HttpStatusCode.NotFound, unknownSubmit.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReimbursement.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenSubmit.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenReimbursement.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorizedSubmit.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorizedReimbursement.StatusCode);
    }

    private static async Task<string?> CaseAsync(HttpClient client)
    {
        using var created = await client.PostAsJsonAsync($"{Root}/cases", new { kind = "economic", cause = "Fewer orders", starts_on = "2026-03-01" });
        return (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
    }

    private static async Task<string?> ClaimAsync(HttpClient client, string? caseId, Guid employee, int month)
    {
        using var calculated = await client.PostAsJsonAsync($"{Root}/cases/{caseId}/claims", new
        {
            year = 2026,
            month,
            employees = new[] { new { employee_id = employee, target_hours = 160, worked_hours = 100, consented = true } },
        });
        return (await calculated.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
    }
}
