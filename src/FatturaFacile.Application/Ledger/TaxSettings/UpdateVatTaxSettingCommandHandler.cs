// <copyright file="UpdateVatTaxSettingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettings;

/// <summary>
/// Handles <see cref="UpdateVatTaxSettingCommand"/> (Laravel "VatTaxSettingController@update"): needs an accounting role in the
/// tenant, creates the setting on the first update and changes the fields that are present. An explicit null on a field that
/// always has a value (regime, Swiss basis, pro-rata, advance, carry-over) restores its default; Laravel fails with a database error.
/// </summary>
/// <param name="settings">The VAT settings repository.</param>
/// <param name="access">The accounting access check.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateVatTaxSettingCommandHandler(IRepository<VatTaxSetting> settings, LedgerAccountingAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateVatTaxSettingCommand, VatTaxSettingDto>
{
    /// <inheritdoc/>
    public Task<VatTaxSettingDto> Handle(UpdateVatTaxSettingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static T Chosen<T>(Optional<T?> value, T current)
        where T : struct => value.HasValue ? value.Value ?? current : current;

    private static string ChosenText(Optional<string?> value, string current, string fallback) =>
        value.HasValue ? value.Value ?? fallback : current;

    private static IReadOnlyList<string> ChosenIds(Optional<IReadOnlyList<string>?> value, IReadOnlyList<string> current) =>
        value.HasValue ? [.. (value.Value ?? []).Select(id => Guid.ParseExact(id, "D").ToString())] : current;

    private static VatTaxSettingValues Merge(UpdateVatTaxSettingCommand command, VatTaxSettingValues current) => current with
    {
        Periodicity = command.Periodicity.HasValue ? command.Periodicity.Value : current.Periodicity,
        Regime = ChosenText(command.Regime, current.Regime, VatPeriodicities.RegimeEffective),
        SssRate1 = command.SssRate1.HasValue ? command.SssRate1.Value : current.SssRate1,
        SssRate2 = command.SssRate2.HasValue ? command.SssRate2.Value : current.SssRate2,
        FlatTaxRatesJson = command.FlatTaxRates.HasValue ? command.FlatTaxRates.Value?.GetRawText() : current.FlatTaxRatesJson,
        FlatRateAdjustmentAccountId = command.FlatRateAdjustmentAccountId.HasValue ? command.FlatRateAdjustmentAccountId.Value : current.FlatRateAdjustmentAccountId,
        AcquisitionTaxAccountId = command.AcquisitionTaxAccountId.HasValue ? command.AcquisitionTaxAccountId.Value : current.AcquisitionTaxAccountId,
        OutputVatAccountIds = ChosenIds(command.OutputVatAccountIds, current.OutputVatAccountIds),
        InputVatAccountIds = ChosenIds(command.InputVatAccountIds, current.InputVatAccountIds),
        SettlementAccountId = command.SettlementAccountId.HasValue ? command.SettlementAccountId.Value : current.SettlementAccountId,
        InterestExpenseAccountId = command.InterestExpenseAccountId.HasValue ? command.InterestExpenseAccountId.Value : current.InterestExpenseAccountId,
        DeclarantTaxCode = command.DeclarantTaxCode.HasValue ? command.DeclarantTaxCode.Value : current.DeclarantTaxCode,
        DeclarantRoleCode = command.DeclarantRoleCode.HasValue ? command.DeclarantRoleCode.Value : current.DeclarantRoleCode,
        CarryOverBelowMinimum = command.CarryOverBelowMinimum.HasValue ? command.CarryOverBelowMinimum.Value ?? true : current.CarryOverBelowMinimum,
        MwstBasis = ChosenText(command.MwstBasis, current.MwstBasis, VatPeriodicities.BasisAgreed),
        LipeProrataPercent = command.LipeProrataPercent.HasValue ? command.LipeProrataPercent.Value ?? VatTaxSetting.DefaultProrata : current.LipeProrataPercent,
        LipeAdvanceAmount = Chosen(command.LipeAdvanceAmount, current.LipeAdvanceAmount),
    };

    private async Task<VatTaxSettingDto> HandleCoreAsync(UpdateVatTaxSettingCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var existing = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var setting = existing ?? new VatTaxSetting();
        setting.Apply(Merge(command, setting.ToValues()));
        if (existing is null)
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return VatTaxSettingPresenter.ToDto(setting);
    }
}
