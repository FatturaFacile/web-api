// <copyright file="GetWorkflowSlaReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>Handles <see cref="GetWorkflowSlaReportQuery"/>.</summary>
/// <param name="builder">The report builder.</param>
public sealed class GetWorkflowSlaReportQueryHandler(WorkflowSlaReportBuilder builder)
    : IRequestHandler<GetWorkflowSlaReportQuery, WorkflowSlaReportDto>
{
    /// <inheritdoc/>
    public Task<WorkflowSlaReportDto> Handle(GetWorkflowSlaReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return builder.BuildAsync(request.From, request.To, cancellationToken);
    }
}
