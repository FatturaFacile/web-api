// <copyright file="PortfolioPlanPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ProjectManagement.PortfolioPlans;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the request bodies of the project portfolio.</summary>
public static class PortfolioPlanPayload
{
    /// <summary>Reads a new project.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePflProjectCommand> CreationAsync(JsonElement body, IValidator<CreatePflProjectCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (CreatePflProjectCommand)Read(reader, body, new CreatePflProjectCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the creation from a template.</summary>
    /// <param name="templateId">The template.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<InstantiatePflTemplateCommand> InstantiationAsync(Guid templateId, JsonElement body, IValidator<InstantiatePflTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (InstantiatePflTemplateCommand)Read(reader, body, new InstantiatePflTemplateCommand { TemplateId = templateId });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePflProjectCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdatePflProjectCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdatePflProjectCommand)Read(reader, body, new UpdatePflProjectCommand { Id = id });
        command = command with
        {
            PlannedHours = reader.ReadDecimal(body, "planned_hours"),
            ActualHours = reader.ReadDecimal(body, "actual_hours"),
            PlannedCost = reader.ReadDecimal(body, "planned_cost"),
            ActualCost = reader.ReadDecimal(body, "actual_cost"),
            PlannedRevenue = reader.ReadDecimal(body, "planned_revenue"),
            PercentComplete = reader.ReadDecimal(body, "percent_complete"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new baseline.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CapturePflBaselineCommand> BaselineAsync(Guid projectId, JsonElement body, IValidator<CapturePflBaselineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CapturePflBaselineCommand { ProjectId = projectId, Name = reader.ReadString(body, "name") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static PflProjectFields Read(JsonFieldReader reader, JsonElement body, PflProjectFields target) => target with
    {
        ProjectCode = reader.ReadString(body, "project_code"),
        Name = reader.ReadString(body, "name"),
        Description = reader.ReadString(body, "description"),
        ProjectType = reader.ReadString(body, "project_type"),
        BillingModel = reader.ReadString(body, "billing_model"),
        Status = reader.ReadString(body, "status"),
        CupCode = reader.ReadString(body, "cup_code"),
        CigCode = reader.ReadString(body, "cig_code"),
        ContractNumber = reader.ReadString(body, "contract_number"),
        ConventionCode = reader.ReadString(body, "convention_code"),
        PaDocumentType = reader.ReadString(body, "pa_document_type"),
        StartDate = reader.ReadDateOnly(body, "start_date"),
        TargetEndDate = reader.ReadDateOnly(body, "target_end_date"),
        CustomerId = reader.ReadGuid(body, "customer_id"),
        ProjectManagerId = reader.ReadGuid(body, "project_manager_id"),
        CostCenterId = reader.ReadGuid(body, "cost_center_id"),
        LegalEntityId = reader.ReadGuid(body, "legal_entity_id"),
        IsTemplate = reader.ReadBoolean(body, "is_template"),
        TemplateName = reader.ReadString(body, "template_name"),
    };
}
