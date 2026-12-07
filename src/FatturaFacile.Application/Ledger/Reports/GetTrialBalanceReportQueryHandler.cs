// <copyright file="GetTrialBalanceReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Handles <see cref="GetTrialBalanceReportQuery"/>.
/// </summary>
/// <param name="service">The trial balance service.</param>
public sealed class GetTrialBalanceReportQueryHandler(TrialBalanceReportService service) : IRequestHandler<GetTrialBalanceReportQuery, TrialBalanceReportDto>
{
    /// <inheritdoc/>
    public Task<TrialBalanceReportDto> Handle(GetTrialBalanceReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.BuildAsync(request, cancellationToken);
    }
}
