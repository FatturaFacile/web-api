// <copyright file="GetYearEndReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetYearEndReportQuery"/>.</summary>
/// <param name="filings">The collector of the closed payslips.</param>
public sealed class GetYearEndReportQueryHandler(PayrollFilings filings) : IRequestHandler<GetYearEndReportQuery, PayrollYearEndDto>
{
    /// <inheritdoc/>
    public Task<PayrollYearEndDto> Handle(GetYearEndReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollYearEndDto> HandleCoreAsync(GetYearEndReportQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        return new PayrollYearEndDto { Year = year, Employees = await filings.CollectAsync(year, 1, 12, canton: null, cancellationToken).ConfigureAwait(false) };
    }
}
