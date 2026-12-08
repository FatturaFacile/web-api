// <copyright file="UpdateLedgerSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// Handles <see cref="UpdateLedgerSettingsCommand"/> (Laravel "LedgerSettingsService::update"): binds the posting roles to accounts
/// of an accepted type and changes the policy, then returns the settings as they are now.
/// </summary>
/// <param name="defaults">The default posting account repository.</param>
/// <param name="settings">The ledger settings repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="composer">The settings composer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateLedgerSettingsCommandHandler(
    IRepository<DefaultPostingAccount> defaults,
    IRepository<LedgerSetting> settings,
    IRepository<LedgerAccount> accounts,
    LedgerSettingsComposer composer,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateLedgerSettingsCommand, LedgerSettingsDto>
{
    /// <inheritdoc/>
    public Task<LedgerSettingsDto> Handle(UpdateLedgerSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerSettingsDto> HandleCoreAsync(UpdateLedgerSettingsCommand command, CancellationToken cancellationToken)
    {
        foreach (var (role, accountId) in command.PostingAccounts.Value ?? new Dictionary<string, Guid?>(StringComparer.Ordinal))
        {
            await BindRoleAsync(role, accountId, cancellationToken).ConfigureAwait(false);
        }

        if (command.HasPolicyChange)
        {
            await ChangePolicyAsync(command, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await composer.ComposeAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task BindRoleAsync(string role, Guid? accountId, CancellationToken cancellationToken)
    {
        var existing = (await defaults.ListAsync(d => d.Role == role, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (accountId is not { } id)
        {
            if (existing is not null)
            {
                defaults.Remove(existing);
            }

            return;
        }

        var account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        var allowed = PostingAccountRoles.AllowedAccountTypes(role);
        if (account is null || !allowed.Contains(account.AccountType, StringComparer.Ordinal))
        {
            throw LedgerSettingsErrors.PostingAccountType(role, allowed);
        }

        if (existing is null)
        {
            await defaults.AddAsync(new DefaultPostingAccount(role, account.Id), cancellationToken).ConfigureAwait(false);
        }
        else
        {
            existing.Replace(account.Id);
            defaults.Update(existing);
        }
    }

    private async Task ChangePolicyAsync(UpdateLedgerSettingsCommand command, CancellationToken cancellationToken)
    {
        var existing = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var setting = existing ?? new LedgerSetting();
        if (command.ManualJournalApprovalRequired.HasValue)
        {
            setting.SetApprovalRequired(command.ManualJournalApprovalRequired.Value ?? false);
        }

        if (command.ManualJournalApprovalThreshold.HasValue)
        {
            setting.SetApprovalThreshold(command.ManualJournalApprovalThreshold.Value);
        }

        if (command.FxUnrealisedGainProvisionAccountId.HasValue)
        {
            await ChangeProvisionAccountAsync(setting, command.FxUnrealisedGainProvisionAccountId.Value, cancellationToken).ConfigureAwait(false);
        }

        if (command.EnforceSwissImparityPrinciple.HasValue)
        {
            setting.SetEnforceImparity(command.EnforceSwissImparityPrinciple.Value ?? false);
        }

        if (command.UnrealisedGainTreatment.HasValue)
        {
            setting.SetGainTreatment(command.UnrealisedGainTreatment.Value);
        }

        if (existing is null)
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }
    }

    private async Task ChangeProvisionAccountAsync(LedgerSetting setting, Guid? accountId, CancellationToken cancellationToken)
    {
        if (accountId is { } id)
        {
            var account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            var allowed = PostingAccountRoles.AllowedAccountTypes(PostingAccountRoles.FxUnrealisedGainProvision);
            if (account is null || !allowed.Contains(account.AccountType, StringComparer.Ordinal))
            {
                throw LedgerSettingsErrors.FxProvisionAccountType(allowed);
            }
        }

        setting.SetFxProvisionAccount(accountId);
    }
}
