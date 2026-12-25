// <copyright file="UpdateAccountingSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="UpdateAccountingSettingsCommand"/>: an account is of the company or shared, never of a sibling company.</summary>
/// <param name="access">The access rules.</param>
/// <param name="settings">The accounting settings.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="companyScope">The company scope.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateAccountingSettingsCommandHandler(CorporateAccess access, IRepository<CompanyAccountingSetting> settings, IRepository<LedgerAccount> accounts, ICompanyBranchProvider companyScope, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateAccountingSettingsCommand, CompanyAccountingSettingDto>
{
    /// <inheritdoc/>
    public Task<CompanyAccountingSettingDto> Handle(UpdateAccountingSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <summary>The company filter is lifted: the accounts to check are those of the addressed company, whatever company is active.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="sent">The accounts of the request, by field name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="RequestValidationException">An account is not of the company.</exception>
    private async Task EnsureAccountsAsync(Guid companyId, IReadOnlyList<(string Field, Optional<Guid?> Account)> sent, CancellationToken cancellationToken)
    {
        var active = companyScope.ActiveCompanyId;
        var allowed = companyScope.AllowedCompanyIds;
        companyScope.SetCompanyScope(activeCompanyId: null, allowedCompanyIds: null);
        try
        {
            var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
            foreach (var (field, account) in sent)
            {
                if (account.Value is { } id
                    && !await accounts.AnyAsync(a => a.Id == id && (a.CompanyId == null || a.CompanyId == companyId), cancellationToken).ConfigureAwait(false))
                {
                    errors[field] = ["The selected " + field.Replace('_', ' ') + " is invalid."];
                }
            }

            if (errors.Count > 0)
            {
                throw new RequestValidationException(errors);
            }
        }
        finally
        {
            companyScope.SetCompanyScope(active, allowed);
        }
    }

    private async Task<CompanyAccountingSettingDto> HandleCoreAsync(UpdateAccountingSettingsCommand request, CancellationToken cancellationToken)
    {
        var company = await access.RequireCompanyAsync(request.CompanyId, CompanyPermissions.CompaniesManage, cancellationToken).ConfigureAwait(false);
        await EnsureAccountsAsync(
            company.Id,
            [
            ("ic_receivable_account_id", request.IcReceivableAccountId),
            ("ic_payable_account_id", request.IcPayableAccountId),
            ("ic_revenue_account_id", request.IcRevenueAccountId),
            ("ic_expense_account_id", request.IcExpenseAccountId),
            ("vat_payable_account_id", request.VatPayableAccountId),
            ("vat_receivable_account_id", request.VatReceivableAccountId),
            ],
            cancellationToken).ConfigureAwait(false);

        var rows = await settings.ListAsync(s => s.CompanyId == company.Id, cancellationToken).ConfigureAwait(false);
        var setting = rows.Count > 0 ? rows[0] : new CompanyAccountingSetting { CompanyId = company.Id };
        setting.IcReceivableAccountId = request.IcReceivableAccountId.Or(setting.IcReceivableAccountId);
        setting.IcPayableAccountId = request.IcPayableAccountId.Or(setting.IcPayableAccountId);
        setting.IcRevenueAccountId = request.IcRevenueAccountId.Or(setting.IcRevenueAccountId);
        setting.IcExpenseAccountId = request.IcExpenseAccountId.Or(setting.IcExpenseAccountId);
        setting.VatPayableAccountId = request.VatPayableAccountId.Or(setting.VatPayableAccountId);
        setting.VatReceivableAccountId = request.VatReceivableAccountId.Or(setting.VatReceivableAccountId);
        if (rows.Count > 0)
        {
            settings.Update(setting);
        }
        else
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CompanyAccountingSettingDto>(setting);
    }
}
