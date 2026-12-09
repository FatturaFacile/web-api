// <copyright file="StatementFiscalEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AgentCommissions.FiscalParameters;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class StatementFiscalEngineTests
{
    private static readonly FirrBracket[] Scale = [new(12500m, 4m), new(20000m, 2m), new(null, 1m)];

    [Fact]
    public void FirrOn_IsProgressiveByBracket()
    {
        Assert.Equal(0m, AgentFiscalEngine.FirrOn(0m, Scale));
        Assert.Equal(0m, AgentFiscalEngine.FirrOn(-50m, Scale));
        Assert.Equal(40m, AgentFiscalEngine.FirrOn(1000m, Scale));
        Assert.Equal(500m, AgentFiscalEngine.FirrOn(12500m, Scale));
        Assert.Equal(700m, AgentFiscalEngine.FirrOn(25000m, Scale));
        Assert.Equal(0m, AgentFiscalEngine.FirrOn(1000m, []));
        Assert.Throws<ArgumentNullException>(() => AgentFiscalEngine.FirrOn(1m, null!));
    }

    [Fact]
    public void TheBracketsOfAPayload_AreReadAsTextOrNumbers()
    {
        var brackets = FirrBracket.From(JsonElement.Parse("""{"up_to":"12500.50","rate":4}"""));
        var last = FirrBracket.From(JsonElement.Parse("""{"up_to":null,"rate":"1"}"""));
        var broken = FirrBracket.From(JsonElement.Parse("""{"up_to":"abc","rate":true}"""));
        var notAnObject = FirrBracket.From(JsonElement.Parse("[1]"));

        Assert.Equal(new FirrBracket(12500.50m, 4m), brackets);
        Assert.Equal(new FirrBracket(null, 1m), last);
        Assert.Equal(new FirrBracket(null, 0m), broken);
        Assert.Equal(new FirrBracket(null, 0m), notAnObject);
    }

    [Fact]
    public async Task AnAgentOutsideTheItalianRegime_PaysNoContribution()
    {
        var world = new StatementsHarness();
        var agent = world.AddAgent("Swiss", a => a.FiscalRegime = FiscalRegimes.SwissDirect);

        var figures = await world.Engine.SettleAsync(agent, 2026, 50m, new AgentYearBalance(agent.Id, 2026) { CommissionYtd = 100m, FirrYtd = 3m }, CancellationToken.None);

        Assert.False(figures.AppliesEnasarco);
        Assert.Equal(0m, figures.EnasarcoAgent);
        Assert.Equal(0m, figures.Vat);
        Assert.Equal(150m, figures.CommissionYtdAfter);
        Assert.Equal(3m, figures.FirrYtdAfter);
        Assert.Null(figures.Massimale);
        Assert.Equal("multi", figures.Mandate);
        Assert.Equal(50m, figures.NetPayable(50m));
    }

    [Fact]
    public async Task AnItalianAgent_PaysEnasarcoFirrWithholdingAndVat()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");

        var figures = await world.Engine.SettleAsync(agent, 2026, 1000m, new AgentYearBalance(agent.Id, 2026), CancellationToken.None);

        Assert.True(figures.AppliesEnasarco);
        Assert.Equal(1000m, figures.EnasarcoBase);
        Assert.Equal(85m, figures.EnasarcoAgent);
        Assert.Equal(85m, figures.EnasarcoCompany);
        Assert.Equal(40m, figures.Firr);
        Assert.Equal(457.5m, figures.WithholdingBase);
        Assert.Equal(105.23m, figures.Withholding);
        Assert.Equal(220m, figures.Vat);
        Assert.Equal(22m, figures.VatRate);
        Assert.Equal(23m, figures.WithholdingRate);
        Assert.Equal(8.5m, figures.EnasarcoAgentRate);
        Assert.Equal(40000m, figures.Massimale);
        Assert.False(figures.MassimaleReached);
        Assert.False(figures.MinimaleReached);
        Assert.Equal(330m, figures.MinimaleShortfall);
        Assert.Equal(1000m, figures.CommissionYtdAfter);
        Assert.Equal(1000m, figures.EnasarcoBaseYtdAfter);
        Assert.Equal(85m, figures.EnasarcoAgentYtdAfter);
        Assert.Equal(40m, figures.FirrYtdAfter);
        Assert.Equal(1029.77m, figures.NetPayable(1000m));
    }

    [Fact]
    public async Task TheInvoiceThatCrossesTheCeiling_IsSplitAtTheBoundary()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");
        var balance = new AgentYearBalance(agent.Id, 2026) { CommissionYtd = 39500m, EnasarcoBaseYtd = 39500m, EnasarcoAgentYtd = 3357.5m, EnasarcoCompanyYtd = 3357.5m };

        var figures = await world.Engine.SettleAsync(agent, 2026, 1000m, balance, CancellationToken.None);

        Assert.Equal(500m, figures.EnasarcoBase);
        Assert.Equal(42.5m, figures.EnasarcoAgent);
        Assert.True(figures.MassimaleReached);
        Assert.True(figures.MinimaleReached);
        Assert.Equal(0m, figures.MinimaleShortfall);
        Assert.Equal(40000m, figures.EnasarcoBaseYtdAfter);

        var beyond = await world.Engine.SettleAsync(agent, 2026, 100m, new AgentYearBalance(agent.Id, 2026) { EnasarcoBaseYtd = 41000m, EnasarcoAgentYtd = 3485m, EnasarcoCompanyYtd = 3485m }, CancellationToken.None);

        Assert.Equal(0m, beyond.EnasarcoBase);
        Assert.Equal(0m, beyond.EnasarcoAgent);
    }

    [Fact]
    public async Task ANetClawback_GivesBackTheContributionAlreadyPaid()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");
        var balance = new AgentYearBalance(agent.Id, 2026) { CommissionYtd = 1000m, EnasarcoBaseYtd = 1000m, EnasarcoAgentYtd = 85m, EnasarcoCompanyYtd = 85m, FirrYtd = 40m };

        var figures = await world.Engine.SettleAsync(agent, 2026, -200m, balance, CancellationToken.None);
        var tooMuch = await world.Engine.SettleAsync(agent, 2026, -5000m, balance, CancellationToken.None);

        Assert.Equal(-200m, figures.EnasarcoBase);
        Assert.Equal(-17m, figures.EnasarcoAgent);
        Assert.Equal(-8m, figures.Firr);
        Assert.Equal(800m, figures.CommissionYtdAfter);
        Assert.Equal(32m, figures.FirrYtdAfter);
        Assert.Equal(-1000m, tooMuch.EnasarcoBase);
        Assert.Equal(-4000m, tooMuch.CommissionYtdAfter);
        Assert.Equal(-40m, tooMuch.Firr);
    }

    [Fact]
    public async Task TheProfileOfTheAgent_DecidesWhichFiguresApply()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var plain = world.AddAgent("Plain", a =>
        {
            a.FirrEnabled = false;
            a.VatApplies = false;
            a.HasOwnOrganization = false;
        });

        var figures = await world.Engine.SettleAsync(plain, 2026, 1000m, new AgentYearBalance(plain.Id, 2026), CancellationToken.None);

        Assert.Equal(0m, figures.Firr);
        Assert.Equal(0m, figures.FirrYtdAfter);
        Assert.Equal(0m, figures.Vat);
        Assert.Null(figures.VatRate);
        Assert.Equal(183m, figures.WithholdingBase);
        Assert.Equal(42.09m, figures.Withholding);
    }

    [Fact]
    public async Task AParameterOfTheMandate_BeatsOneForAnyMandate()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        _ = world.AddParameter(FiscalParameterCodes.EnasarcoAgentRate, 5m, mandate: EnasarcoMandates.SingleMandate);
        var single = world.AddAgent("Single", a => a.AgentType = AgentTypes.SingleMandate);
        var multi = world.AddAgent("Multi");

        var onlyOne = await world.Engine.SettleAsync(single, 2026, 1000m, new AgentYearBalance(single.Id, 2026), CancellationToken.None);
        var any = await world.Engine.SettleAsync(multi, 2026, 1000m, new AgentYearBalance(multi.Id, 2026), CancellationToken.None);

        Assert.Equal("single", onlyOne.Mandate);
        Assert.Equal(50m, onlyOne.EnasarcoAgent);
        Assert.Equal(85m, any.EnasarcoAgent);
    }

    [Fact]
    public async Task AParameterThatIsNotConfigured_IsRefused()
    {
        var world = new StatementsHarness();
        var agent = world.AddAgent("Anna");

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => world.Engine.SettleAsync(agent, 2026, 100m, new AgentYearBalance(agent.Id, 2026), CancellationToken.None));

        Assert.Equal(FiscalParameterResolver.MissingCode, refusal.Code);
        Assert.Contains("enasarco_massimale", refusal.Message, StringComparison.Ordinal);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Engine.SettleAsync(null!, 2026, 1m, new AgentYearBalance(agent.Id, 2026), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Engine.SettleAsync(agent, 2026, 1m, null!, CancellationToken.None));
    }

    [Fact]
    public async Task TheResolver_ReadsTheBracketsOfThePayloadAndFindsNoneWithoutIt()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        _ = world.AddParameter(FiscalParameterCodes.VatRate, 8.1m, year: 2027);

        var brackets = await world.Resolver.BracketsAsync(FiscalParameterCodes.FirrBrackets, null, 2026, CancellationToken.None);
        var none = await world.Resolver.BracketsAsync(FiscalParameterCodes.VatRate, null, 2026, CancellationToken.None);
        var missing = await world.Resolver.BracketsAsync("unknown", null, 2026, CancellationToken.None);

        Assert.Equal([new FirrBracket(12500m, 4m), new FirrBracket(20000m, 2m), new FirrBracket(null, 1m)], brackets);
        Assert.Empty(none);
        Assert.Empty(missing);
        Assert.Equal(22m, await world.Resolver.RequireValueAsync(FiscalParameterCodes.VatRate, null, 2026, CancellationToken.None));
        Assert.Equal(8.1m, await world.Resolver.RequireValueAsync(FiscalParameterCodes.VatRate, null, 2027, CancellationToken.None));
    }
}
