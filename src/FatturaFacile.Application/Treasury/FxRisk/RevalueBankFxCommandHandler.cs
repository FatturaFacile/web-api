// <copyright file="RevalueBankFxCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>Handles <see cref="RevalueBankFxCommand"/>: every active bank account in a foreign currency.</summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="service">The revaluation service.</param>
/// <param name="accountingCurrency">The accounting currency.</param>
public sealed class RevalueBankFxCommandHandler(IRepository<BankAccount> bankAccounts, BankFxRevaluationService service, AccountingCurrency accountingCurrency)
    : IRequestHandler<RevalueBankFxCommand, IReadOnlyList<BankFxRevaluationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BankFxRevaluationDto>> Handle(RevalueBankFxCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BankFxRevaluationDto>> HandleCoreAsync(RevalueBankFxCommand command, CancellationToken cancellationToken)
    {
        var date = command.PeriodEndDate.Value!.Value;
        var baseCurrency = await accountingCurrency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var only = command.Currency.Value?.ToUpperInvariant();
        var accounts = (await bankAccounts.ListAsync(a => a.IsActive && a.Currency != baseCurrency, cancellationToken).ConfigureAwait(false))
            .Where(a => only is null || string.Equals(a.Currency, only, StringComparison.Ordinal))
            .OrderBy(a => a.Iban, StringComparer.Ordinal)
            .ToList();
        if (accounts.Count == 0)
        {
            throw new FieldRuleViolationException("treasury_fx_no_foreign_account", "currency", "No active bank account in a foreign currency to revalue.");
        }

        var result = new List<BankFxRevaluationDto>();
        foreach (var account in accounts)
        {
            var r = await service.RevalueAsync(account, date, baseCurrency, cancellationToken).ConfigureAwait(false);
            result.Add(new BankFxRevaluationDto(r.Id, r.BankAccountId, r.PeriodEndDate, r.Currency, r.ClosingRate, r.ForeignAmount, r.BookValueBase, r.RevaluedMarketBase, r.UnrealizedGainLoss, r.GlJournalEntryId));
        }

        return result;
    }
}
