// <copyright file="GetPayrollF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayrollF24Query"/>.</summary>
/// <param name="filings">The payroll filings.</param>
public sealed class GetPayrollF24QueryHandler(PayrollFilings filings) : IRequestHandler<GetPayrollF24Query, PayrollFilingDto>
{
    /// <inheritdoc/>
    public Task<PayrollFilingDto> Handle(GetPayrollF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollFilingDto> HandleCoreAsync(GetPayrollF24Query request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var month = request.Month!.Value;
        var employees = await filings.CollectAsync(year, month, month, canton: null, cancellationToken).ConfigureAwait(false);
        return PayrollFilings.Build(PayrollFilingKinds.F24, year, month, version: null, employees);
    }
}
