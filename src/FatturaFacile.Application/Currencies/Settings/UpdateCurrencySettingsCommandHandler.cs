// <copyright file="UpdateCurrencySettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>
/// Handles <see cref="UpdateCurrencySettingsCommand"/> (Laravel "UpdateCurrencySettingsHandler"). The functional currency is always
/// active; a currency with open items or balances cannot be deactivated; a Swiss company keeps its VAT rate method for three months.
/// </summary>
/// <param name="settings">The stored settings.</param>
/// <param name="ledgerAccounts">The ledger accounts.</param>
/// <param name="reader">The settings reader.</param>
/// <param name="usage">The currency usage checker.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCurrencySettingsCommandHandler(
    IRepository<CurrencySetting> settings,
    IRepository<LedgerAccount> ledgerAccounts,
    CurrencySettingsReader reader,
    CurrencyUsageChecker usage,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCurrencySettingsCommand, CurrencySettingsDto>
{
    /// <inheritdoc/>
    public Task<CurrencySettingsDto> Handle(UpdateCurrencySettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task AssertAccountAsync(Guid? id, string field, CancellationToken cancellationToken)
    {
        if (id is { } accountId && (await ledgerAccounts.ListAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false)).Count == 0)
        {
            throw CurrencyErrors.AccountNotFound(field);
        }
    }

    private async Task<CurrencySettingsDto> HandleCoreAsync(UpdateCurrencySettingsCommand request, CancellationToken cancellationToken)
    {
        var current = await reader.EffectiveAsync(cancellationToken).ConfigureAwait(false);
        var active = request.ActiveCurrencies!
            .Append(current.FunctionalCurrency)
            .Select(c => c.ToUpperInvariant())
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
        var blocked = await usage.InUseAsync([.. current.ActiveCurrencies.Where(c => !active.Contains(c, StringComparer.Ordinal))], cancellationToken).ConfigureAwait(false);
        if (blocked.Count > 0)
        {
            throw CurrencyErrors.CurrencyInUse(blocked);
        }

        await AssertAccountAsync(request.UnrealizedGainAccountId, "revaluation_accounts.unrealized_gain", cancellationToken).ConfigureAwait(false);
        await AssertAccountAsync(request.UnrealizedLossAccountId, "revaluation_accounts.unrealized_loss", cancellationToken).ConfigureAwait(false);
        await AssertAccountAsync(request.UnrealizedGainProvisionAccountId, "revaluation_accounts.unrealized_gain_provision", cancellationToken).ConfigureAwait(false);

        var method = request.VatRateMethod ?? current.VatRateMethod;
        if (!CurrencyVatPolicy.AllowedMethods(current.Country).Contains(method, StringComparer.Ordinal))
        {
            throw CurrencyErrors.VatMethodNotAllowed(current.Country);
        }

        var existing = await reader.FindAsync(cancellationToken).ConfigureAwait(false);
        var changed = !string.Equals(method, existing?.VatRateMethod ?? current.VatRateMethod, StringComparison.Ordinal);
        var now = clock.UtcNow;
        if (changed && !CurrencyVatPolicy.CanChange(current.Country, existing?.VatMethodChangedAt, now))
        {
            throw CurrencyErrors.VatMethodLocked();
        }

        var setting = existing ?? new CurrencySetting();
        setting.ActiveCurrencies = active;
        setting.AlertThresholdPercent = request.AlertThresholdPercent;
        setting.UnrealizedGainTreatment = request.UnrealizedGainTreatment!;
        setting.VatRateMethod = method;
        setting.VatMethodChangedAt = changed || existing is null ? now : existing.VatMethodChangedAt;
        setting.UnrealizedGainAccountId = request.UnrealizedGainAccountId;
        setting.UnrealizedLossAccountId = request.UnrealizedLossAccountId;
        setting.UnrealizedGainProvisionAccountId = request.UnrealizedGainProvisionAccountId;
        if (existing is null)
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CurrencySettingsDto.From(await reader.EffectiveAsync(cancellationToken).ConfigureAwait(false));
    }
}
