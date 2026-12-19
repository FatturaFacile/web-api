// <copyright file="GetUniEmensQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetUniEmensQuery"/>.</summary>
/// <param name="filings">The payroll filings.</param>
public sealed class GetUniEmensQueryHandler(PayrollFilings filings) : IRequestHandler<GetUniEmensQuery, PayrollFilingDto>
{
    /// <inheritdoc/>
    public Task<PayrollFilingDto> Handle(GetUniEmensQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollFilingDto> HandleCoreAsync(GetUniEmensQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var month = request.Month!.Value;
        var employees = await filings.CollectAsync(year, month, month, canton: null, cancellationToken).ConfigureAwait(false);
        return PayrollFilings.Build(PayrollFilingKinds.UniEmens, year, month, version: null, employees);
    }
}
