// <copyright file="ProjectDeliveryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Baselines;
using FatturaFacile.Application.ProjectManagement.Portfolio;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Resources;
using FatturaFacile.Application.ProjectManagement.Templates;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the requests about WBS links, baselines, portfolio, templates and resources.</summary>
public static class ProjectDeliveryPayload
{
    /// <summary>Reads a new WBS link.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddWbsDependencyCommand> LinkAsync(Guid projectId, JsonElement body, IValidator<AddWbsDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddWbsDependencyCommand
        {
            ProjectId = projectId,
            PredecessorNodeId = reader.ReadGuid(body, "predecessor_node_id"),
            SuccessorNodeId = reader.ReadGuid(body, "successor_node_id"),
            DependencyType = Upper(reader.ReadString(body, "dependency_type")),
            LagDays = reader.ReadInt(body, "lag_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a WBS link.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="dependencyId">The link.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWbsDependencyCommand> LinkChangeAsync(Guid projectId, Guid dependencyId, JsonElement body, IValidator<UpdateWbsDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWbsDependencyCommand
        {
            ProjectId = projectId,
            DependencyId = dependencyId,
            DependencyType = Upper(reader.ReadString(body, "dependency_type")),
            LagDays = reader.ReadInt(body, "lag_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional name of a baseline.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The optional body.</param>
    /// <returns>The command.</returns>
    public static CaptureBaselineCommand Baseline(Guid projectId, JsonElement? body) =>
        new(projectId, body is { } value ? new JsonFieldReader().ReadString(value, "name").Value : null);

    /// <summary>Reads a new template.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveTemplateCommand> TemplateAsync(JsonElement body, IValidator<SaveTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveTemplateCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            SourceProjectId = reader.ReadGuid(body, "source_project_id"),
            Structure = reader.ReadStructure(body, "structure").Value?.GetRawText(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request to open a project from a template; the project rules run in the handler.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateProjectFromTemplateCommand> FromTemplateAsync(JsonElement body, IValidator<CreateProjectFromTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var project = new CreateProjectCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id").Value,
            PortfolioId = reader.ReadGuid(body, "portfolio_id").Value,
            CostCenterId = reader.ReadGuid(body, "cost_center_id").Value,
            ProjectNumber = reader.ReadString(body, "project_number").Value,
            ProjectType = reader.ReadString(body, "project_type").Value,
            Currency = reader.ReadString(body, "currency").Value?.ToUpperInvariant(),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            PlannedStartDate = reader.ReadDateOnly(body, "planned_start_date"),
            PlannedEndDate = reader.ReadDateOnly(body, "planned_end_date"),
            ContractValue = reader.ReadDecimal(body, "contract_value"),
            ProjectManagerUserId = reader.ReadGuid(body, "project_manager_user_id"),
            BillingMethod = reader.ReadString(body, "billing_method"),
            RevenueRecognitionMethod = reader.ReadString(body, "revenue_recognition_method"),
            CupCode = reader.ReadString(body, "cup_code"),
            CigCode = reader.ReadString(body, "cig_code"),
            SdiReferenceBlock = reader.ReadString(body, "sdi_reference_block"),
        };
        var command = new CreateProjectFromTemplateCommand(reader.ReadGuid(body, "template_id").Value, project);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the rates and capacity of a person.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveResourceCommand> ResourceAsync(Guid userId, JsonElement body, IValidator<SaveResourceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveResourceCommand
        {
            UserId = userId,
            Name = reader.ReadString(body, "name"),
            InternalHourlyCost = reader.ReadDecimal(body, "internal_hourly_cost"),
            BillingHourlyRate = reader.ReadDecimal(body, "billing_hourly_rate"),
            WeeklyCapacityHours = reader.ReadDecimal(body, "weekly_capacity_hours"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the portfolio filters; an identifier that is not a UUID matches nothing, a bad date is ignored.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static PortfolioFilter Filter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        string? Text(string key) => query[key].ToString() is { Length: > 0 } value ? value : null;
        Guid? Id(string key) => Text(key) is { } value ? ParseId(value) : null;
        DateOnly? Date(string key) =>
            DateOnly.TryParseExact(Text(key), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
        static Guid ParseId(string value) => Guid.TryParse(value, out var id) ? id : Guid.Empty;
        return new PortfolioFilter
        {
            Status = Text("status"),
            ProjectType = Text("project_type"),
            SectorType = Text("sector_type"),
            BillingMethod = Text("billing_method"),
            ContactId = Id("contact_id"),
            ProjectManagerUserId = Id("project_manager_user_id"),
            PortfolioId = Id("portfolio_id"),
            HealthStatus = Text("health_status"),
            HasPublicCodes = Flag(Text("has_public_codes")),
            Search = Text("search"),
            From = Date("from"),
            To = Date("to"),
        };
    }

    private static bool Flag(string? value) =>
        string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.Ordinal);

    private static Optional<string?> Upper(Optional<string?> value) =>
        value.Value is { } text ? new Optional<string?>(text.ToUpperInvariant()) : value;
}
