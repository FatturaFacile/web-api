// <copyright file="EvaluateCashForecastDeficitsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Handles <see cref="EvaluateCashForecastDeficitsCommand"/>.
/// </summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EvaluateCashForecastDeficitsCommandHandler(IRepository<CashForecast> forecasts, IRepository<CashForecastLine> lines, IUnitOfWork unitOfWork)
    : IRequestHandler<EvaluateCashForecastDeficitsCommand, CashForecastDeficitDto>
{
    /// <inheritdoc/>
    public Task<CashForecastDeficitDto> Handle(EvaluateCashForecastDeficitsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CashForecastDeficitDto> HandleCoreAsync(EvaluateCashForecastDeficitsCommand command, CancellationToken cancellationToken)
    {
        var forecast = await forecasts.GetByIdAsync(command.ForecastId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.CashForecastNotFound();
        var rows = await lines.ListAsync(l => l.CashForecastId == forecast.Id, cancellationToken).ConfigureAwait(false);
        CashForecastEvaluator.Evaluate(forecast, rows);
        forecasts.Update(forecast);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CashForecastPresenter.PresentDeficit(forecast);
    }
}
