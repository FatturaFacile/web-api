// <copyright file="UpdateLedgerSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// Validates <see cref="UpdateLedgerSettingsCommand"/> with the rules of Laravel "UpdateLedgerSettingsRequest".
/// </summary>
public sealed class UpdateLedgerSettingsCommandValidator : AbstractValidator<UpdateLedgerSettingsCommand>
{
    private readonly IRepository<LedgerAccount> _accounts;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateLedgerSettingsCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The account repository.</param>
    public UpdateLedgerSettingsCommandValidator(IRepository<LedgerAccount> accounts)
    {
        _accounts = accounts;

        _ = When(c => c.HasUnknownPostingRoles, () =>
            RuleFor(c => c.PostingAccounts)
                .Must(_ => false)
                .WithMessage("The posting accounts field must be an array.")
                .OverridePropertyName("posting_accounts"));
        _ = When(c => c.PostingAccounts.Value is not null, () =>
            RuleFor(c => c.PostingAccounts.Value)
                .CustomAsync(ValidatePostingAccountsAsync));
        Boolean(c => c.ManualJournalApprovalRequired, "manual_journal_approval_required");
        Boolean(c => c.EnforceSwissImparityPrinciple, "enforce_swiss_imparity_principle");

        _ = When(c => c.ManualJournalApprovalThreshold.Value is not null, () =>
            RuleFor(c => c.ManualJournalApprovalThreshold.Value)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The manual journal approval threshold field must be at least 0.")
                .LessThanOrEqualTo(LedgerSetting.MaxThreshold)
                .WithMessage("The manual journal approval threshold field must not be greater than 99999999999.")
                .OverridePropertyName("manual_journal_approval_threshold"));
        _ = When(c => c.FxUnrealisedGainProvisionAccountId.Value is not null, () =>
            RuleFor(c => c.FxUnrealisedGainProvisionAccountId.Value)
                .MustAsync(AccountExistsAsync)
                .WithMessage("The selected fx unrealised gain provision account id is invalid.")
                .OverridePropertyName("fx_unrealised_gain_provision_account_id"));
        _ = When(c => c.UnrealisedGainTreatment.Value is not null, () =>
            RuleFor(c => c.UnrealisedGainTreatment.Value)
                .Must(UnrealisedGainTreatments.IsValid)
                .WithMessage("The selected unrealised gain treatment is invalid.")
                .OverridePropertyName("unrealised_gain_treatment"));
    }

    private void Boolean(Func<UpdateLedgerSettingsCommand, Messaging.Optional<bool?>> accessor, string name)
    {
        _ = When(c => accessor(c).HasValue && accessor(c).Value is null, () =>
            RuleFor(c => accessor(c).Value)
                .Must(_ => false)
                .WithMessage($"The {name.Replace('_', ' ')} field must be true or false.")
                .OverridePropertyName(name));
    }

    private async Task ValidatePostingAccountsAsync(IReadOnlyDictionary<string, Guid?>? postingAccounts, ValidationContext<UpdateLedgerSettingsCommand> context, CancellationToken cancellationToken)
    {
        foreach (var (role, accountId) in postingAccounts!)
        {
            if (accountId is { } id && !await AccountExistsAsync(id, cancellationToken).ConfigureAwait(false))
            {
                var key = "posting_accounts." + role;
                context.AddFailure(key, string.Format(CultureInfo.InvariantCulture, "The selected {0} is invalid.", key));
            }
        }
    }

    private Task<bool> AccountExistsAsync(Guid? accountId, CancellationToken cancellationToken) =>
        _accounts.AnyAsync(a => a.Id == accountId, cancellationToken);
}
