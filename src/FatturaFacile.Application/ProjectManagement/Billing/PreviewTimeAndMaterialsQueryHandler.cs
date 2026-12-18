// <copyright file="PreviewTimeAndMaterialsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Handles <see cref="PreviewTimeAndMaterialsQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="planner">The planner of the draft.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class PreviewTimeAndMaterialsQueryHandler(ProjectBook projects, BillingBook book, TimeAndMaterialsPlanner planner, ITenantCalendar calendar)
    : IRequestHandler<PreviewTimeAndMaterialsQuery, TimeAndMaterialsPreviewDto>
{
    /// <inheritdoc/>
    public Task<TimeAndMaterialsPreviewDto> Handle(PreviewTimeAndMaterialsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeAndMaterialsPreviewDto> HandleCoreAsync(PreviewTimeAndMaterialsQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var upTo = string.IsNullOrEmpty(request.UpToDate)
            ? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)
            : DateOnly.ParseExact(request.UpToDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var plan = await planner.PlanAsync(project, contract, upTo, cancellationToken).ConfigureAwait(false);
        return plan.ToPreview();
    }
}
