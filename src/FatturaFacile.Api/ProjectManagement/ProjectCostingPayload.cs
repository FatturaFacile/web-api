// <copyright file="ProjectCostingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Costing;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the requests about budgets, costs, expenses and change orders.</summary>
public static class ProjectCostingPayload
{
    /// <summary>Reads a budget revision.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveBudgetCommand> BudgetAsync(Guid projectId, JsonElement body, IValidator<SaveBudgetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveBudgetCommand
        {
            ProjectId = projectId,
            TotalRevenueBudget = reader.ReadDecimal(body, "total_revenue_budget"),
            LabourBudget = reader.ReadDecimal(body, "labour_budget"),
            MaterialBudget = reader.ReadDecimal(body, "material_budget"),
            SupplierBudget = reader.ReadDecimal(body, "supplier_budget"),
            FleetBudget = reader.ReadDecimal(body, "fleet_budget"),
            ExpenseBudget = reader.ReadDecimal(body, "expense_budget"),
            ContingencyBudget = reader.ReadDecimal(body, "contingency_budget"),
            RevisionReason = reader.ReadString(body, "revision_reason"),
            Lines = Rows(reader, body, "lines", (line, at) => new BudgetLineInput
            {
                CostCategory = reader.ReadString(line, "cost_category", at + "cost_category"),
                Description = reader.ReadString(line, "description", at + "description"),
                PhaseId = reader.ReadGuid(line, "phase_id", at + "phase_id"),
                PlannedQuantity = reader.ReadDecimal(line, "planned_quantity", at + "planned_quantity"),
                PlannedUnitCost = reader.ReadDecimal(line, "planned_unit_cost", at + "planned_unit_cost"),
                PlannedTotalCost = reader.ReadDecimal(line, "planned_total_cost", at + "planned_total_cost"),
                PlannedRevenueAmount = reader.ReadDecimal(line, "planned_revenue_amount", at + "planned_revenue_amount"),
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a manual cost.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordCostCommand> CostAsync(Guid projectId, JsonElement body, IValidator<RecordCostCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordCostCommand
        {
            ProjectId = projectId,
            CostCategory = reader.ReadString(body, "cost_category"),
            CostSourceType = reader.ReadString(body, "cost_source_type"),
            CostSourceId = reader.ReadGuid(body, "cost_source_id"),
            Description = reader.ReadString(body, "description"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            UnitCost = reader.ReadDecimal(body, "unit_cost"),
            TotalCost = reader.ReadDecimal(body, "total_cost"),
            IncurredDate = reader.ReadDateOnly(body, "incurred_date"),
            PhaseId = reader.ReadGuid(body, "phase_id"),
            TaskId = reader.ReadGuid(body, "task_id"),
            Uom = reader.ReadString(body, "uom"),
            IsBillable = reader.ReadBoolean(body, "is_billable"),
            Allocations = Rows(reader, body, "allocations", (share, at) => new AllocationInput
            {
                TaskId = reader.ReadGuid(share, "task_id", at + "task_id"),
                Percentage = reader.ReadDecimal(share, "percentage", at + "percentage"),
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an expense.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordExpenseCommand> ExpenseAsync(Guid projectId, JsonElement body, IValidator<RecordExpenseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordExpenseCommand
        {
            ProjectId = projectId,
            ExpenseCategory = reader.ReadString(body, "expense_category"),
            Description = reader.ReadString(body, "description"),
            Amount = reader.ReadDecimal(body, "amount"),
            IncurredDate = reader.ReadDateOnly(body, "incurred_date"),
            PhaseId = reader.ReadGuid(body, "phase_id"),
            TaskId = reader.ReadGuid(body, "task_id"),
            ReceiptDocumentId = reader.ReadGuid(body, "receipt_document_id"),
            IsBillable = reader.ReadBoolean(body, "is_billable"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change order.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateChangeOrderCommand> ChangeOrderAsync(Guid projectId, JsonElement body, IValidator<CreateChangeOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateChangeOrderCommand
        {
            ProjectId = projectId,
            OrderNumber = reader.ReadString(body, "order_number"),
            Title = reader.ReadString(body, "title"),
            ScopeDescription = reader.ReadString(body, "scope_description"),
            CostImpactAmount = reader.ReadDecimal(body, "cost_impact_amount"),
            RevenueImpactAmount = reader.ReadDecimal(body, "revenue_impact_amount"),
            ScheduleImpactDays = reader.ReadInt(body, "schedule_impact_days"),
            Lines = Rows(reader, body, "lines", (line, at) => new ChangeOrderLineInput
            {
                CostCategory = reader.ReadString(line, "cost_category", at + "cost_category"),
                Description = reader.ReadString(line, "description", at + "description"),
                QuantityDelta = reader.ReadDecimal(line, "quantity_delta", at + "quantity_delta"),
                UnitCostDelta = reader.ReadDecimal(line, "unit_cost_delta", at + "unit_cost_delta"),
                TotalCostDelta = reader.ReadDecimal(line, "total_cost_delta", at + "total_cost_delta"),
                RevenueDelta = reader.ReadDecimal(line, "revenue_delta", at + "revenue_delta"),
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the reason of a rejection.</summary>
    /// <param name="body">The optional body.</param>
    /// <returns>The reason.</returns>
    public static Optional<string?> RejectionReason(JsonElement? body) =>
        body is { ValueKind: JsonValueKind.Object } sent ? new JsonFieldReader().ReadString(sent, "reason") : default;

    private static List<T> Rows<T>(JsonFieldReader reader, JsonElement body, string name, Func<JsonElement, string, T> read) =>
        reader.ReadArray(body, name).Value?
            .Select((row, index) => read(row, name + "." + index.ToString(CultureInfo.InvariantCulture) + "."))
            .ToList() ?? [];
}
