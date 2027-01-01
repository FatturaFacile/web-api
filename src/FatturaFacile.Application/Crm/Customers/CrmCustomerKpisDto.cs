// <copyright file="CrmCustomerKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Customers;

/// <summary>The figures of a customer.</summary>
public sealed record CrmCustomerKpisDto
{
    /// <summary>Gets the invoiced amount, net of credit notes.</summary>
    public string LifetimeValue { get; init; } = "0.00";

    /// <summary>Gets the amount of the open deals.</summary>
    public string OpenPipelineValue { get; init; } = "0.00";

    /// <summary>Gets the open deals.</summary>
    public int OpenOpportunities { get; init; }

    /// <summary>Gets the unpaid amount past its due date.</summary>
    public string OverdueReceivableAmount { get; init; } = "0.00";

    /// <summary>Gets the open tickets.</summary>
    public int OpenTickets { get; init; }

    /// <summary>Gets the share of tickets past their service level; tickets carry none yet.</summary>
    public decimal SlaBreachRate { get; init; }

    /// <summary>Gets the mean time to resolve; tickets carry no resolution time yet.</summary>
    public decimal? MttrHours { get; init; }

    /// <summary>Gets the active contracts.</summary>
    public int ActiveContracts { get; init; }

    /// <summary>Gets "none" or "covered".</summary>
    public string ContractCoverage { get; init; } = "none";

    /// <summary>Gets the hours left; contracts carry no included hours yet.</summary>
    public string ContractHoursRemaining { get; init; } = "0.00";

    /// <summary>Gets the contracts ending within 60 days.</summary>
    public int ContractsExpiringSoon { get; init; }

    /// <summary>Gets the planned interventions; work orders carry no customer yet.</summary>
    public int InterventionsScheduled { get; init; }

    /// <summary>Gets the completed interventions; work orders carry no customer yet.</summary>
    public int InterventionsCompleted { get; init; }
}
