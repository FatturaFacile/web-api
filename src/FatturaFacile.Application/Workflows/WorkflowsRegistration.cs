// <copyright file="WorkflowsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Escalations;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Application.Workflows.Matrices;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Workflows;

/// <summary>Registers the workflow services.</summary>
public static class WorkflowsRegistration
{
    /// <summary>Adds the workflow services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddWorkflows(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<WorkflowDefinitionReader>()
            .AddScoped<WorkflowNodeWriter>()
            .AddScoped<WorkflowPublisher>()
            .AddScoped<WorkflowCaller>()
            .AddScoped<WorkflowApproverResolver>()
            .AddScoped<WorkflowAuditTrail>()
            .AddScoped<WorkflowEngine>()
            .AddScoped<WorkflowRunLoader>()
            .AddScoped<WorkflowSubjectLabels>()
            .AddScoped<WorkflowInstancePresenter>()
            .AddScoped<WorkflowInstanceListing>()
            .AddScoped<WorkflowInstanceCloser>()
            .AddScoped<WorkflowTaskQueries>()
            .AddScoped<WorkflowVisibility>()
            .AddScoped<WorkflowDelegations>()
            .AddScoped<WorkflowEscalationRuleWriter>()
            .AddScoped<WorkflowMatrixEvaluator>()
            .AddScoped<WorkflowMatrixWriter>();
        return services;
    }
}
