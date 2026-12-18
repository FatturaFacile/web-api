// <copyright file="ConsumeRetainerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>Handles <see cref="ConsumeRetainerCommand"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="retainer">The retainer.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ConsumeRetainerCommandHandler(ProjectBook projects, PrjAccess access, BillingBook book, RetainerBook retainer, ITenantCalendar calendar)
    : IRequestHandler<ConsumeRetainerCommand, RetainerConsumptionDto>
{
    /// <inheritdoc/>
    public Task<RetainerConsumptionDto> Handle(ConsumeRetainerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetainerConsumptionDto> HandleCoreAsync(ConsumeRetainerCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var upTo = request.UpToDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await retainer.ConsumeAsync(project, contract, upTo, cancellationToken).ConfigureAwait(false);
    }
}
