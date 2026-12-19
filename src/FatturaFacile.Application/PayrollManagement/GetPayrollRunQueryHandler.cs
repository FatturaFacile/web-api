// <copyright file="GetPayrollRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayrollRunQuery"/>.</summary>
/// <param name="runs">The shared steps of the run routes.</param>
/// <param name="presenter">The presenter of the runs.</param>
public sealed class GetPayrollRunQueryHandler(PayrollRuns runs, PayrollRunPresenter presenter) : IRequestHandler<GetPayrollRunQuery, PayrollRunDto>
{
    /// <inheritdoc/>
    public Task<PayrollRunDto> Handle(GetPayrollRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollRunDto> HandleCoreAsync(GetPayrollRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([run], detail: true, cancellationToken).ConfigureAwait(false))[run.Id];
    }
}
