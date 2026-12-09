// <copyright file="AgentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Agents;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class AgentTests
{
    [Fact]
    public async Task Create_StoresTheProfile_AndReturnsItWithItsRepresentative()
    {
        var h = new AgentCommissionsHarness();
        var anna = h.AddRepresentative("Anna");
        var command = NewAgent(anna.Id) with
        {
            DefaultRate = new Optional<decimal?>(5.55555m),
            Notes = Opt.S("first"),
            EnasarcoMandate = Opt.S(EnasarcoMandates.SingleMandate),
        };

        var agent = await Creator(h).Handle(command, default);

        var stored = Assert.Single(h.Profiles.Added);
        Assert.Equal(anna.Id, stored.SalesRepresentativeId);
        Assert.Equal(1, h.Saves);
        Assert.Equal(stored.Id, agent.Id);
        Assert.Equal("5.5556", agent.DefaultRate);
        Assert.Equal("first", agent.Notes);
        Assert.Equal("single", agent.EnasarcoMandate);
        Assert.Equal(AccrualBases.Invoiced, agent.AccrualBasis);
        Assert.Equal("Anna", agent.Representative!.Name);
        Assert.Equal("7.50", agent.Representative.DefaultCommissionRate);
        Assert.Equal("anna@agents.test", agent.Representative.Email);
        Assert.Null(agent.ParentName);
        Assert.Null(agent.ParentSplitValue);
    }

    [Fact]
    public async Task Create_RefusesAnUnknownRepresentative_AndASecondProfile()
    {
        var h = new AgentCommissionsHarness();
        var anna = h.AddRepresentative("Anna");
        _ = h.AddAgent(anna);

        var unknown = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Creator(h).Handle(NewAgent(Guid.CreateVersion7()), default));
        var taken = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Creator(h).Handle(NewAgent(anna.Id), default));

        Assert.Equal(AgentCommissionsErrors.RepresentativeInvalid, unknown.Code);
        Assert.Equal("sales_representative_id", unknown.Field);
        Assert.Equal(AgentCommissionsErrors.RepresentativeTaken, taken.Code);
        Assert.Equal("sales_representative_id", taken.Field);
        Assert.Empty(h.Profiles.Added);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Creator(h).Handle(null!, default));
    }

    [Fact]
    public async Task Create_ASubAgent_ShowsTheNameOfItsParent()
    {
        var h = new AgentCommissionsHarness();
        var parent = h.AddAgent(h.AddRepresentative("Anna"));
        var bruno = h.AddRepresentative("Bruno");
        var command = NewAgent(bruno.Id, AgentTypes.SubAgent) with
        {
            ParentAgentProfileId = new Optional<Guid?>(parent.Id),
            ParentSplitMode = Opt.S(SplitModes.AdditionalRate),
            ParentSplitValue = new Optional<decimal?>(2m),
        };

        var agent = await Creator(h).Handle(command, default);

        Assert.Equal(parent.Id, agent.ParentAgentProfileId);
        Assert.Equal("Anna", agent.ParentName);
        Assert.Equal("additional_rate", agent.ParentSplitMode);
        Assert.Equal("2.0000", agent.ParentSplitValue);
    }

    [Fact]
    public async Task Create_RefusesAnInvalidParent()
    {
        var h = new AgentCommissionsHarness();
        var parent = h.AddAgent(h.AddRepresentative("Anna"));
        var middle = h.AddAgent(h.AddRepresentative("Bruno"), AgentTypes.SubAgent, p => p.ParentAgentProfileId = parent.Id);
        var carla = h.AddRepresentative("Carla");
        var dario = h.AddRepresentative("Dario");

        var unknown = await Assert.ThrowsAsync<FieldRuleViolationException>(() =>
            Creator(h).Handle(NewAgent(carla.Id, AgentTypes.SubAgent) with { ParentAgentProfileId = new Optional<Guid?>(Guid.CreateVersion7()) }, default));
        var grandchild = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Creator(h).Handle(NewAgent(carla.Id, AgentTypes.SubAgent) with { ParentAgentProfileId = new Optional<Guid?>(middle.Id) }, default));
        var notSub = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Creator(h).Handle(NewAgent(dario.Id) with { ParentAgentProfileId = new Optional<Guid?>(parent.Id) }, default));

        Assert.Equal(AgentCommissionsErrors.ParentInvalid, unknown.Code);
        Assert.Equal("parent_agent_profile_id", unknown.Field);
        Assert.Equal(AgentCommissionsErrors.InvalidParent, grandchild.Code);
        Assert.Equal("Invalid parent agent.", grandchild.Message);
        Assert.Equal(AgentCommissionsErrors.InvalidParent, notSub.Code);
        Assert.Equal("Only a sub-agent has a parent agent.", notSub.Message);
        Assert.Empty(h.Profiles.Added);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsSent_AndClearsTheOnesSentAsNull()
    {
        var h = new AgentCommissionsHarness();
        var parent = h.AddAgent(h.AddRepresentative("Anna"));
        var child = h.AddAgent(h.AddRepresentative("Bruno"), AgentTypes.SubAgent, p => p.Notes = "old");
        var update = new UpdateAgentCommand
        {
            Id = child.Id,
            AgentType = Opt.S(AgentTypes.SubAgent),
            FiscalRegime = Opt.S(FiscalRegimes.Aec),
            EnasarcoMandate = Opt.S(EnasarcoMandates.Multi),
            ParentAgentProfileId = new Optional<Guid?>(parent.Id),
            ParentSplitMode = Opt.S(SplitModes.ShareOfCommission),
            ParentSplitValue = new Optional<decimal?>(12.34567m),
            AccrualBasis = Opt.S(AccrualBases.Collected),
            DefaultRate = new Optional<decimal?>(3m),
            SettlementChannel = Opt.S(SettlementChannels.Salary),
            HasOwnOrganization = Opt.B(false),
            VatApplies = Opt.B(false),
            FirrEnabled = Opt.B(false),
            EnasarcoRegistrationNumber = Opt.S("E1"),
            TaxCode = Opt.S("TC"),
            VatNumber = Opt.S("VN"),
            ContractStart = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            ContractEnd = new Optional<DateOnly?>(new DateOnly(2026, 12, 31)),
            Notes = Opt.S("new"),
            IsActive = Opt.B(false),
        };

        var changed = await Updater(h).Handle(update, default);
        var kept = await Updater(h).Handle(new UpdateAgentCommand { Id = child.Id, TaxCode = Opt.S("TC2") }, default);
        var cleared = await Updater(h).Handle(
            new UpdateAgentCommand
            {
                Id = child.Id,
                EnasarcoMandate = Opt.S(null),
                ParentSplitValue = new Optional<decimal?>(value: null),
                DefaultRate = new Optional<decimal?>(value: null),
                ContractStart = new Optional<DateOnly?>(value: null),
                Notes = Opt.S(null),
            },
            default);

        Assert.Equal("aec", changed.FiscalRegime);
        Assert.Equal("multi", changed.EnasarcoMandate);
        Assert.Equal("Anna", changed.ParentName);
        Assert.Equal("share_of_commission", changed.ParentSplitMode);
        Assert.Equal("12.3457", changed.ParentSplitValue);
        Assert.Equal("collected", changed.AccrualBasis);
        Assert.Equal("3.0000", changed.DefaultRate);
        Assert.Equal("salary", changed.SettlementChannel);
        Assert.False(changed.HasOwnOrganization);
        Assert.False(changed.VatApplies);
        Assert.False(changed.FirrEnabled);
        Assert.Equal("E1", changed.EnasarcoRegistrationNumber);
        Assert.Equal("VN", changed.VatNumber);
        Assert.Equal(new DateOnly(2026, 1, 1), changed.ContractStart);
        Assert.Equal(new DateOnly(2026, 12, 31), changed.ContractEnd);
        Assert.Equal("new", changed.Notes);
        Assert.False(changed.IsActive);
        Assert.Equal("TC2", kept.TaxCode);
        Assert.Equal("aec", kept.FiscalRegime);
        Assert.Equal("new", kept.Notes);
        Assert.Null(cleared.EnasarcoMandate);
        Assert.Null(cleared.ParentSplitValue);
        Assert.Null(cleared.DefaultRate);
        Assert.Null(cleared.ContractStart);
        Assert.Null(cleared.Notes);
        Assert.Equal(3, h.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Updater(h).Handle(null!, default));
    }

    [Fact]
    public async Task Update_RefusesAnInvalidParentChain()
    {
        var h = new AgentCommissionsHarness();
        var parent = h.AddAgent(h.AddRepresentative("Anna"));
        var child = h.AddAgent(h.AddRepresentative("Bruno"), AgentTypes.SubAgent, p => p.ParentAgentProfileId = parent.Id);
        var loner = h.AddAgent(h.AddRepresentative("Carla"));

        var itself = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Updater(h).Handle(new UpdateAgentCommand { Id = loner.Id, AgentType = Opt.S(AgentTypes.SubAgent), ParentAgentProfileId = new Optional<Guid?>(loner.Id) }, default));
        var withChildren = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Updater(h).Handle(new UpdateAgentCommand { Id = parent.Id, AgentType = Opt.S(AgentTypes.SubAgent), ParentAgentProfileId = new Optional<Guid?>(loner.Id) }, default));
        var turnedDirect = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Updater(h).Handle(new UpdateAgentCommand { Id = child.Id, AgentType = Opt.S(AgentTypes.Direct) }, default));
        var unknownParent = await Assert.ThrowsAsync<FieldRuleViolationException>(() =>
            Updater(h).Handle(new UpdateAgentCommand { Id = loner.Id, ParentAgentProfileId = new Optional<Guid?>(Guid.CreateVersion7()) }, default));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Updater(h).Handle(new UpdateAgentCommand { Id = Guid.CreateVersion7() }, default));

        Assert.Equal("Invalid parent agent.", itself.Message);
        Assert.Equal("An agent with sub-agents cannot become a sub-agent.", withChildren.Message);
        Assert.Equal("Only a sub-agent has a parent agent.", turnedDirect.Message);
        Assert.Equal(AgentCommissionsErrors.ParentInvalid, unknownParent.Code);
        Assert.Equal(AgentCommissionsErrors.AgentNotFound, missing.Code);
        Assert.Equal(0, h.Saves);
    }

    [Fact]
    public async Task Update_AnAgentWithSubAgentsCannotBecomeOne()
    {
        var h = new AgentCommissionsHarness();
        var top = h.AddAgent(h.AddRepresentative("Anna"));
        var other = h.AddAgent(h.AddRepresentative("Bruno"));
        _ = h.AddAgent(h.AddRepresentative("Carla"), AgentTypes.SubAgent, p => p.ParentAgentProfileId = top.Id);

        var refused = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Updater(h).Handle(new UpdateAgentCommand { Id = top.Id, AgentType = Opt.S(AgentTypes.SubAgent), ParentAgentProfileId = new Optional<Guid?>(other.Id) }, default));

        Assert.Equal("An agent with sub-agents cannot become a sub-agent.", refused.Message);
    }

    [Fact]
    public async Task Delete_RemovesTheProfile_AndTheRepresentativeIsAvailableAgain()
    {
        var h = new AgentCommissionsHarness();
        var anna = h.AddRepresentative("Anna");
        var profile = h.AddAgent(anna);
        var handler = new DeleteAgentCommandHandler(h.Reader, h.Profiles, h.UnitOfWork.Object);

        Assert.True(await handler.Handle(new DeleteAgentCommand(profile.Id), default));
        var available = await new ListAvailableRepresentativesQueryHandler(h.Representatives, h.Profiles).Handle(new ListAvailableRepresentativesQuery(), default);

        Assert.Empty(h.Profiles.Items);
        Assert.Equal(1, h.Saves);
        Assert.Equal([anna.Id], available.Select(r => r.Id));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteAgentCommand(profile.Id), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task List_FiltersByTypeAndActivity_OldestFirst()
    {
        var h = new AgentCommissionsHarness();
        var parent = h.AddAgent(h.AddRepresentative("Anna"));
        var sub = h.AddAgent(h.AddRepresentative("Bruno"), AgentTypes.SubAgent, p => p.ParentAgentProfileId = parent.Id);
        var inactive = h.AddAgent(h.AddRepresentative("Carla"), AgentTypes.MultiMandate, p => p.IsActive = false);
        var orphan = h.AddAgent(h.AddRepresentative("Dario"), AgentTypes.SubAgent, p => p.ParentAgentProfileId = Guid.CreateVersion7());
        var handler = new ListAgentsQueryHandler(h.Reader);

        var all = await handler.Handle(new ListAgentsQuery(null, null), default);
        var blank = await handler.Handle(new ListAgentsQuery(" ", " "), default);
        var subs = await handler.Handle(new ListAgentsQuery(AgentTypes.SubAgent, null), default);
        var active = await handler.Handle(new ListAgentsQuery(null, "TRUE"), default);
        var yes = await handler.Handle(new ListAgentsQuery(null, "yes"), default);
        var off = await handler.Handle(new ListAgentsQuery(null, "off"), default);

        Assert.Equal([parent.Id, sub.Id, inactive.Id, orphan.Id], all.Select(a => a.Id));
        Assert.Equal(4, blank.Count);
        Assert.Equal([sub.Id, orphan.Id], subs.Select(a => a.Id));
        Assert.Equal("Anna", subs[0].ParentName);
        Assert.Null(subs[1].ParentName);
        Assert.Equal(3, active.Count);
        Assert.Equal(3, yes.Count);
        Assert.Equal([inactive.Id], off.Select(a => a.Id));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Get_ReturnsTheProfile_OrNotFound()
    {
        var h = new AgentCommissionsHarness();
        var profile = h.AddAgent(h.AddRepresentative("Anna"));
        var handler = new GetAgentQueryHandler(h.Reader);

        var agent = await handler.Handle(new GetAgentQuery(profile.Id), default);

        Assert.Equal(profile.Id, agent.Id);
        Assert.Equal("Anna", agent.Representative!.Name);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetAgentQuery(Guid.CreateVersion7()), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Get_OfAProfileWhoseRepresentativeIsGone_HasNoRepresentative()
    {
        var h = new AgentCommissionsHarness();
        var profile = h.AddAgent(h.AddRepresentative("Anna"));
        h.Representatives.Items.Clear();

        var agent = await h.Reader.FreshAsync(profile.Id, default);

        Assert.Null(agent.Representative);
        Assert.Null(await h.Reader.RepresentativeOfAsync(profile, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => h.Reader.RepresentativeOfAsync(null!, default));
    }

    [Fact]
    public async Task AvailableRepresentatives_ExcludesTheProfiledOnes_ByName()
    {
        var h = new AgentCommissionsHarness();
        var carla = h.AddRepresentative("Carla");
        var anna = h.AddRepresentative("Anna");
        _ = h.AddAgent(h.AddRepresentative("Bruno"));
        var handler = new ListAvailableRepresentativesQueryHandler(h.Representatives, h.Profiles);

        var available = await handler.Handle(new ListAvailableRepresentativesQuery(), default);

        Assert.Equal([anna.Id, carla.Id], available.Select(r => r.Id));
        Assert.Equal("R-Anna", available[0].RepCode);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Create_IsValidated()
    {
        var validator = new CreateAgentCommandValidator();

        var empty = await AgentCommissionsKit.FailuresAsync(validator, new CreateAgentCommand());
        var invalid = await AgentCommissionsKit.FailuresAsync(validator, new CreateAgentCommand
        {
            SalesRepresentativeId = new Optional<Guid?>(Guid.CreateVersion7()),
            AgentType = Opt.S("boss"),
            FiscalRegime = Opt.S(null),
            EnasarcoMandate = Opt.S("double"),
            AccrualBasis = Opt.S(null),
            SettlementChannel = Opt.S("cash"),
            ParentSplitMode = Opt.S("half"),
            DefaultRate = new Optional<decimal?>(100.01m),
            ParentSplitValue = new Optional<decimal?>(-1m),
            HasOwnOrganization = Opt.B(null),
            VatApplies = Opt.B(null),
            FirrEnabled = Opt.B(null),
            IsActive = Opt.B(null),
            EnasarcoRegistrationNumber = Opt.S(new string('x', 41)),
            TaxCode = Opt.S(new string('x', 33)),
            VatNumber = Opt.S(new string('x', 33)),
            Notes = Opt.S(new string('x', 2001)),
            ContractStart = new Optional<DateOnly?>(new DateOnly(2026, 2, 1)),
            ContractEnd = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
        });

        Assert.Equal(["agent_type", "fiscal_regime", "sales_representative_id"], empty);
        Assert.Equal(
            [
                "accrual_basis", "agent_type", "contract_end", "default_rate", "enasarco_mandate", "enasarco_registration_number", "firr_enabled",
                "fiscal_regime", "has_own_organization", "is_active", "notes", "parent_split_mode", "parent_split_value", "settlement_channel",
                "tax_code", "vat_applies", "vat_number",
            ],
            invalid);
    }

    [Fact]
    public async Task Create_AcceptsTheLimits_AndNullsOfTheNullableFields()
    {
        var validator = new CreateAgentCommandValidator();

        var failures = await AgentCommissionsKit.FailuresAsync(validator, new CreateAgentCommand
        {
            SalesRepresentativeId = new Optional<Guid?>(Guid.CreateVersion7()),
            AgentType = Opt.S(AgentTypes.Direct),
            FiscalRegime = Opt.S(FiscalRegimes.None),
            EnasarcoMandate = Opt.S(null),
            DefaultRate = new Optional<decimal?>(100m),
            ParentSplitValue = new Optional<decimal?>(0m),
            ContractStart = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            ContractEnd = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            Notes = Opt.S(new string('x', 2000)),
        });

        Assert.Empty(failures);
    }

    [Fact]
    public async Task ASplit_IsRequiredWhenThereIsAParent()
    {
        var validator = new CreateAgentCommandValidator();
        var command = new CreateAgentCommand
        {
            SalesRepresentativeId = new Optional<Guid?>(Guid.CreateVersion7()),
            AgentType = Opt.S(AgentTypes.SubAgent),
            FiscalRegime = Opt.S(FiscalRegimes.None),
            ParentAgentProfileId = new Optional<Guid?>(Guid.CreateVersion7()),
        };

        var missing = await AgentCommissionsKit.FailuresAsync(validator, command);
        var nullParent = await AgentCommissionsKit.FailuresAsync(validator, command with { ParentAgentProfileId = new Optional<Guid?>(value: null) });
        var complete = await AgentCommissionsKit.FailuresAsync(validator, command with { ParentSplitMode = Opt.S(SplitModes.AdditionalRate), ParentSplitValue = new Optional<decimal?>(1m) });

        Assert.Equal(["parent_split_mode", "parent_split_value"], missing);
        Assert.Empty(nullParent);
        Assert.Empty(complete);
    }

    [Fact]
    public async Task Update_IsValidated_AndNeverChangesTheRepresentative()
    {
        var validator = new UpdateAgentCommandValidator();

        var empty = await AgentCommissionsKit.FailuresAsync(validator, new UpdateAgentCommand());
        var representative = await AgentCommissionsKit.FailuresAsync(validator, new UpdateAgentCommand { SalesRepresentativeId = new Optional<Guid?>(Guid.CreateVersion7()) });
        var nullRepresentative = await AgentCommissionsKit.FailuresAsync(validator, new UpdateAgentCommand { SalesRepresentativeId = new Optional<Guid?>(value: null) });
        var nulls = await AgentCommissionsKit.FailuresAsync(validator, new UpdateAgentCommand { AgentType = Opt.S(null), FiscalRegime = Opt.S(null) });

        Assert.Empty(empty);
        Assert.Equal(["sales_representative_id"], representative);
        Assert.Empty(nullRepresentative);
        Assert.Equal(["agent_type", "fiscal_regime"], nulls);
    }

    [Fact]
    public void TheDtoOfARepresentative_NeedsOne()
    {
        Assert.Throws<ArgumentNullException>(() => AgentRepresentativeDto.From(null!));
        Assert.Throws<ArgumentNullException>(() => AgentDto.From(null!, representative: null, parentName: null));
        Assert.Throws<ArgumentNullException>(() => new CreateAgentCommand().ApplyTo(null!));
    }

    private static CreateAgentCommand NewAgent(Guid representative, string type = AgentTypes.Direct) => new()
    {
        SalesRepresentativeId = new Optional<Guid?>(representative),
        AgentType = Opt.S(type),
        FiscalRegime = Opt.S(FiscalRegimes.Enasarco),
    };

    private static CreateAgentCommandHandler Creator(AgentCommissionsHarness h) =>
        new(h.Profiles, h.References, h.ParentGuard, h.Reader, h.UnitOfWork.Object);

    private static UpdateAgentCommandHandler Updater(AgentCommissionsHarness h) =>
        new(h.References, h.ParentGuard, h.Reader, h.UnitOfWork.Object);
}
