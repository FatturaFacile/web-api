// <copyright file="CreateRevenueRecognitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>Handles <see cref="CreateRevenueRecognitionCommand"/>: the date cannot be in the future (on the calendar of the company).</summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="recognizer">The recognizer.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateRevenueRecognitionCommandHandler(ProjectBook projects, PrjAccess access, RevenueRecognizer recognizer, ITenantCalendar calendar, IMapper mapper)
    : IRequestHandler<CreateRevenueRecognitionCommand, RevenueRecognitionDto>
{
    /// <inheritdoc/>
    public Task<RevenueRecognitionDto> Handle(CreateRevenueRecognitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RevenueRecognitionDto> HandleCoreAsync(CreateRevenueRecognitionCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var date = request.AccountingPeriodDate.Value!.Value;
        if (date > await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
        {
            throw RecognitionErrors.DateInFuture();
        }

        var run = await recognizer.RecognizeAsync(project, date, request.OverrideCompletionPercentage.Value, cancellationToken).ConfigureAwait(false);
        return mapper.Map<RevenueRecognitionDto>(run);
    }
}
