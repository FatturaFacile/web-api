// <copyright file="UpdateSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Settings;

/// <summary>Handles <see cref="UpdateSettingsCommand"/>.</summary>
/// <param name="reader">The settings reader.</param>
/// <param name="settings">The settings rows.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateSettingsCommandHandler(LiquiditySettingsReader reader, IRepository<LiquiditySettings> settings, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateSettingsCommand, LiquiditySettingsDto>
{
    /// <inheritdoc/>
    public Task<LiquiditySettingsDto> Handle(UpdateSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LiquiditySettingsDto> HandleCoreAsync(UpdateSettingsCommand request, CancellationToken cancellationToken)
    {
        var stored = await reader.StoredAsync(cancellationToken).ConfigureAwait(false);
        var row = stored ?? new LiquiditySettings();
        row.Jurisdiction = request.Jurisdiction.Value!;
        row.ShareCapital = LiquidityFormat.Round2(request.ShareCapital.Value);
        row.LegalMinimumCapital = LiquidityFormat.Round2(request.LegalMinimumCapital.Value);
        row.MinimumLiquidity = LiquidityFormat.Round2(request.MinimumLiquidity.Value!.Value);
        row.DscrCriticalThreshold = LiquidityFormat.Round2(request.DscrCriticalThreshold.Value!.Value);
        row.DscrWarningThreshold = LiquidityFormat.Round2(request.DscrWarningThreshold.Value!.Value);
        row.MaxPfnEbitda = LiquidityFormat.Round2(request.MaxPfnEbitda.Value!.Value);
        row.EbitdaOverride = LiquidityFormat.Round2(request.EbitdaOverride.Value);
        row.NetEquityOverride = LiquidityFormat.Round2(request.NetEquityOverride.Value);
        row.AlertCooldownHours = request.AlertCooldownHours.Value!.Value;
        row.NotifyEmailsJson = LiquidityFormat.EmailsJson(request.NotifyEmails.Value ?? []);
        row.EmailAlertsEnabled = request.EmailAlertsEnabled.Value!.Value;
        row.CollectionBehaviorDays = request.CollectionBehaviorDays.Value!.Value;
        row.PayrollMonthlyOverride = LiquidityFormat.Round2(request.PayrollMonthlyOverride.Value);
        row.PayrollPayDay = request.PayrollPayDay.Value!.Value;
        row.TaxMonthlyEstimate = LiquidityFormat.Round2(request.TaxMonthlyEstimate.Value);
        if (stored is null)
        {
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LiquiditySettingsDto>(row);
    }
}
