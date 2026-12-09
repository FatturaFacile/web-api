// <copyright file="AgentCommissionsRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.AgentCommissions.Agents;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Application.AgentCommissions.FiscalParameters;
using FatturaFacile.Application.AgentCommissions.Ledger;
using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Application.AgentCommissions.Zones;
using FatturaFacile.Domain.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class AgentCommissionsRegistrationTests
{
    [Fact]
    public void AddAgentCommissions_RegistersTheScopedServices()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddAgentCommissions());

        foreach (var type in new[]
        {
            typeof(AgentCommissionReferences), typeof(AgentReader), typeof(AgentParentGuard), typeof(RuleReader),
            typeof(RuleTierWriter), typeof(ZoneCatalogue), typeof(ZoneResolver), typeof(RuleResolver),
            typeof(FiscalParameterResolver), typeof(LedgerReader), typeof(InvoiceCollections), typeof(CommissionAgentDirectory),
            typeof(CommissionLinePlanner), typeof(CommissionAccruer), typeof(CommissionEligibilityService), typeof(CommissionAccrualService),
            typeof(ComplianceExportService), typeof(AgentFiscalEngine), typeof(StatementReader), typeof(StatementComputer),
            typeof(StatementNumbering), typeof(StatementLifecycle), typeof(StatementPdfRenderer),
        })
        {
            Assert.Contains(services, d => d.ServiceType == type && d.Lifetime == ServiceLifetime.Scoped);
        }

        Assert.Contains(services, d => d.ServiceType == typeof(IProductCategoryLookup) && d.ImplementationType == typeof(NoProductCategoryLookup));
        Assert.Throws<ArgumentNullException>(() => AgentCommissionsRegistration.AddAgentCommissions(null!));
    }

    [Fact]
    public void TheModuleIsRegisteredWithTheApplicationLayer()
    {
        Assert.Contains("FatturaFacile.Application.AgentCommissions", ApplicationLayerRegistration.RegisteredNamespaces);
        Assert.Equal("agent_commissions", AgentCommissionsModule.Name);
    }

    [Fact]
    public void TheProblems_AreStableAndNamedAfterTheirField()
    {
        Assert.Equal("agent_commissions_agent_not_found", AgentCommissionsErrors.Agent().Code);
        Assert.Equal("agent_commissions_zone_not_found", AgentCommissionsErrors.Zone().Code);
        Assert.Equal("agent_commissions_rule_not_found", AgentCommissionsErrors.Rule().Code);
        Assert.Equal("customer_id", AgentCommissionsErrors.Selection(AgentCommissionsErrors.CustomerInvalid, "customer_id").Field);
        Assert.Equal("The selected customer id is invalid.", AgentCommissionsErrors.Selection(AgentCommissionsErrors.CustomerInvalid, "customer_id").Message);
        Assert.Throws<ArgumentNullException>(() => AgentCommissionsErrors.Selection("code", null!));
        Assert.IsType<BusinessRuleViolationException>(AgentCommissionsErrors.TiersRefused());
    }

    [Fact]
    public void TheDecimalText_UsesAFixedScale()
    {
        Assert.Equal("12.5000", DecimalText.Format(12.5m, DecimalText.RateScale));
        Assert.Equal("100.00", DecimalText.Format(100m, DecimalText.AmountScale));
        Assert.Null(DecimalText.FormatOrNull(null, DecimalText.RateScale));
        Assert.Equal("0.0000", DecimalText.FormatOrNull(0m, DecimalText.RateScale));
    }
}
