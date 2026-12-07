// <copyright file="SaveSwissVatConfigCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Handles <see cref="SaveSwissVatConfigCommand"/>: merges the fields that were sent onto the stored configuration (or onto the
/// defaults on the first save) and stores the result.
/// </summary>
/// <param name="provider">The configuration provider.</param>
/// <param name="configs">The configuration repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSwissVatConfigCommandHandler(SwissVatConfigProvider provider, IRepository<SwissVatConfig> configs, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveSwissVatConfigCommand, SwissVatSettingsDto>
{
    /// <inheritdoc/>
    public Task<SwissVatSettingsDto> Handle(SaveSwissVatConfigCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SwissVatConfigValues Merge(SwissVatConfigValues current, SaveSwissVatConfigCommand command)
    {
        var defaults = SwissVatConfigValues.Defaults;
        return current with
        {
            UidMwst = command.UidMwst.Or(current.UidMwst),
            AccountingMethod = command.AccountingMethod.Or(current.AccountingMethod) ?? current.AccountingMethod,
            ConsiderationBasis = command.ConsiderationBasis.Or(current.ConsiderationBasis) ?? current.ConsiderationBasis,
            ReportingFrequency = command.ReportingFrequency.Or(current.ReportingFrequency) ?? current.ReportingFrequency,
            SssRatePrimary = command.SssRatePrimary.Or(current.SssRatePrimary),
            SssRateSecondary = command.SssRateSecondary.Or(current.SssRateSecondary),
            SssSectorPrimary = command.SssSectorPrimary.Or(current.SssSectorPrimary),
            SssSectorSecondary = command.SssSectorSecondary.Or(current.SssSectorSecondary),
            RoundingMode = command.RoundingMode.Or(current.RoundingMode) ?? defaults.RoundingMode,
            AutoDetectBezugsteuer = command.AutoDetectBezugsteuer.Or(current.AutoDetectBezugsteuer) ?? defaults.AutoDetectBezugsteuer,
            BezugsteuerThresholdChf = command.BezugsteuerThresholdChf.Or(current.BezugsteuerThresholdChf) ?? defaults.BezugsteuerThresholdChf,
            DefaultCurrency = command.DefaultCurrency.Or(current.DefaultCurrency) ?? defaults.DefaultCurrency,
            Canton = command.Canton.Or(current.Canton),
            GlAccountsJson = command.GlAccounts.HasValue ? command.GlAccounts.Value?.GetRawText() : current.GlAccountsJson,
        };
    }

    private async Task<SwissVatSettingsDto> HandleCoreAsync(SaveSwissVatConfigCommand command, CancellationToken cancellationToken)
    {
        var stored = await provider.FindAsync(cancellationToken).ConfigureAwait(false);
        var merged = Merge(stored?.ToValues() ?? SwissVatConfigValues.Defaults, command);
        SwissVatConfig config;
        if (stored is null)
        {
            config = new SwissVatConfig(merged);
            await configs.AddAsync(config, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            config = stored;
            config.Revise(merged);
            configs.Update(config);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatSettingsDto.From(config);
    }
}
