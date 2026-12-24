// <copyright file="SaveSelfInvoiceSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="SaveSelfInvoiceSettingsCommand"/>: the first save creates the row of the company.</summary>
/// <param name="settingsReader">The settings.</param>
/// <param name="settings">The settings repository.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSelfInvoiceSettingsCommandHandler(SelfInvoiceSettingsReader settingsReader, IRepository<SelfInvoiceSetting> settings, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveSelfInvoiceSettingsCommand, SelfInvoiceSettingDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceSettingDto> Handle(SaveSelfInvoiceSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SelfInvoiceSettingDto> HandleCoreAsync(SaveSelfInvoiceSettingsCommand request, CancellationToken cancellationToken)
    {
        var stored = await settingsReader.FindAsync(cancellationToken).ConfigureAwait(false);
        var setting = stored ?? new SelfInvoiceSetting();
        setting.AutoGenerateMode = request.AutoGenerateMode.Or(fallback: null) ?? setting.AutoGenerateMode;
        setting.AutoPostVatRegisters = request.AutoPostVatRegisters.Or(fallback: null) ?? setting.AutoPostVatRegisters;
        setting.AutoPostJournal = request.AutoPostJournal.Or(fallback: null) ?? setting.AutoPostJournal;
        setting.SalesVatSectionCode = request.SalesVatSectionCode.Or(fallback: null) ?? setting.SalesVatSectionCode;
        setting.PurchaseVatSectionCode = request.PurchaseVatSectionCode.Or(fallback: null) ?? setting.PurchaseVatSectionCode;
        setting.NumberingPrefix = request.NumberingPrefix.Or(fallback: null) ?? setting.NumberingPrefix;
        setting.NumberingPadding = request.NumberingPadding.Or(fallback: null) ?? setting.NumberingPadding;
        setting.DefaultRecipientCode = request.DefaultRecipientCode.Or(fallback: null)?.ToUpperInvariant() ?? setting.DefaultRecipientCode;
        setting.UseTenantSdiCode = request.UseTenantSdiCode.Or(fallback: null) ?? setting.UseTenantSdiCode;
        setting.SignatureFormat = request.SignatureFormat.Or(fallback: null) ?? setting.SignatureFormat;
        setting.ClearingAccountId = request.ClearingAccountId.HasValue ? request.ClearingAccountId.Value : setting.ClearingAccountId;
        setting.NonDeductibleAccountId = request.NonDeductibleAccountId.HasValue ? request.NonDeductibleAccountId.Value : setting.NonDeductibleAccountId;
        if (stored is null)
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SelfInvoiceSettingDto>(setting);
    }
}
