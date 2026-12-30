// <copyright file="GetChildcareDailyReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Builds the daily report.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="reports">The daily report builder.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class GetChildcareDailyReportQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    ChildcareDailyReportBuilder reports,
    TimeProvider timeProvider)
    : IRequestHandler<GetChildcareDailyReportQuery, ChildcareDailyReportDto>
{
    /// <inheritdoc/>
    public Task<ChildcareDailyReportDto> Handle(GetChildcareDailyReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareDailyReportDto> HandleCoreAsync(GetChildcareDailyReportQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        if (!await children.AnyAsync(c => c.Id == request.ChildId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.NotFound();
        }

        if (!ChildcareDateRules.TryParse(request.Date, out var day))
        {
            day = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        }

        return await reports.BuildAsync(request.ChildId, day, cancellationToken).ConfigureAwait(false);
    }
}
