// <copyright file="AgentCommissionsAgentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsAgentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Agents = AgentCommissionsTestSupport.Root + "/agents";

    private const string Available = AgentCommissionsTestSupport.Root + "/representatives/available";

    [Fact]
    public async Task AnAgentIsCreatedShownListedChangedAndDeleted()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("AgentFlow");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var created = await sales.PostAsJsonAsync(Agents, new
        {
            sales_representative_id = world.Anna,
            agent_type = "direct",
            fiscal_regime = "enasarco",
            enasarco_mandate = "single",
            default_rate = 5.5,
            contract_start = "2026-01-01",
            contract_end = "2026-12-31",
            notes = "first",
        });
        var agent = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Agents}/{agent.Id()}";
        var shown = (await (await reader.GetAtAsync(path)).ReadJsonAsync()).GetProperty("data");
        var listed = await (await reader.GetAtAsync(Agents)).ReadJsonAsync();
        var direct = await (await reader.GetAtAsync(Agents + "?agent_type=direct&is_active=true")).ReadJsonAsync();
        var subs = await (await reader.GetAtAsync(Agents + "?agent_type=sub_agent")).ReadJsonAsync();
        var inactive = await (await reader.GetAtAsync(Agents + "?is_active=false")).ReadJsonAsync();
        using var updated = await sales.PutAsJsonAsync(path, new { default_rate = 6, is_active = false, tax_code = "TC1", notes = (string?)null });
        var changed = (await updated.ReadJsonAsync()).GetProperty("data");
        var nowInactive = await (await reader.GetAtAsync(Agents + "?is_active=false")).ReadJsonAsync();
        var nowActive = await (await reader.GetAtAsync(Agents + "?is_active=true")).ReadJsonAsync();
        using var deleted = await sales.DeleteAtAsync(path);
        using var deletedAgain = await sales.DeleteAtAsync(path);
        using var gone = await sales.GetAtAsync(path);
        var availableAgain = await (await sales.GetAtAsync(Available)).ReadJsonAsync();
        using var recreated = await sales.PostAsJsonAsync(Agents, new { sales_representative_id = world.Anna, agent_type = "multi_mandate", fiscal_regime = "none" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Anna", agent.GetProperty("representative").GetProperty("name").GetString());
        Assert.Equal("7.50", agent.GetProperty("representative").GetProperty("default_commission_rate").GetString());
        Assert.Equal("5.5000", agent.GetProperty("default_rate").GetString());
        Assert.Equal("invoiced", agent.GetProperty("accrual_basis").GetString());
        Assert.Equal("invoice", agent.GetProperty("settlement_channel").GetString());
        Assert.True(agent.GetProperty("vat_applies").GetBoolean());
        Assert.Equal("2026-01-01", agent.GetProperty("contract_start").GetString());
        Assert.Equal(agent.Id(), shown.Id());
        Assert.Equal([agent.Id()], listed.Ids());
        Assert.Equal([agent.Id()], direct.Ids());
        Assert.Empty(subs.Ids());
        Assert.Empty(inactive.Ids());
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("6.0000", changed.GetProperty("default_rate").GetString());
        Assert.False(changed.GetProperty("is_active").GetBoolean());
        Assert.Equal("TC1", changed.GetProperty("tax_code").GetString());
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("notes").ValueKind);
        Assert.Equal("direct", changed.GetProperty("agent_type").GetString());
        Assert.Equal([agent.Id()], nowInactive.Ids());
        Assert.Empty(nowActive.Ids());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("agent_commissions_agent_not_found", await deletedAgain.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Contains("Anna", availableAgain.Strings("name"));
        Assert.Equal(HttpStatusCode.Created, recreated.StatusCode);
    }

    [Fact]
    public async Task OnlyTheRepresentativesWithoutAProfileAreAvailable_ByName()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("Available");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        _ = await sales.CreateAgentAsync(world.Bruno);

        var available = await (await sales.GetAtAsync(Available)).ReadJsonAsync();

        Assert.Equal(["Anna", "Carla"], available.Strings("name"));
        Assert.Equal(["R-", "R-"], available.Strings("rep_code").Select(code => code[..2]));
        Assert.Equal("3.00", available.GetProperty("data")[1].GetProperty("default_commission_rate").GetString());
    }

    [Fact]
    public async Task ASubAgentNeedsAParentThatIsNotASubAgent()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("AgentParent");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var parent = await sales.CreateAgentAsync(world.Anna);
        var split = new (string, object?)[] { ("parent_agent_profile_id", parent.Id()), ("parent_split_mode", "additional_rate"), ("parent_split_value", 2) };

        var child = await sales.CreateAgentAsync(world.Bruno, [("agent_type", "sub_agent"), .. split]);
        using var notSub = await sales.PostAsJsonAsync(Agents, new
        {
            sales_representative_id = world.Carla,
            agent_type = "direct",
            fiscal_regime = "none",
            parent_agent_profile_id = parent.Id(),
            parent_split_mode = "additional_rate",
            parent_split_value = 2,
        });
        using var grandchild = await sales.PostAsJsonAsync(Agents, new
        {
            sales_representative_id = world.Carla,
            agent_type = "sub_agent",
            fiscal_regime = "none",
            parent_agent_profile_id = child.Id(),
            parent_split_mode = "additional_rate",
            parent_split_value = 2,
        });
        using var unknownParent = await sales.PostAsJsonAsync(Agents, new
        {
            sales_representative_id = world.Carla,
            agent_type = "sub_agent",
            fiscal_regime = "none",
            parent_agent_profile_id = Guid.CreateVersion7(),
            parent_split_mode = "additional_rate",
            parent_split_value = 2,
        });
        using var parentBecomesSub = await sales.PutAsJsonAsync($"{Agents}/{parent.Id()}", new { agent_type = "sub_agent", parent_agent_profile_id = child.Id(), parent_split_mode = "additional_rate", parent_split_value = 1 });
        using var childBecomesDirect = await sales.PutAsJsonAsync($"{Agents}/{child.Id()}", new { agent_type = "direct" });
        using var itself = await sales.PutAsJsonAsync($"{Agents}/{parent.Id()}", new { agent_type = "sub_agent", parent_agent_profile_id = parent.Id(), parent_split_mode = "additional_rate", parent_split_value = 1 });
        var shown = (await (await sales.GetAtAsync($"{Agents}/{child.Id()}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal("Anna", child.GetProperty("parent_name").GetString());
        Assert.Equal("2.0000", child.GetProperty("parent_split_value").GetString());
        Assert.Equal("additional_rate", shown.GetProperty("parent_split_mode").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notSub.StatusCode);
        Assert.Equal("invalid_parent", await notSub.ProblemCodeAsync());
        Assert.Equal("invalid_parent", await grandchild.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownParent.StatusCode);
        Assert.True((await unknownParent.ReadJsonAsync()).HasError("parent_agent_profile_id"));
        Assert.Equal("invalid_parent", await parentBecomesSub.ProblemCodeAsync());
        Assert.Equal("invalid_parent", await childBecomesDirect.ProblemCodeAsync());
        Assert.Equal("invalid_parent", await itself.ProblemCodeAsync());
    }

    [Fact]
    public async Task ARepresentativeHasOneProfile_AndOnlyOfTheOwnCompany()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("AgentUnique");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        _ = await sales.CreateAgentAsync(world.Anna);

        using var duplicate = await sales.PostAsJsonAsync(Agents, new { sales_representative_id = world.Anna, agent_type = "direct", fiscal_regime = "none" });
        using var foreign = await sales.PostAsJsonAsync(Agents, new { sales_representative_id = world.ForeignRepresentative, agent_type = "direct", fiscal_regime = "none" });
        using var unknown = await sales.PostAsJsonAsync(Agents, new { sales_representative_id = Guid.CreateVersion7(), agent_type = "direct", fiscal_regime = "none" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal("agent_commissions_representative_taken", await duplicate.ProblemCodeAsync());
        Assert.True((await duplicate.ReadJsonAsync()).HasError("sales_representative_id"));
        Assert.Equal("agent_commissions_representative_invalid", await foreign.ProblemCodeAsync());
        Assert.Equal("agent_commissions_representative_invalid", await unknown.ProblemCodeAsync());
    }

    [Fact]
    public async Task TheAgentsOfACompanyAreInvisibleToTheOthers()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("AgentTenancy");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var agent = await sales.CreateAgentAsync(world.Anna);
        var path = $"{Agents}/{agent.Id()}";

        var theirs = await (await foreign.GetAtAsync(Agents)).ReadJsonAsync();
        var theirAvailable = await (await foreign.GetAtAsync(Available)).ReadJsonAsync();
        using var show = await foreign.GetAtAsync(path);
        using var update = await foreign.PutAsJsonAsync(path, new { notes = "x" });
        using var delete = await foreign.DeleteAtAsync(path);
        var mine = await (await sales.GetAtAsync(Agents)).ReadJsonAsync();

        Assert.Empty(theirs.Ids());
        Assert.Equal(["Zed"], theirAvailable.Strings("name"));
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal([agent.Id()], mine.Ids());
    }

    [Fact]
    public async Task Agents_AreValidated()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("AgentInvalid");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var agent = await sales.CreateAgentAsync(world.Anna);
        var path = $"{Agents}/{agent.Id()}";

        using var empty = await sales.PostAsJsonAsync(Agents, new { });
        using var invalid = await sales.PostAsJsonAsync(Agents, new
        {
            sales_representative_id = "x",
            agent_type = "boss",
            fiscal_regime = 5,
            enasarco_mandate = "double",
            default_rate = 101,
            parent_agent_profile_id = Guid.CreateVersion7(),
            vat_applies = "maybe",
            contract_start = "2026-02-01",
            contract_end = "2026-01-01",
            notes = new string('x', 2001),
        });
        using var representative = await sales.PutAsJsonAsync(path, new { sales_representative_id = world.Bruno });
        using var nulls = await sales.PutAsJsonAsync(path, new { agent_type = (string?)null, is_active = (bool?)null });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.All(new[] { "sales_representative_id", "agent_type", "fiscal_regime" }, field => Assert.True(emptyBody.HasError(field), field));
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.All(
            new[] { "sales_representative_id", "agent_type", "fiscal_regime", "enasarco_mandate", "default_rate", "parent_split_mode", "parent_split_value", "vat_applies", "contract_end", "notes" },
            field => Assert.True(invalidBody.HasError(field), field));
        Assert.True((await representative.ReadJsonAsync()).HasError("sales_representative_id"));
        var nullBody = await nulls.ReadJsonAsync();
        Assert.True(nullBody.HasError("agent_type"));
        Assert.True(nullBody.HasError("is_active"));
    }
}
