// <copyright file="DocumentTrustDisposalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The disposal of the preservation packages over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustDisposalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = DocumentTrustTestSupport.Root;
    private const string Proposals = Root + "/preservation-disposal-proposals";

    /// <summary>Closed packages are listed with the reason why they cannot be disposed of yet.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Candidates_ShowWhyAPackageWaits()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustCandidates");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var today = DocumentTrustTestSupport.Today;
        var due = await factory.SeedPackageAsync(world.Tenant, "A due", today.AddDays(-1));
        var dueToday = await factory.SeedPackageAsync(world.Tenant, "B today", today);
        var running = await factory.SeedPackageAsync(world.Tenant, "C running", today.AddYears(2));
        var held = await factory.SeedPackageAsync(world.Tenant, "D held", today.AddDays(-5));
        var released = await factory.SeedPackageAsync(world.Tenant, "E released", today.AddDays(-5));
        var proposed = await factory.SeedPackageAsync(world.Tenant, "F proposed", today.AddDays(-5));
        var rejected = await factory.SeedPackageAsync(world.Tenant, "G rejected", today.AddDays(-5));
        _ = await factory.SeedPackageAsync(world.Tenant, "H open", today.AddDays(-5), PreservationPackageStatuses.Open);
        _ = await factory.SeedPackageAsync(world.Tenant, "I disposed", today.AddDays(-5), PreservationPackageStatuses.Disposed);
        _ = await factory.SeedPackageAsync(world.Tenant, "J no date", retentionUntil: null);
        _ = await factory.SeedPackageAsync(world.Foreign, "K foreign", today.AddDays(-5));
        await factory.SeedHoldAsync(world.Tenant, held);
        await factory.SeedHoldAsync(world.Tenant, released, released: true);
        _ = await factory.SeedProposalAsync(world.Tenant, proposed, PreservationProposalStatuses.Pending, world.Owner);
        _ = await factory.SeedProposalAsync(world.Tenant, rejected, PreservationProposalStatuses.Rejected, world.Owner);
        _ = await factory.SeedItemAsync(world.Tenant, due, 1, "a.xml");

        var rows = (await (await reader.GetAtAsync(Root + "/preservation-disposal-candidates")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var eligible = (await (await reader.GetAtAsync(Root + "/preservation-disposal-candidates?only_eligible=true")).ReadJsonAsync()).Strings("name");
        var yes = (await (await reader.GetAtAsync(Root + "/preservation-disposal-candidates?only_eligible=yes")).ReadJsonAsync()).Strings("name");
        var no = (await (await reader.GetAtAsync(Root + "/preservation-disposal-candidates?only_eligible=0")).ReadJsonAsync()).Strings("name");
        using var denied = await member.GetAtAsync(Root + "/preservation-disposal-candidates");

        Assert.Equal(["D held", "E released", "F proposed", "G rejected", "A due", "B today", "C running"], rows.Select(r => r.GetProperty("name").GetString()));
        Assert.Equal(7, rows.Count);
        Assert.Equal(["A due", "B today", "E released", "G rejected"], eligible.Order(StringComparer.Ordinal));
        Assert.Equal(eligible.Order(StringComparer.Ordinal), yes.Order(StringComparer.Ordinal));
        Assert.Equal(7, no.Length);
        var byName = rows.ToDictionary(r => r.GetProperty("name").GetString()!);
        Assert.True(byName["A due"].GetProperty("eligible").GetBoolean());
        Assert.Equal(JsonValueKind.Null, byName["A due"].GetProperty("blocked_reason").ValueKind);
        Assert.Equal(due, byName["A due"].GetProperty("package_id").GetGuid());
        Assert.Equal("sales_invoice", byName["A due"].GetProperty("document_class").GetString());
        Assert.Equal(today.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), byName["A due"].GetProperty("expiry_date").GetString());
        Assert.Equal(JsonValueKind.String, byName["A due"].GetProperty("closed_at").ValueKind);
        Assert.Equal(dueToday, byName["B today"].GetProperty("package_id").GetGuid());
        Assert.Equal("retention_running", byName["C running"].GetProperty("blocked_reason").GetString());
        Assert.Equal("legal_hold", byName["D held"].GetProperty("blocked_reason").GetString());
        Assert.Equal("proposal_open", byName["F proposed"].GetProperty("blocked_reason").GetString());
        Assert.Equal(running, byName["C running"].GetProperty("package_id").GetGuid());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>A proposal needs an eligible package; each reason that blocks a package is reported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Propose_NeedsAnEligiblePackage()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustPropose");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var today = DocumentTrustTestSupport.Today;
        var due = await factory.SeedPackageAsync(world.Tenant, "Due", today.AddDays(-1));
        var running = await factory.SeedPackageAsync(world.Tenant, "Running", today.AddDays(1));
        var held = await factory.SeedPackageAsync(world.Tenant, "Held", today.AddDays(-1));
        var open = await factory.SeedPackageAsync(world.Tenant, "Open", today.AddDays(-1), PreservationPackageStatuses.Open);
        var undated = await factory.SeedPackageAsync(world.Tenant, "Undated", retentionUntil: null);
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", today.AddDays(-1));
        await factory.SeedHoldAsync(world.Tenant, held);

        using var created = await owner.PostAsJsonAsync(Proposals, new { package_id = due, note = "  Seven years are over " });
        using var twice = await owner.PostAsJsonAsync(Proposals, new { package_id = due });
        using var notOver = await owner.PostAsJsonAsync(Proposals, new { package_id = running });
        using var hold = await owner.PostAsJsonAsync(Proposals, new { package_id = held });
        using var notClosed = await owner.PostAsJsonAsync(Proposals, new { package_id = open });
        using var noDate = await owner.PostAsJsonAsync(Proposals, new { package_id = undated });
        using var missing = await owner.PostAsJsonAsync(Proposals, new { package_id = Guid.NewGuid() });
        using var other = await owner.PostAsJsonAsync(Proposals, new { package_id = foreign });
        using var readOnly = await reader.PostAsJsonAsync(Proposals, new { package_id = due });
        using var denied = await member.PostAsJsonAsync(Proposals, new { package_id = due });
        var proposal = (await created.ReadJsonAsync()).GetProperty("data");
        var codes = new[] { twice, notOver, hold, notClosed, noDate };
        var bad = new object[]
        {
            new { },
            new { package_id = Guid.Empty },
            new { package_id = "nope" },
            new { package_id = due, note = new string('n', 501) },
            new { package_id = due, note = 5 },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await owner.PostAsJsonAsync(Proposals, body);
            statuses.Add(response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("pending", proposal.GetProperty("status").GetString());
        Assert.Equal("Seven years are over", proposal.GetProperty("note").GetString());
        Assert.Equal("Due", proposal.GetProperty("package_name").GetString());
        Assert.Equal(due, proposal.GetProperty("package_id").GetGuid());
        Assert.Equal(today.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), proposal.GetProperty("expiry_date").GetString());
        Assert.Equal(world.Owner, proposal.GetProperty("proposed_by").GetGuid());
        Assert.Equal(JsonValueKind.Null, proposal.GetProperty("decided_by").ValueKind);
        Assert.All(codes, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(
            ["preservation_disposal_proposal_open", "preservation_disposal_retention_running", "preservation_disposal_legal_hold", "preservation_disposal_not_closed", "preservation_disposal_not_closed"],
            [.. await Task.WhenAll(codes.Select(async response => (await response.ReadJsonAsync()).GetProperty("code").GetString()!))]);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
    }

    /// <summary>Proposals are listed newest first, with the name of their package, and filtered by state.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Proposals_AreListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustProposalList");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var one = await factory.SeedPackageAsync(world.Tenant, "One", DocumentTrustTestSupport.Today.AddDays(-1));
        var two = await factory.SeedPackageAsync(world.Tenant, "Two", DocumentTrustTestSupport.Today.AddDays(-1));
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", DocumentTrustTestSupport.Today.AddDays(-1));
        _ = await factory.SeedProposalAsync(world.Tenant, one, PreservationProposalStatuses.Rejected, world.Owner);
        await Task.Delay(20);
        _ = await factory.SeedProposalAsync(world.Tenant, two, PreservationProposalStatuses.Pending, world.Owner);
        _ = await factory.SeedProposalAsync(world.Foreign, foreign, PreservationProposalStatuses.Pending, world.Owner);

        var all = (await (await reader.GetAtAsync(Proposals)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var pending = (await (await reader.GetAtAsync(Proposals + "?status=pending")).ReadJsonAsync()).Strings("package_name");
        var executed = (await (await reader.GetAtAsync(Proposals + "?status=executed")).ReadJsonAsync()).Strings("package_name");
        using var invalid = await reader.GetAtAsync(Proposals + "?status=done");
        using var denied = await member.GetAtAsync(Proposals);

        Assert.Equal(["Two", "One"], all.Select(p => p.GetProperty("package_name").GetString()));
        Assert.Equal(["Two"], pending);
        Assert.Empty(executed);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>Another owner or administrator approves; the proposer cannot, nobody decides twice and other roles are kept out.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approve_NeedsAnotherManager()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustApprove");
        var (_, adminEmail) = await factory.AddAdministratorAsync(world.Tenant, "approve");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var package = await factory.SeedPackageAsync(world.Tenant, "Approve me", DocumentTrustTestSupport.Today.AddDays(-1));
        using var proposed = await owner.PostAsJsonAsync(Proposals, new { package_id = package });
        var id = (await proposed.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", DocumentTrustTestSupport.Today.AddDays(-1));
        var foreignProposal = await factory.SeedProposalAsync(world.Foreign, foreign, PreservationProposalStatuses.Pending, world.Owner);

        using var self = await owner.PostAsJsonAsync($"{Proposals}/{id}/approve", new { });
        using var tooLong = await admin.PostAsJsonAsync($"{Proposals}/{id}/approve", new { note = new string('n', 501) });
        using var readOnly = await reader.PostAsJsonAsync($"{Proposals}/{id}/approve", new { });
        using var missing = await admin.PostAsJsonAsync($"{Proposals}/{Guid.NewGuid()}/approve", new { });
        using var other = await admin.PostAsJsonAsync($"{Proposals}/{foreignProposal}/approve", new { });
        using var approved = await admin.PostAsJsonAsync($"{Proposals}/{id}/approve", new { note = " Looks right " });
        using var again = await admin.PostAsJsonAsync($"{Proposals}/{id}/approve", new { });
        using var reject = await admin.PostAsJsonAsync($"{Proposals}/{id}/reject", new { });
        var decided = (await approved.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Forbidden, self.StatusCode);
        Assert.Equal("preservation_disposal_same_user", (await self.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("approved", decided.GetProperty("status").GetString());
        Assert.Equal("Looks right", decided.GetProperty("decision_note").GetString());
        Assert.Equal(JsonValueKind.String, decided.GetProperty("decided_at").ValueKind);
        Assert.NotEqual(world.Owner, decided.GetProperty("decided_by").GetGuid());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, reject.StatusCode);
    }

    /// <summary>A pending proposal is rejected by any owner or administrator, the proposer included, and is then closed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reject_ClosesTheProposal()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustReject");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var package = await factory.SeedPackageAsync(world.Tenant, "Keep me", DocumentTrustTestSupport.Today.AddDays(-1));
        using var proposed = await owner.PostAsJsonAsync(Proposals, new { package_id = package });
        var id = (await proposed.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();

        using var denied = await reader.PostAsJsonAsync($"{Proposals}/{id}/reject", new { });
        using var tooLong = await owner.PostAsJsonAsync($"{Proposals}/{id}/reject", new { note = new string('n', 501) });
        using var missing = await owner.PostAsJsonAsync($"{Proposals}/{Guid.NewGuid()}/reject", new { });
        using var rejected = await owner.PostAsJsonAsync($"{Proposals}/{id}/reject", new { note = "Still needed" });
        using var again = await owner.PostAsJsonAsync($"{Proposals}/{id}/reject", new { });
        using var execute = await owner.PostAsync(new Uri($"{Proposals}/{id}/execute", UriKind.Relative), content: null);
        using var proposedAgain = await owner.PostAsJsonAsync(Proposals, new { package_id = package });
        var decided = (await rejected.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("rejected", decided.GetProperty("status").GetString());
        Assert.Equal("Still needed", decided.GetProperty("decision_note").GetString());
        Assert.Equal(world.Owner, decided.GetProperty("decided_by").GetGuid());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, execute.StatusCode);
        Assert.Equal("preservation_proposal_not_approved", (await execute.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, proposedAgain.StatusCode);
    }

    /// <summary>Executing a disposal keeps the manifest, removes the items, destroys the files and marks the package.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Execute_DestroysTheFilesAndKeepsTheManifest()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustExecute");
        var (adminId, adminEmail) = await factory.AddAdministratorAsync(world.Tenant, "execute");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var package = await factory.SeedPackageAsync(world.Tenant, "Invoices 2019", DocumentTrustTestSupport.Today.AddDays(-1));
        var path1 = await factory.StoreVaultFileAsync(world.Tenant, "<invoice>1</invoice>");
        var path2 = await factory.StoreVaultFileAsync(world.Tenant, "<invoice>22</invoice>");
        _ = await factory.SeedItemAsync(world.Tenant, package, 2, "second.xml", i => i.StoragePath = path2);
        _ = await factory.SeedItemAsync(world.Tenant, package, 1, "first.xml", i => i.StoragePath = path1);
        using var proposed = await owner.PostAsJsonAsync(Proposals, new { package_id = package });
        var id = (await proposed.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
        using var early = await admin.PostAsync(new Uri($"{Proposals}/{id}/execute", UriKind.Relative), content: null);
        using var approved = await admin.PostAsJsonAsync($"{Proposals}/{id}/approve", new { });

        using var readOnly = await reader.PostAsync(new Uri($"{Proposals}/{id}/execute", UriKind.Relative), content: null);
        using var missing = await admin.PostAsync(new Uri($"{Proposals}/{Guid.NewGuid()}/execute", UriKind.Relative), content: null);
        using var executed = await admin.PostAsync(new Uri($"{Proposals}/{id}/execute", UriKind.Relative), content: null);
        using var again = await admin.PostAsync(new Uri($"{Proposals}/{id}/execute", UriKind.Relative), content: null);
        var disposal = (await executed.ReadJsonAsync()).GetProperty("data");
        var listed = (await (await reader.GetAtAsync(Root + "/preservation-disposals")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var stored = await factory.StoredPackageAsync(package);
        var items = await factory.StoredItemsAsync(package);
        var done = (await (await reader.GetAtAsync(Proposals + "?status=executed")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal("preservation_proposal_not_approved", (await early.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, executed.StatusCode);
        Assert.Equal(package, disposal.GetProperty("package_id").GetGuid());
        Assert.Equal(id, disposal.GetProperty("proposal_id").GetGuid());
        Assert.Equal("Invoices 2019", disposal.GetProperty("package_name").GetString());
        Assert.Equal("sales_invoice", disposal.GetProperty("document_class").GetString());
        Assert.Equal(2, disposal.GetProperty("items_count").GetInt32());
        Assert.Equal(203, disposal.GetProperty("total_bytes").GetInt64());
        Assert.Equal(64, disposal.GetProperty("manifest_sha256").GetString()!.Length);
        Assert.Equal(["first.xml", "second.xml"], disposal.GetProperty("files").EnumerateArray().Select(f => f.GetProperty("file_name").GetString()));
        Assert.Equal([1, 2], disposal.GetProperty("files").EnumerateArray().Select(f => f.GetProperty("sequence").GetInt32()));
        Assert.Equal(world.Owner, disposal.GetProperty("proposed_by").GetGuid());
        Assert.Equal(adminId, disposal.GetProperty("approved_by").GetGuid());
        Assert.Equal(adminId, disposal.GetProperty("executed_by").GetGuid());
        Assert.Equal(DocumentTrustTestSupport.Today.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), disposal.GetProperty("retention_until").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Single(listed);
        Assert.Equal(disposal.GetProperty("id").GetGuid(), listed[0].GetProperty("id").GetGuid());
        Assert.Equal(PreservationPackageStatuses.Disposed, stored.Status);
        Assert.All(items, i => Assert.True(i.IsDeleted));
        Assert.False(await factory.VaultFileExistsAsync(world.Tenant, path1));
        Assert.False(await factory.VaultFileExistsAsync(world.Tenant, path2));
        Assert.Equal("executed", Assert.Single(done).GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, done[0].GetProperty("executed_at").ValueKind);
        Assert.Equal(adminId, done[0].GetProperty("executed_by").GetGuid());
    }

    /// <summary>A legal hold placed after the approval stops the execution, and the retention is checked again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Execute_ChecksThePackageAgain()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustExecuteHold");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var held = await factory.SeedPackageAsync(world.Tenant, "Held later", DocumentTrustTestSupport.Today.AddDays(-1));
        var extended = await factory.SeedPackageAsync(world.Tenant, "Extended", DocumentTrustTestSupport.Today.AddDays(-1));
        var reopened = await factory.SeedPackageAsync(world.Tenant, "Reopened", DocumentTrustTestSupport.Today.AddDays(-1));
        var heldProposal = await factory.SeedProposalAsync(world.Tenant, held, PreservationProposalStatuses.Approved, world.Owner);
        var extendedProposal = await factory.SeedProposalAsync(world.Tenant, extended, PreservationProposalStatuses.Approved, world.Owner);
        var reopenedProposal = await factory.SeedProposalAsync(world.Tenant, reopened, PreservationProposalStatuses.Approved, world.Owner);
        await factory.SeedHoldAsync(world.Tenant, held);
        await factory.ChangePackageAsync(extended, p => p.RetentionUntil = DocumentTrustTestSupport.Today.AddYears(1));
        await factory.ChangePackageAsync(reopened, p => p.Status = PreservationPackageStatuses.Open);

        using var onHold = await owner.PostAsync(new Uri($"{Proposals}/{heldProposal}/execute", UriKind.Relative), content: null);
        using var notOver = await owner.PostAsync(new Uri($"{Proposals}/{extendedProposal}/execute", UriKind.Relative), content: null);
        using var notClosed = await owner.PostAsync(new Uri($"{Proposals}/{reopenedProposal}/execute", UriKind.Relative), content: null);
        await factory.ReleaseHoldsAsync(held);
        using var released = await owner.PostAsync(new Uri($"{Proposals}/{heldProposal}/execute", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, onHold.StatusCode);
        Assert.Equal("preservation_disposal_legal_hold", (await onHold.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("preservation_disposal_retention_running", (await notOver.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("preservation_disposal_not_closed", (await notClosed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.Equal(0, (await released.ReadJsonAsync()).GetProperty("data").GetProperty("items_count").GetInt32());
    }

    /// <summary>A disposed package stays in the preservation chain of the document manager, whose source is now the archive.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ClosedPackages_AreAnchoredInTheChain()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustChain");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var closed = await factory.SeedPackageAsync(world.Tenant, "Closed", DocumentTrustTestSupport.Today.AddYears(1));
        var disposed = await factory.SeedPackageAsync(world.Tenant, "Disposed", DocumentTrustTestSupport.Today.AddYears(1), PreservationPackageStatuses.Disposed);
        _ = await factory.SeedPackageAsync(world.Tenant, "Open", retentionUntil: null, PreservationPackageStatuses.Open);
        _ = await factory.SeedPackageAsync(world.Foreign, "Foreign", DocumentTrustTestSupport.Today);

        var before = (await (await owner.GetAtAsync(DmsTestSupport.Root + "/preservation-chain/status")).ReadJsonAsync()).GetProperty("data");
        using var anchor = await owner.PostAsJsonAsync(DmsTestSupport.Root + "/preservation-chain/anchor", new { });
        var links = (await anchor.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(l => l.GetProperty("package_id").GetGuid()).Order().ToList();
        var verify = (await (await owner.GetAtAsync(DmsTestSupport.Root + "/preservation-chain/verify")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(2, before.GetProperty("pending_packages").GetInt32());
        Assert.Equal<Guid>([.. new[] { closed, disposed }.Order()], links);
        Assert.True(verify.GetProperty("valid").GetBoolean());
        Assert.Equal(2, verify.GetProperty("links_checked").GetInt32());
    }
}
