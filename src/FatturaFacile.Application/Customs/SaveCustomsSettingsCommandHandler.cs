// <copyright file="SaveCustomsSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="SaveCustomsSettingsCommand"/>: a company has one row of settings.</summary>
/// <param name="settings">The settings.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCustomsSettingsCommandHandler(
    IRepository<CustomsSettings> settings,
    IRepository<LedgerAccount> accounts,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveCustomsSettingsCommand, CustomsSettingsDto>
{
    /// <inheritdoc/>
    public Task<CustomsSettingsDto> Handle(SaveCustomsSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CustomsSettings target, SaveCustomsSettingsCommand request)
    {
        target.Channel = request.Channel.Or(target.Channel) ?? target.Channel;
        target.AutoRetrieve = request.AutoRetrieve.Or(target.AutoRetrieve) ?? target.AutoRetrieve;
        target.TraderIdentificationNumber = request.TraderIdentificationNumber.Or(target.TraderIdentificationNumber);
        target.DeclarantNumber = request.DeclarantNumber.Or(target.DeclarantNumber);
        target.DeclarantName = request.DeclarantName.Or(target.DeclarantName);
        target.DeclarantStreet = request.DeclarantStreet.Or(target.DeclarantStreet);
        target.DeclarantPostalCode = request.DeclarantPostalCode.Or(target.DeclarantPostalCode);
        target.DeclarantCity = request.DeclarantCity.Or(target.DeclarantCity);
        target.DeclarantCountry = request.DeclarantCountry.Or(target.DeclarantCountry);
        target.CustomsAccount = request.CustomsAccount.Or(target.CustomsAccount);
        target.VatAccount = request.VatAccount.Or(target.VatAccount);
        target.VatNumber = request.VatNumber.Or(target.VatNumber);
        target.ReceiptRole = request.ReceiptRole.Or(target.ReceiptRole);
        target.DutyExpenseAccountId = request.DutyExpenseAccountId.Or(target.DutyExpenseAccountId);
        target.CustomsPayableAccountId = request.CustomsPayableAccountId.Or(target.CustomsPayableAccountId);
        target.ImportVatAccountId = request.ImportVatAccountId.Or(target.ImportVatAccountId);
    }

    private async Task<CustomsSettingsDto> HandleCoreAsync(SaveCustomsSettingsCommand request, CancellationToken cancellationToken)
    {
        await RequireAccountAsync("duty_expense_account_id", request.DutyExpenseAccountId, cancellationToken).ConfigureAwait(false);
        await RequireAccountAsync("customs_payable_account_id", request.CustomsPayableAccountId, cancellationToken).ConfigureAwait(false);
        await RequireAccountAsync("import_vat_account_id", request.ImportVatAccountId, cancellationToken).ConfigureAwait(false);

        var found = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var row = found.Count == 0 ? null : await settings.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            row = new CustomsSettings();
            Apply(row, request);
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            Apply(row, request);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomsSettingsDto>(row);
    }

    private async Task RequireAccountAsync(string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        if (value.Value is { } id && !await accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference(field);
        }
    }
}
