// <copyright file="AssociationsReimbursementsAndImportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of registry imports, reimbursements, settings, section accounts and shift substitutions (T2-23).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsReimbursementsAndImportsTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Base = "/api/v1/associations";

    private const string Reimbursements = Base + "/reimbursements";

    private const string Imports = Base + "/registry-imports";

    /// <summary>Every route needs a user and the module; unknown records are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccess()
    {
        var seed = await factory.SeedAssociationAsync();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        var id = Guid.NewGuid();
        foreach (var route in new[] { Reimbursements, $"{Base}/settings", $"{Base}/shifts/attention", $"{Base}/sections/2027/report", $"{Base}/reimbursement-attachments/{id}/download", $"{Imports}/{id}" })
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        }

        foreach (var route in new[] { Reimbursements, $"{Imports}/{id}/commit", $"{Reimbursements}/{id}/decision", $"{Reimbursements}/{id}/pay", $"{Base}/shift-assignments/{id}/substitution-request", $"{Base}/shift-assignments/{id}/substitute" })
        {
            using var forbidden = await reader.PostAsJsonAsync(route, new { });
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        using var noImport = await owner.GetAsync($"{Imports}/{id}");
        Assert.Equal(HttpStatusCode.NotFound, noImport.StatusCode);
        using var noProof = await owner.GetAsync($"{Base}/reimbursement-attachments/{id}/download");
        Assert.Equal(HttpStatusCode.NotFound, noProof.StatusCode);
        using var noAssignment = await owner.PostAsJsonAsync($"{Base}/shift-assignments/{id}/substitution-request", new { });
        Assert.Equal(HttpStatusCode.NotFound, noAssignment.StatusCode);
        using var noYear = await owner.GetAsync($"{Base}/sections/1/report");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
    }

    /// <summary>A journey is submitted, proven, approved, paid to the ledger and counted in the accounts of its section.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reimbursement_IsDecidedPaidAndReportedBySection()
    {
        var seed = await factory.SeedAssociationAsync();
        var (account, costCenter) = await SeedSectionAsync(seed);
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        var day = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        using var incomplete = await owner.PostAsJsonAsync(Reimbursements, new { member_id = seed.AdultId, kind = "mileage", incurred_on = day, description = "Away match" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
        using var nothing = await owner.PostAsJsonAsync(Reimbursements, new { member_id = seed.AdultId, kind = "expense", incurred_on = day, description = "Nothing", amount = "0" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);

        using var created = await owner.PostAsJsonAsync(Reimbursements, new { member_id = seed.AdultId, kind = "mileage", incurred_on = day, description = "Away match", vehicle = "Car", plate = "TI 123", distance_km = "12.50", unit_price = "0.7", cost_center_id = costCenter });
        var row = await created.DataAsync(HttpStatusCode.Created);
        Assert.Equal(8.75m, row.GetProperty("amount").GetDecimal());
        var path = $"{Reimbursements}/{row.GetProperty("id").GetString()}";

        using var form = new MultipartFormDataContent { { new ByteArrayContent("proof"u8.ToArray()), "file", "proof.pdf" } };
        using var attached = await owner.PostAsync($"{path}/attachments", form);
        var proof = await attached.DataAsync(HttpStatusCode.Created);
        using var download = await owner.GetAsync($"{Base}/reimbursement-attachments/{proof.GetProperty("id").GetString()}/download");
        Assert.Equal("proof", await download.Content.ReadAsStringAsync());

        using var listed = await owner.GetAsync($"{Reimbursements}?status=submitted&member_id={seed.AdultId}");
        var listedRow = (await listed.DataAsync())[0];
        Assert.Equal("Giulia", listedRow.GetProperty("member").GetProperty("contact").GetProperty("first_name").GetString());
        Assert.Equal(1, listedRow.GetProperty("attachments").GetArrayLength());
        Assert.Equal("TI 123", listedRow.GetProperty("plate").GetString());

        var payment = new { paid_on = day, payment_method = "bank" };
        using var early = await owner.PostAsJsonAsync($"{path}/pay", payment);
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        using var noReason = await owner.PostAsJsonAsync($"{path}/decision", new { approved = false });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        using var approved = await owner.PostAsJsonAsync($"{path}/decision", new { approved = true });
        Assert.Equal("approved", (await approved.DataAsync()).GetProperty("status").GetString());
        using var twice = await owner.PostAsJsonAsync($"{path}/decision", new { approved = true });
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        using var noAccount = await owner.PostAsJsonAsync($"{path}/pay", payment);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAccount.StatusCode);

        using var saved = await owner.PutAsJsonAsync($"{Base}/settings", new { reimbursement_account_id = account });
        Assert.Equal(account, (await saved.DataAsync()).GetProperty("reimbursement_account_id").GetGuid());
        using var paid = await owner.PostAsJsonAsync($"{path}/pay", payment);
        var done = await paid.DataAsync();
        Assert.Equal("paid", done.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, done.GetProperty("journal_entry_id").ValueKind);
        using var lateForm = new MultipartFormDataContent { { new ByteArrayContent("proof"u8.ToArray()), "file", "proof.pdf" } };
        using var locked = await owner.PostAsync($"{path}/attachments", lateForm);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);

        using var report = await owner.GetAsync($"{Base}/sections/{DateTime.UtcNow.Year}/report");
        var data = await report.DataAsync();
        Assert.Equal(8.75m, data.GetProperty("sections")[0].GetProperty("costs").GetDecimal());
        Assert.Equal(8.75m, data.GetProperty("consolidated").GetProperty("costs").GetDecimal());
        Assert.Equal(0m, data.GetProperty("not_assigned").GetProperty("costs").GetDecimal());
    }

    /// <summary>The settings start from the defaults and keep what is not sent.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreValidatedAndPartiallyUpdated()
    {
        var seed = await factory.SeedAssociationAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        using var defaults = await owner.GetAsync($"{Base}/settings");
        var first = await defaults.DataAsync();
        Assert.Equal(3, first.GetProperty("fee_reminder_days").GetArrayLength());

        using var invalid = await owner.PutAsJsonAsync($"{Base}/settings", new { shift_alert_days = 100 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var unknown = await owner.PutAsJsonAsync($"{Base}/settings", new { default_revenue_account_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);

        using var created = await owner.PutAsJsonAsync($"{Base}/settings", new { card_prefix = "A-", fee_reminder_days = new[] { 10 }, lex398_since = "2026-01-01" });
        _ = await created.DataAsync();
        using var updated = await owner.PutAsJsonAsync($"{Base}/settings", new { shift_alert_days = 5 });
        var data = await updated.DataAsync();
        Assert.Equal("A-", data.GetProperty("card_prefix").GetString());
        Assert.Equal(5, data.GetProperty("shift_alert_days").GetInt32());
        Assert.Equal(10, data.GetProperty("fee_reminder_days")[0].GetInt32());
        Assert.Equal("2026-01-01", data.GetProperty("lex398_since").GetString());
    }

    /// <summary>A shift without enough volunteers asks for attention, and a volunteer can be replaced once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Shift_IsReportedAndSubstituted()
    {
        var seed = await factory.SeedAssociationAsync();
        var (assignment, substitute, inactive) = await SeedShiftAsync(seed);
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        var path = $"{Base}/shift-assignments/{assignment}";

        using var requested = await owner.PostAsJsonAsync($"{path}/substitution-request", new { });
        Assert.Equal("substitution_requested", (await requested.DataAsync()).GetProperty("status").GetString());
        using var again = await owner.PostAsJsonAsync($"{path}/substitution-request", new { });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        using var attention = await owner.GetAsync($"{Base}/shifts/attention?days=10");
        var item = (await attention.DataAsync())[0];
        Assert.Equal(1, item.GetProperty("coverage").GetProperty("missing").GetInt32());
        Assert.Equal(1, item.GetProperty("coverage").GetProperty("substitutions_requested").GetInt32());
        Assert.Equal(assignment, item.GetProperty("assignments")[0].GetProperty("id").GetGuid());

        using var tooLate = await owner.PostAsJsonAsync($"{path}/substitute", new { volunteer_id = inactive });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLate.StatusCode);
        using var nobody = await owner.PostAsJsonAsync($"{path}/substitute", new { volunteer_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nobody.StatusCode);
        using var replaced = await owner.PostAsJsonAsync($"{path}/substitute", new { volunteer_id = substitute });
        Assert.Equal("assigned", (await replaced.DataAsync()).GetProperty("status").GetString());
        using var gone = await owner.PostAsJsonAsync($"{path}/substitute", new { volunteer_id = substitute });
        Assert.Equal(HttpStatusCode.Conflict, gone.StatusCode);
        using var covered = await owner.GetAsync($"{Base}/shifts/attention?days=10");
        Assert.Equal(0, (await covered.DataAsync()).GetArrayLength());
    }

    /// <summary>A file is analysed without touching the registry and applied once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_IsPreviewedAndCommittedOnce()
    {
        var seed = await factory.SeedAssociationAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        const string Csv = "first_name;last_name;email;registry_type\nAnna;Verdi;anna@example.com;cand\nGiulia;Bianchi;giulia@example.com;\n;Senza;;unknown\n";

        using var empty = new MultipartFormDataContent { { new ByteArrayContent("first_name;last_name\n"u8.ToArray()), "file", "registry.csv" } };
        using var rejected = await owner.PostAsync(Imports, empty);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);

        using var form = new MultipartFormDataContent { { new ByteArrayContent(Encoding.UTF8.GetBytes(Csv)), "file", "registry.csv" } };
        using var uploaded = await owner.PostAsync(Imports, form);
        var preview = await uploaded.DataAsync(HttpStatusCode.Created);
        var summary = preview.GetProperty("summary");
        Assert.Equal(3, summary.GetProperty("total").GetInt32());
        Assert.Equal(1, summary.GetProperty("valid").GetInt32());
        Assert.Equal(1, summary.GetProperty("invalid").GetInt32());
        Assert.Equal(1, summary.GetProperty("duplicates").GetInt32());
        var path = $"{Imports}/{preview.GetProperty("id").GetString()}";

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var stored = await db.Set<AssociationImportBatch>().IgnoreQueryFilters().AsNoTracking().SingleAsync(b => b.TenantId == seed.World.Tenant);
            Assert.DoesNotContain("anna@example.com", stored.RowsProtected!, StringComparison.Ordinal);
        }

        using var wrong = await owner.PostAsJsonAsync($"{path}/commit", new { on_duplicate = "replace" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        using var committed = await owner.PostAsJsonAsync($"{path}/commit", new { });
        var result = await committed.DataAsync();
        Assert.Equal(1, result.GetProperty("created").GetInt32());
        Assert.Equal(2, result.GetProperty("skipped").GetInt32());
        using var shown = await owner.GetAsync(path);
        var after = await shown.DataAsync();
        Assert.Equal("committed", after.GetProperty("status").GetString());
        Assert.Equal(0, after.GetProperty("rows").GetArrayLength());
        using var twice = await owner.PostAsJsonAsync($"{path}/commit", new { });
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
    }

    private async Task<(Guid Account, Guid CostCenter)> SeedSectionAsync(AssociationsSeed seed)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var account = new LedgerAccount("6900", "Volunteer expenses", LedgerAccountTypes.Expense, NormalBalances.Debit);
        account.AssignTenant(seed.World.Tenant);
        var costCenter = new CostCenter("YOUTH", "Youth");
        costCenter.AssignTenant(seed.World.Tenant);
        var section = new AssociationSection { Code = "Y", Name = "Youth", CostCenterId = costCenter.Id };
        section.AssignTenant(seed.World.Tenant);
        var mapping = new AssociationStatementMapping { Scheme = "B", LineCode = "B-C.A.2", AccountId = account.Id };
        mapping.AssignTenant(seed.World.Tenant);
        db.AddRange(account, costCenter, section, mapping);
        _ = await db.SaveChangesAsync();
        return (account.Id, costCenter.Id);
    }

    private async Task<(Guid Assignment, Guid Substitute, Guid Inactive)> SeedShiftAsync(AssociationsSeed seed)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var first = new AssociationVolunteer { MemberId = seed.AdultId, Activity = "Bar", StartedOn = today.AddYears(-1) };
        var second = new AssociationVolunteer { MemberId = seed.MinorId, Activity = "Bar", StartedOn = today.AddYears(-1) };
        var ended = new AssociationVolunteer { MemberId = seed.MinorId, Activity = "Old", StartedOn = today.AddYears(-2), EndedOn = today.AddYears(-1) };
        var shift = new AssociationShift { Title = "Bar service", StartsAt = DateTime.UtcNow.AddDays(3), EndsAt = DateTime.UtcNow.AddDays(3).AddHours(4) };
        var assignment = new AssociationShiftAssignment { ShiftId = shift.Id, VolunteerId = first.Id };
        foreach (var entity in new Domain.Primitives.ITenantEntity[] { first, second, ended, shift, assignment })
        {
            entity.AssignTenant(seed.World.Tenant);
            _ = db.Add(entity);
        }

        _ = await db.SaveChangesAsync();
        return (assignment.Id, second.Id, ended.Id);
    }
}
