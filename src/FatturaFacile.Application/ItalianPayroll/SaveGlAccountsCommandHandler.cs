// <copyright file="SaveGlAccountsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Handles <see cref="SaveGlAccountsCommand"/>.</summary>
/// <param name="settings">The ledger accounts of the roles.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="tenant">The current company.</param>
public sealed class SaveGlAccountsCommandHandler(IRepository<ItalianPayrollGlAccountSetting> settings, IRepository<LedgerAccount> accounts, ITenantProvider tenant)
    : IRequestHandler<SaveGlAccountsCommand, IReadOnlyDictionary<string, Guid>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, Guid>> Handle(SaveGlAccountsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, Guid>> HandleCoreAsync(SaveGlAccountsCommand request, CancellationToken cancellationToken)
    {
        var items = request.Accounts!;
        for (var index = 0; index < items.Count; index++)
        {
            var id = items[index].AccountId!.Value;
            if (!await accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
            {
                var key = ItalianPayrollRules.ItemKey("accounts", index, "account_id");
                throw RequestValidationException.ForField(key, $"The selected {ItalianPayrollRules.Label(key)} is invalid.");
            }
        }

        var rows = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToList();
        foreach (var input in items)
        {
            var row = rows.Find(s => string.Equals(s.Role, input.Role, StringComparison.Ordinal));
            if (row is null)
            {
                row = new ItalianPayrollGlAccountSetting { Role = input.Role!, AccountId = input.AccountId!.Value };
                row.AssignTenant(tenant.TenantId);
                await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
                rows.Add(row);
            }
            else
            {
                row.AccountId = input.AccountId!.Value;
                settings.Update(row);
            }
        }

        return rows.OrderBy(s => s.Role, StringComparer.Ordinal).ToDictionary(s => s.Role, s => s.AccountId, StringComparer.Ordinal);
    }
}
