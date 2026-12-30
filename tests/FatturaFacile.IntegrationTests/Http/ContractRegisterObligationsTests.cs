// <copyright file="ContractRegisterObligationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The obligations and milestones of the contract register: the lists, the creation, the change, the deletion, the completion and
/// the waiver, the legacy filters, the validation, the access and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ContractRegisterObligationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Register = "/api/v1/contract-register";

    [Fact]
    public async Task Create_StoresAnObligationWithTheDefaults_AndListsItForTheContract()
    {
        var (world, contract) = await SeedContractAsync("RgCreate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/obligations", new { type = "obligation", title = "Deliver the audit report", due_date = Day(10) });
        using var milestone = await client.PostAsJsonAsync(
            $"{Register}/supplier/{contract}/obligations",
            new { type = "milestone", title = "First payment", due_date = Day(3), description = "Half upfront", responsible_party = "counterparty", owner_user_id = world.Owner, amount = 1500.5m, currency = "CHF", remind_days_before = 14 });
        using var listed = await client.GetAtAsync($"{Register}/supplier/{contract}/obligations");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var item = await created.ReportDataAsync();
        Assert.Equal(("supplier", contract.ToString(), "obligation", "own", "open", 7, false), (item.GetProperty("contract_kind").GetString(), item.GetProperty("contract_id").GetString(), item.GetProperty("type").GetString(), item.GetProperty("responsible_party").GetString(), item.GetProperty("status").GetString(), item.GetProperty("remind_days_before").GetInt32(), item.GetProperty("is_overdue").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, item.GetProperty("amount").ValueKind);
        var second = await milestone.ReportDataAsync();
        Assert.Equal(("milestone", "counterparty", "CHF", 14, world.Owner.ToString()), (second.GetProperty("type").GetString(), second.GetProperty("responsible_party").GetString(), second.GetProperty("currency").GetString(), second.GetProperty("remind_days_before").GetInt32(), second.GetProperty("owner_user_id").GetString()));
        Assert.Equal(1500.5m, second.GetProperty("amount").GetDecimal());
        var titles = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => row.GetProperty("title").GetString()!).ToArray();
        Assert.Equal(["First payment", "Deliver the audit report"], titles);
    }

    [Fact]
    public async Task Create_ValidatesTheForm()
    {
        var (world, contract) = await SeedContractAsync("RgValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var url = $"{Register}/supplier/{contract}/obligations";

        using var empty = await client.PostAsJsonAsync(url, new { });
        using var badKind = await client.PostAsJsonAsync(url, new { type = "task", title = "x", due_date = Day(1), responsible_party = "nobody" });
        using var badDate = await client.PostAsJsonAsync(url, new { type = "obligation", title = "x", due_date = "tomorrow" });
        using var amountOnly = await client.PostAsJsonAsync(url, new { type = "milestone", title = "x", due_date = Day(1), amount = 10 });
        using var currencyOnly = await client.PostAsJsonAsync(url, new { type = "milestone", title = "x", due_date = Day(1), currency = "EUR" });
        using var badCurrency = await client.PostAsJsonAsync(url, new { type = "milestone", title = "x", due_date = Day(1), amount = 10, currency = "EU" });
        using var negative = await client.PostAsJsonAsync(url, new { type = "milestone", title = "x", due_date = Day(1), amount = -1, currency = "EUR" });
        using var decimals = await client.PostAsJsonAsync(url, new { type = "milestone", title = "x", due_date = Day(1), amount = 1.234m, currency = "EUR" });
        using var longText = await client.PostAsJsonAsync(url, new { type = "obligation", title = new string('t', 256), due_date = Day(1), description = new string('d', 5001), remind_days_before = 366 });
        using var wrongTypes = await client.PostAsJsonAsync(url, new { type = "obligation", title = 5, due_date = Day(1), remind_days_before = "soon", owner_user_id = "not-a-uuid" });
        using var stranger = await client.PostAsJsonAsync(url, new { type = "obligation", title = "x", due_date = Day(1), owner_user_id = Guid.NewGuid() });
        using var negativeDays = await client.PostAsJsonAsync(url, new { type = "obligation", title = "x", due_date = Day(1), remind_days_before = -1 });

        (await empty.ReadJsonAsync()).AssertErrors("title", "type", "due_date");
        (await badKind.ReadJsonAsync()).AssertErrors("type", "responsible_party");
        (await badDate.ReadJsonAsync()).AssertErrors("due_date");
        (await amountOnly.ReadJsonAsync()).AssertErrors("currency");
        (await currencyOnly.ReadJsonAsync()).AssertErrors("amount");
        (await badCurrency.ReadJsonAsync()).AssertErrors("currency");
        (await negative.ReadJsonAsync()).AssertErrors("amount");
        (await decimals.ReadJsonAsync()).AssertErrors("amount");
        (await longText.ReadJsonAsync()).AssertErrors("title", "description", "remind_days_before");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("title", "remind_days_before", "owner_user_id");
        (await stranger.ReadJsonAsync()).AssertErrors("owner_user_id");
        (await negativeDays.ReadJsonAsync()).AssertErrors("remind_days_before");
    }

    [Fact]
    public async Task Create_RefusesUnknownContracts_CustomerContracts_AndContractsThatEnded()
    {
        var (world, contract) = await SeedContractAsync("RgContracts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { type = "obligation", title = "x", due_date = Day(1) };

        using var unknown = await client.PostAsJsonAsync($"{Register}/supplier/{Guid.NewGuid()}/obligations", body);
        using var customer = await client.PostAsJsonAsync($"{Register}/customer/{Guid.NewGuid()}/obligations", body);
        using var customerList = await client.GetAtAsync($"{Register}/customer/{Guid.NewGuid()}/obligations");
        using var unknownList = await client.GetAtAsync($"{Register}/supplier/{Guid.NewGuid()}/obligations");
        using var badKind = await client.GetAtAsync($"{Register}/prospect/{contract}/obligations");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<SupplierContract>().IgnoreQueryFilters().SingleAsync(c => c.Id == contract);
            row.ChangeStatus(SupplierContractStatuses.Terminated);
            return await ctx.SaveChangesAsync();
        });
        using var ended = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/obligations", body);
        using var stillListed = await client.GetAtAsync($"{Register}/supplier/{contract}/obligations");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customerList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, badKind.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, ended.StatusCode);
        Assert.Equal("contract_register_contract_ended", (await ended.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, stillListed.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesAnOpenItem_KeepsWhatIsNotSent_AndArmsTheReminderAgain()
    {
        var (world, contract) = await SeedContractAsync("RgUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var item = await CreateAsync(client, contract, new { type = "milestone", title = "Pay", due_date = Day(20), description = "Keep me", responsible_party = "counterparty", amount = 10m, currency = "EUR", remind_days_before = 5 });
        var raisedAt = DateTime.UtcNow.AddDays(-1);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<ContractObligation>().IgnoreQueryFilters().SingleAsync(o => o.Id == Guid.Parse(item.Id()));
            ctx.Entry(row).Property(o => o.RemindedAt).CurrentValue = raisedAt;
            return await ctx.SaveChangesAsync();
        });

        using var sameDay = await client.PutAsJsonAsync($"{Register}/obligations/{item.Id()}", new { type = "milestone", title = "Pay it", due_date = Day(20) });
        var afterSameDay = await ReminderAsync(item.Id());
        using var moved = await client.PutAsJsonAsync($"{Register}/obligations/{item.Id()}", new { type = "obligation", title = "Pay it", due_date = Day(25), description = (string?)null, amount = (decimal?)null, currency = (string?)null, owner_user_id = world.Owner, remind_days_before = 10 });
        var afterMoved = await ReminderAsync(item.Id());

        var first = await sameDay.ReportDataAsync();
        Assert.Equal(("Pay it", "Keep me", "counterparty", 5), (first.GetProperty("title").GetString(), first.GetProperty("description").GetString(), first.GetProperty("responsible_party").GetString(), first.GetProperty("remind_days_before").GetInt32()));
        Assert.Equal(10m, first.GetProperty("amount").GetDecimal());
        Assert.NotNull(afterSameDay);
        var second = await moved.ReportDataAsync();
        Assert.Equal(("obligation", 10, "counterparty", world.Owner.ToString()), (second.GetProperty("type").GetString(), second.GetProperty("remind_days_before").GetInt32(), second.GetProperty("responsible_party").GetString(), second.GetProperty("owner_user_id").GetString()));
        Assert.Equal(JsonValueKind.Null, second.GetProperty("description").ValueKind);
        Assert.Equal(JsonValueKind.Null, second.GetProperty("amount").ValueKind);
        Assert.Null(afterMoved);
    }

    [Fact]
    public async Task Update_ValidatesTheForm_AndRefusesUnknownForeignAndClosedItems()
    {
        var (world, contract) = await SeedContractAsync("RgUpdateGuard");
        var other = await factory.SeedInvoicingWorldAsync("RgUpdateGuardOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var open = await CreateAsync(client, contract, new { type = "obligation", title = "Open", due_date = Day(5) });
        var closed = await CreateAsync(client, contract, new { type = "obligation", title = "Closed", due_date = Day(5) });
        using var done = await client.PostAsJsonAsync($"{Register}/obligations/{closed.Id()}/complete", new { });
        var form = new { type = "obligation", title = "New", due_date = Day(6) };

        using var invalid = await client.PutAsJsonAsync($"{Register}/obligations/{open.Id()}", new { });
        using var notFound = await client.PutAsJsonAsync($"{Register}/obligations/{Guid.NewGuid()}", form);
        using var foreignUpdate = await foreign.PutAsJsonAsync($"{Register}/obligations/{open.Id()}", form);
        using var locked = await client.PutAsJsonAsync($"{Register}/obligations/{closed.Id()}", form);

        (await invalid.ReadJsonAsync()).AssertErrors("title", "type", "due_date");
        Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal("contract_register_obligation_locked", (await locked.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Complete_AndWaive_CloseAnOpenItemOnce_AndKeepItOnRecord()
    {
        var (world, contract) = await SeedContractAsync("RgClose");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await CreateAsync(client, contract, new { type = "obligation", title = "A", due_date = Day(5) });
        var second = await CreateAsync(client, contract, new { type = "obligation", title = "B", due_date = Day(5) });
        var third = await CreateAsync(client, contract, new { type = "obligation", title = "C", due_date = Day(5) });

        using var completed = await client.PostAsJsonAsync($"{Register}/obligations/{first.Id()}/complete", new { note = "Delivered by mail" });
        using var completedAgain = await client.PostAsJsonAsync($"{Register}/obligations/{first.Id()}/complete", new { });
        using var waivedAfter = await client.PostAsJsonAsync($"{Register}/obligations/{first.Id()}/waive", new { });
        using var waived = await client.PostAsJsonAsync($"{Register}/obligations/{second.Id()}/waive", new { note = "No longer needed" });
        using var noBody = await client.PostAsync(new Uri($"{Register}/obligations/{third.Id()}/complete", UriKind.Relative), content: null);
        using var longNote = await client.PostAsJsonAsync($"{Register}/obligations/{Guid.NewGuid()}/waive", new { note = new string('n', 1001) });
        using var unknown = await client.PostAsJsonAsync($"{Register}/obligations/{Guid.NewGuid()}/complete", new { });
        using var unknownWaive = await client.PostAsJsonAsync($"{Register}/obligations/{Guid.NewGuid()}/waive", new { });
        using var listed = await client.GetAtAsync($"{Register}/supplier/{contract}/obligations");

        var done = await completed.ReportDataAsync();
        Assert.Equal(("completed", "Delivered by mail"), (done.GetProperty("status").GetString(), done.GetProperty("completion_note").GetString()));
        Assert.NotEqual(JsonValueKind.Null, done.GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, completedAgain.StatusCode);
        Assert.Equal("contract_register_obligation_already", (await completedAgain.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, waivedAfter.StatusCode);
        var gone = await waived.ReportDataAsync();
        Assert.Equal(("waived", "No longer needed"), (gone.GetProperty("status").GetString(), gone.GetProperty("completion_note").GetString()));
        Assert.Equal("completed", (await noBody.ReportDataAsync()).GetProperty("status").GetString());
        (await longNote.ReadJsonAsync()).AssertErrors("note");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownWaive.StatusCode);
        Assert.Equal(3, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Delete_RemovesAnOpenItem_ButAClosedOneStaysOnRecord()
    {
        var (world, contract) = await SeedContractAsync("RgDelete");
        var other = await factory.SeedInvoicingWorldAsync("RgDeleteOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var open = await CreateAsync(client, contract, new { type = "obligation", title = "Mistake", due_date = Day(5) });
        var closed = await CreateAsync(client, contract, new { type = "obligation", title = "Real", due_date = Day(5) });
        using var waive = await client.PostAsJsonAsync($"{Register}/obligations/{closed.Id()}/waive", new { });

        using var foreignDelete = await foreign.DeleteAtAsync($"{Register}/obligations/{open.Id()}");
        using var removed = await client.DeleteAtAsync($"{Register}/obligations/{open.Id()}");
        using var again = await client.DeleteAtAsync($"{Register}/obligations/{open.Id()}");
        using var refused = await client.DeleteAtAsync($"{Register}/obligations/{closed.Id()}");
        using var listed = await client.GetAtAsync($"{Register}/supplier/{contract}/obligations");

        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal("contract_register_obligation_closed", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
        string[] remaining = [.. (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => row.GetProperty("title").GetString()!)];
        Assert.Equal(["Real"], remaining);
    }

    [Fact]
    public async Task Index_ListsEveryContractSoonestFirst_AndTheLegacyFiltersNarrowIt()
    {
        var (world, contract) = await SeedContractAsync("RgIndex");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "RgIndex-SUP2");
        var second = await factory.AddContractAsync(world.Tenant, supplier, "RgIndex-2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await CreateAsync(client, contract, new { type = "obligation", title = "Late", due_date = "2020-01-15", owner_user_id = world.Owner });
        _ = await CreateAsync(client, contract, new { type = "milestone", title = "Soon", due_date = Day(4) });
        var far = await CreateAsync(client, second, new { type = "obligation", title = "Far", due_date = Day(90) });
        using var done = await client.PostAsJsonAsync($"{Register}/obligations/{far.Id()}/complete", new { });

        var everything = await TitlesAsync(client, string.Empty);
        var byContract = await TitlesAsync(client, $"?contract_id={second}");
        var byKind = await TitlesAsync(client, "?contract_kind=supplier&per_page=2&page=1");
        var byType = await TitlesAsync(client, "?type=milestone");
        var byStatus = await TitlesAsync(client, "?status=completed");
        var byOwner = await TitlesAsync(client, $"?owner_user_id={world.Owner}");
        var overdue = await TitlesAsync(client, "?overdue=true");
        var notOverdue = await TitlesAsync(client, "?overdue=0");
        var dueSoon = await TitlesAsync(client, "?due_within_days=10");
        var windowZero = await TitlesAsync(client, "?due_within_days=0");
        using var customers = await client.GetAtAsync($"{Register}/obligations?contract_kind=customer");

        Assert.Equal(["Late", "Soon", "Far"], everything);
        Assert.Equal(["Far"], byContract);
        Assert.Equal(["Late", "Soon"], byKind);
        Assert.Equal(["Soon"], byType);
        Assert.Equal(["Far"], byStatus);
        Assert.Equal(["Late"], byOwner);
        Assert.Equal(["Late"], overdue);
        Assert.Equal(["Late", "Soon", "Far"], notOverdue);
        Assert.Equal(["Soon"], dueSoon);
        Assert.Equal(["Late", "Soon", "Far"], windowZero);
        Assert.Empty((await customers.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.True(await TitleOverdueAsync(client, "Late"));
    }

    [Fact]
    public async Task Index_RefusesWrongFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("RgIndexInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var kind = await client.GetAtAsync($"{Register}/obligations?contract_kind=prospect&type=task&status=late");
        using var ids = await client.GetAtAsync($"{Register}/obligations?contract_id=1&owner_user_id=x");
        using var days = await client.GetAtAsync($"{Register}/obligations?due_within_days=many");
        using var tooMany = await client.GetAtAsync($"{Register}/obligations?due_within_days=3651");
        using var negative = await client.GetAtAsync($"{Register}/obligations?due_within_days=-2");
        using var flag = await client.GetAtAsync($"{Register}/obligations?overdue=maybe");

        (await kind.ReadJsonAsync()).AssertErrors("contract_kind", "type", "status");
        (await ids.ReadJsonAsync()).AssertErrors("contract_id", "owner_user_id");
        (await days.ReadJsonAsync()).AssertErrors("due_within_days");
        (await tooMany.ReadJsonAsync()).AssertErrors("due_within_days");
        (await negative.ReadJsonAsync()).AssertErrors("due_within_days");
        (await flag.ReadJsonAsync()).AssertErrors("overdue");
    }

    [Fact]
    public async Task Obligations_AreIsolatedBetweenCompanies()
    {
        var (world, contract) = await SeedContractAsync("RgIsolation");
        var (other, otherContract) = await SeedContractAsync("RgIsolationOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var mine = await CreateAsync(client, contract, new { type = "obligation", title = "Mine", due_date = Day(5) });
        _ = await CreateAsync(foreign, otherContract, new { type = "obligation", title = "Theirs", due_date = Day(5) });

        using var crossContract = await foreign.GetAtAsync($"{Register}/supplier/{contract}/obligations");
        using var crossCreate = await foreign.PostAsJsonAsync($"{Register}/supplier/{contract}/obligations", new { type = "obligation", title = "x", due_date = Day(1) });
        using var crossComplete = await foreign.PostAsJsonAsync($"{Register}/obligations/{mine.Id()}/complete", new { });
        var seen = await TitlesAsync(foreign, string.Empty);

        Assert.Equal(HttpStatusCode.NotFound, crossContract.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossCreate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossComplete.StatusCode);
        Assert.Equal(["Theirs"], seen);
    }

    [Fact]
    public async Task Obligations_NeedAccessToTheContractsModule()
    {
        var (world, contract) = await SeedContractAsync("RgAccess");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "RgMember", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        // Only the contract managers see the register: the grant opens it for reading without opening any write
        var (_, readerEmail) = await factory.AddMemberAsync(world.Tenant, "RgReader", TenantRoles.Member, "contracts.read");
        using var reader = await factory.CreateBearerClientAsync(readerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var item = await CreateAsync(owner, contract, new { type = "obligation", title = "Guarded", due_date = Day(5) });
        var form = new { type = "obligation", title = "x", due_date = Day(1) };
        var id = item.Id();

        using var memberList = await member.GetAtAsync($"{Register}/obligations");
        using var memberContract = await member.GetAtAsync($"{Register}/supplier/{contract}/obligations");
        using var readerList = await reader.GetAtAsync($"{Register}/obligations");
        using var readerContract = await reader.GetAtAsync($"{Register}/supplier/{contract}/obligations");
        using var readerCreate = await reader.PostAsJsonAsync($"{Register}/supplier/{contract}/obligations", form);
        using var readerUpdate = await reader.PutAsJsonAsync($"{Register}/obligations/{id}", form);
        using var readerDelete = await reader.DeleteAtAsync($"{Register}/obligations/{id}");
        using var readerComplete = await reader.PostAsJsonAsync($"{Register}/obligations/{id}/complete", new { });
        using var readerWaive = await reader.PostAsJsonAsync($"{Register}/obligations/{id}/waive", new { });
        using var anonymousList = await anonymous.GetAtAsync($"{Register}/obligations");

        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberContract.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerContract.StatusCode);
        Assert.All(new[] { readerCreate, readerUpdate, readerDelete, readerComplete, readerWaive }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_StoresTheItemOnce()
    {
        var (world, contract) = await SeedContractAsync("RgIdempotent");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "rg-" + Guid.NewGuid().ToString("N");
        var body = new { type = "obligation", title = "Once", due_date = Day(5) };

        using var first = await client.PostIdempotentAsync($"{Register}/supplier/{contract}/obligations", body, key);
        using var replay = await client.PostIdempotentAsync($"{Register}/supplier/{contract}/obligations", body, key);
        using var listed = await client.GetAtAsync($"{Register}/supplier/{contract}/obligations");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    private static string Day(int offset) => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(offset)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<JsonElement> CreateAsync(HttpClient client, Guid contract, object body)
    {
        using var response = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/obligations", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.ReportDataAsync();
    }

    private static async Task<string[]> TitlesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync($"{Register}/obligations{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => row.GetProperty("title").GetString()!)];
    }

    private static async Task<bool> TitleOverdueAsync(HttpClient client, string title)
    {
        using var response = await client.GetAtAsync($"{Register}/obligations");
        return (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(row => string.Equals(row.GetProperty("title").GetString(), title, StringComparison.Ordinal)).GetProperty("is_overdue").GetBoolean();
    }

    private async Task<DateTime?> ReminderAsync(string id) =>
        await factory.InGlobalScopeAsync(async ctx =>
            (await ctx.Set<ContractObligation>().IgnoreQueryFilters().AsNoTracking().SingleAsync(o => o.Id == Guid.Parse(id))).RemindedAt);

    private async Task<(CatalogWorld World, Guid Contract)> SeedContractAsync(string name)
    {
        var world = await factory.SeedInvoicingWorldAsync(name);
        var supplier = await factory.AddSupplierAsync(world.Tenant, name + "-SUP");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, name + "-1");
        return (world, contract);
    }
}
