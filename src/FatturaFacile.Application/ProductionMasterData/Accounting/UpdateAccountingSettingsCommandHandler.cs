// <copyright file="UpdateAccountingSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Accounting;

/// <summary>Changes the account codes; only owners and administrators may.</summary>
/// <param name="access">The access rules.</param>
/// <param name="settings">The chosen codes.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateAccountingSettingsCommandHandler(
    ManufacturingApprovalAccess access,
    IRepository<ManufacturingAccountSetting> settings,
    ManufacturingAccounts accounts,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateAccountingSettingsCommand, AccountingSettingsDto>
{
    /// <inheritdoc/>
    public Task<AccountingSettingsDto> Handle(UpdateAccountingSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccountingSettingsDto> HandleCoreAsync(UpdateAccountingSettingsCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAdministratorAsync(cancellationToken).ConfigureAwait(false);
        var rows = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Role, StringComparer.Ordinal);
        foreach (var (role, sent) in request.Codes.Where(c => c.Value.HasValue))
        {
            var row = rows.GetValueOrDefault(role);
            if (string.IsNullOrEmpty(sent.Value))
            {
                if (row is not null)
                {
                    settings.Remove(row);
                }
            }
            else if (row is null)
            {
                await settings.AddAsync(new ManufacturingAccountSetting { Role = role, AccountCode = sent.Value }, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                row.AccountCode = sent.Value;
                settings.Update(row);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await accounts.ReadAsync(cancellationToken).ConfigureAwait(false);
    }
}
