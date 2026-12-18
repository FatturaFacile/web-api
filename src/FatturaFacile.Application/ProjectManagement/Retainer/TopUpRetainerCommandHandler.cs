// <copyright file="TopUpRetainerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>Handles <see cref="TopUpRetainerCommand"/>: the contract must be a retainer one and something must be topped up.</summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="retainer">The retainer.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TopUpRetainerCommandHandler(ProjectBook projects, PrjAccess access, BillingBook book, RetainerBook retainer, ITenantCalendar calendar, IMapper mapper)
    : IRequestHandler<TopUpRetainerCommand, RetainerEntryDto>
{
    /// <inheritdoc/>
    public Task<RetainerEntryDto> Handle(TopUpRetainerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetainerEntryDto> HandleCoreAsync(TopUpRetainerCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var date = request.Date.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var entry = await retainer
            .TopUpAsync(project, contract, request.Hours.Value ?? 0m, request.Amount.Value ?? 0m, date, request.Note.Value, cancellationToken)
            .ConfigureAwait(false);
        return mapper.Map<RetainerEntryDto>(entry);
    }
}
