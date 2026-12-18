// <copyright file="ProjectEvmPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ProjectManagement.ControlTower;
using FatturaFacile.Application.ProjectManagement.Evm;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the bodies of the profitability, earned value and control tower routes.</summary>
public static class ProjectEvmPayload
{
    /// <summary>Reads the computation of a snapshot.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ComputeFinancialSnapshotCommand> ComputeAsync(Guid id, JsonElement? body, IValidator<ComputeFinancialSnapshotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ComputeFinancialSnapshotCommand
        {
            ProjectId = id,
            AsOf = body is { } sent ? reader.ReadDateOnly(sent, "as_of") : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a manual estimate to complete.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetManualEtcCommand> ManualEtcAsync(Guid id, JsonElement body, IValidator<SetManualEtcCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetManualEtcCommand
        {
            ProjectId = id,
            WbsNodeId = reader.ReadGuid(body, "wbs_node_id"),
            EstimateToComplete = reader.ReadDecimal(body, "estimate_to_complete"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an overhead allocation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AllocateOverheadCommand> OverheadAsync(JsonElement body, IValidator<AllocateOverheadCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AllocateOverheadCommand
        {
            RunKey = reader.ReadString(body, "run_key"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            PoolAmount = reader.ReadDecimal(body, "pool_amount"),
            PeriodStart = reader.ReadDateOnly(body, "period_start"),
            PeriodEnd = reader.ReadDateOnly(body, "period_end"),
            Driver = reader.ReadString(body, "driver"),
            Weights = reader.ReadDecimalMap(body, "weights"),
            ProjectIds = reader.ReadStringList(body, "project_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a work in progress valuation.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunWipValuationCommand> ValuationAsync(Guid id, JsonElement body, IValidator<RunWipValuationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunWipValuationCommand
        {
            ProjectId = id,
            CountryCode = reader.ReadString(body, "country_code"),
            AsOfDate = reader.ReadDateOnly(body, "as_of_date"),
            PvBcws = reader.ReadDecimal(body, "pv_bcws"),
            EvBcwp = reader.ReadDecimal(body, "ev_bcwp"),
            BilledToDate = reader.ReadDecimal(body, "billed_to_date"),
            IsUltraAnnual = reader.ReadBoolean(body, "is_ultra_annual"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a purchase order budget check.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CheckPoBudgetCommand> PoCheckAsync(Guid id, JsonElement body, IValidator<CheckPoBudgetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CheckPoBudgetCommand
        {
            ProjectId = id,
            WbsNodeId = reader.ReadGuid(body, "wbs_node_id"),
            PurchaseOrderId = reader.ReadGuid(body, "purchase_order_id"),
            CostCategory = reader.ReadString(body, "cost_category"),
            Amount = reader.ReadDecimal(body, "amount"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the approval of a derogation.</summary>
    /// <param name="id">The project.</param>
    /// <param name="derogationId">The derogation.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveDerogationCommand> ApproveAsync(Guid id, Guid derogationId, JsonElement? body, IValidator<ApproveDerogationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveDerogationCommand
        {
            ProjectId = id,
            DerogationId = derogationId,
            DecisionNotes = body is { } sent ? reader.ReadString(sent, "decision_notes") : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the manual estimate to complete of a baseline line.</summary>
    /// <param name="id">The project.</param>
    /// <param name="lineId">The line.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetWbsLineEtcCommand> LineEtcAsync(Guid id, Guid lineId, JsonElement body, IValidator<SetWbsLineEtcCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetWbsLineEtcCommand
        {
            ProjectId = id,
            LineId = lineId,
            ManualEtcOverride = reader.ReadDecimal(body, "manual_etc_override"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
