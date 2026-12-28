// <copyright file="GiftCardLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// The balances of gift cards, vouchers and store credit. Every change is a row of the card ledger; the version of the card
/// stops two tills from spending the same balance twice.
/// </summary>
/// <param name="cards">The cards.</param>
/// <param name="transactions">The card ledger.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
public sealed class GiftCardLedger(
    IRepository<RetailGiftCard> cards,
    IRepository<RetailGiftCardTransaction> transactions,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Normalises a code as it is stored.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The trimmed upper case code.</returns>
    public static string Normalize(string? code) => (code ?? string.Empty).Trim().ToUpperInvariant();

    /// <summary>The refusal of an unknown code.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Unknown(string? code) =>
        new("pos_gift_card_not_found", "Unknown gift card.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>Finds a card by its code.</summary>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The card.</returns>
    /// <exception cref="EntityNotFoundException">No card has the code.</exception>
    public async Task<RetailGiftCard> FindAsync(string? code, CancellationToken cancellationToken)
    {
        var key = Normalize(code);
        var found = await cards.ListAsync(c => c.Code == key, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : throw Unknown(code);
    }

    /// <summary>Spends part of a balance in the open transaction; nothing is saved.</summary>
    /// <param name="code">The code.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The currency of the till.</param>
    /// <param name="posSaleId">The till sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Why the card was refused, with nothing changed; null when spent.</returns>
    public async Task<DomainException?> TryRedeemAsync(string? code, decimal amount, string currency, Guid posSaleId, CancellationToken cancellationToken)
    {
        var key = Normalize(code);
        var found = await cards.ListAsync(c => c.Code == key, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || await cards.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) is not { } card)
        {
            return Unknown(code);
        }

        if (!string.Equals(card.Status, RetailGiftCardStatuses.Active, StringComparison.Ordinal))
        {
            return Refused("pos_gift_card_inactive", "The gift card is not active.", code);
        }

        if (card.ExpiresAt <= clock.UtcNow)
        {
            return Refused("pos_gift_card_expired", "The gift card has expired.", code);
        }

        if (!string.Equals(card.Currency, currency, StringComparison.OrdinalIgnoreCase))
        {
            return Refused("pos_gift_card_currency", "The gift card is in another currency than the till.", code);
        }

        if (card.Balance < amount)
        {
            return Refused("pos_gift_card_insufficient", "The balance of the gift card is not enough.", code);
        }

        card.Balance -= amount;
        card.Status = card.Balance == 0m ? RetailGiftCardStatuses.Redeemed : RetailGiftCardStatuses.Active;
        await RecordAsync(card, "redeem", amount, posSaleId, note: null, cancellationToken).ConfigureAwait(false);
        return null;
    }

    /// <summary>Adds a ledger row for a change of a card; nothing is saved.</summary>
    /// <param name="card">The card, already carrying the new balance.</param>
    /// <param name="type">The movement.</param>
    /// <param name="amount">The amount moved.</param>
    /// <param name="posSaleId">The till sale.</param>
    /// <param name="note">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(RetailGiftCard card, string type, decimal amount, Guid? posSaleId, string? note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(card);
        return transactions.AddAsync(
            new RetailGiftCardTransaction
            {
                GiftCardId = card.Id,
                Type = type,
                Amount = amount,
                BalanceAfter = card.Balance,
                PosSaleId = posSaleId,
                UserId = currentUser.UserId,
                Note = note,
            },
            cancellationToken);
    }

    /// <summary>Makes an unused card code.</summary>
    /// <param name="type">The kind of card.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The code.</returns>
    public async Task<string> GenerateCodeAsync(string type, CancellationToken cancellationToken)
    {
        var prefix = type switch
        {
            RetailGiftCardTypes.Voucher => "VC",
            RetailGiftCardTypes.StoreCredit => "SC",
            _ => "GC",
        };
        string code;
        do
        {
            code = $"{prefix}-{RandomNumberGenerator.GetString(Alphabet, 4)}-{RandomNumberGenerator.GetString(Alphabet, 4)}";
        }
        while (await cards.AnyAsync(c => c.Code == code, cancellationToken).ConfigureAwait(false));

        return code;
    }

    private static BusinessRuleViolationException Refused(string code, string message, string? card) =>
        new(code, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = card });
}
