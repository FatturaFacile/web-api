// <copyright file="LockCrmForecastCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Handles <see cref="LockCrmForecastCommand"/>.</summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LockCrmForecastCommandHandler(IRepository<CrmSalesForecast> forecasts, CrmLeadAudit audit, IUnitOfWork unitOfWork)
    : IRequestHandler<LockCrmForecastCommand, CrmForecastDto>
{
    /// <inheritdoc/>
    public Task<CrmForecastDto> Handle(LockCrmForecastCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmForecastDto> HandleCoreAsync(LockCrmForecastCommand request, CancellationToken cancellationToken)
    {
        var forecast = await forecasts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmSalesForecast), request.Id);
        if (!string.Equals(forecast.Status, "locked", StringComparison.Ordinal))
        {
            forecast.Status = "locked";
            forecasts.Update(forecast);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await audit.RecordAsync("CRM_FORECAST_LOCKED", nameof(CrmSalesForecast), forecast.Id, details: null, cancellationToken).ConfigureAwait(false);
        }

        return CrmForecastDto.From(forecast);
    }
}
