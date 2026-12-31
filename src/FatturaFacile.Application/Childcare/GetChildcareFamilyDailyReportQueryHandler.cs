// <copyright file="GetChildcareFamilyDailyReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="GetChildcareFamilyDailyReportQuery"/>.</summary>
/// <param name="family">The family behind the token.</param>
/// <param name="reports">The daily report builder.</param>
public sealed class GetChildcareFamilyDailyReportQueryHandler(
    ChildcareFamilyAccess family,
    ChildcareDailyReportBuilder reports)
    : IRequestHandler<GetChildcareFamilyDailyReportQuery, ChildcareDailyReportDto>
{
    /// <inheritdoc/>
    public Task<ChildcareDailyReportDto> Handle(GetChildcareFamilyDailyReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareDailyReportDto> HandleCoreAsync(GetChildcareFamilyDailyReportQuery request, CancellationToken cancellationToken)
    {
        var guardian = await family.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var child = await family.ChildAsync(guardian.Id, request.ChildId, cancellationToken).ConfigureAwait(false);
        _ = ChildcareDateRules.TryParse(request.Date, out var day);
        return await reports.BuildAsync(child.Id, day, cancellationToken).ConfigureAwait(false);
    }
}
