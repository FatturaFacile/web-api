// <copyright file="DeclarationOfIntent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A declaration of intent (table "declarations_of_intent"): the ceiling ("plafond") up to which a habitual exporter buys or
/// sells without VAT during a validity period, with the amount already consumed by the invoices issued against it.
/// </summary>
public sealed class DeclarationOfIntent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the protocol number.
    /// </summary>
    public const int ProtocolMaxLength = 30;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The lowest year a declaration can refer to.
    /// </summary>
    public const int MinYear = 2000;

    /// <summary>
    /// The highest year a declaration can refer to.
    /// </summary>
    public const int MaxYear = 2100;

    /// <summary>
    /// The code of the refusal to lower the ceiling below the amount already consumed.
    /// </summary>
    public const string PlafondBelowConsumedCode = "declaration_of_intent_plafond_below_consumed";

    /// <summary>
    /// The code of the refusal to delete a declaration that was already consumed.
    /// </summary>
    public const string ConsumedCode = "declaration_of_intent_consumed";

    /// <summary>
    /// Initializes a new instance of the <see cref="DeclarationOfIntent"/> class.
    /// </summary>
    /// <param name="terms">The terms of the declaration.</param>
    /// <exception cref="ArgumentException">The direction, the protocol, the ceiling or the period is not valid.</exception>
    public DeclarationOfIntent(DeclarationTerms terms)
    {
        Direction = DeclarationDirections.Received;
        ProtocolNumber = string.Empty;
        Describe(terms);
    }

    private DeclarationOfIntent()
    {
        Direction = DeclarationDirections.Received;
        ProtocolNumber = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer or supplier the declaration is exchanged with.
    /// </summary>
    public Guid ContactId { get; private set; }

    /// <summary>
    /// Gets the direction (see <see cref="DeclarationDirections"/>).
    /// </summary>
    public string Direction { get; private set; }

    /// <summary>
    /// Gets the protocol number given by the tax agency.
    /// </summary>
    public string ProtocolNumber { get; private set; }

    /// <summary>
    /// Gets the receipt date.
    /// </summary>
    public DateOnly ReceiptDate { get; private set; }

    /// <summary>
    /// Gets the year the declaration refers to.
    /// </summary>
    public int Year { get; private set; }

    /// <summary>
    /// Gets the ceiling.
    /// </summary>
    public decimal PlafondAmount { get; private set; }

    /// <summary>
    /// Gets the amount of the ceiling already consumed by invoices.
    /// </summary>
    public decimal ConsumedAmount { get; private set; }

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public DateOnly ValidFrom { get; private set; }

    /// <summary>
    /// Gets the last day of validity.
    /// </summary>
    public DateOnly ValidTo { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the time the declaration was revoked, when it was.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>
    /// Gets the reason of the revocation.
    /// </summary>
    public string? RevocationReason { get; private set; }

    /// <summary>
    /// Gets the part of the ceiling not consumed yet.
    /// </summary>
    public decimal ResidualAmount => PlafondAmount - ConsumedAmount;

    /// <summary>
    /// Gets a value indicating whether the declaration was revoked.
    /// </summary>
    public bool IsRevoked => RevokedAt is not null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Determines whether the validity period of the declaration covers a date.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns><see langword="true"/> when the date is inside the validity period.</returns>
    public bool Covers(DateOnly date) => date >= ValidFrom && date <= ValidTo;

    /// <summary>
    /// Gives back to the ceiling what a credit note cancels; the consumed amount never goes below zero.
    /// </summary>
    /// <param name="amount">The amount to give back (not negative).</param>
    public void Release(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ConsumedAmount = Math.Max(0m, ConsumedAmount - amount);
    }

    /// <summary>
    /// Rewrites the declaration; the ceiling cannot go below the amount already consumed.
    /// </summary>
    /// <param name="terms">The new terms.</param>
    /// <exception cref="ArgumentException">The direction, the protocol, the ceiling or the period is not valid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The year or the ceiling is out of range.</exception>
    /// <exception cref="BusinessRuleViolationException">The ceiling is below the consumed amount.</exception>
    public void Describe(DeclarationTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        if (!DeclarationDirections.IsValid(terms.Direction))
        {
            throw new ArgumentException("The direction is not valid.", nameof(terms));
        }

        if (string.IsNullOrWhiteSpace(terms.ProtocolNumber))
        {
            throw new ArgumentException("The protocol number is required.", nameof(terms));
        }

        if (terms.ProtocolNumber.Length > ProtocolMaxLength)
        {
            throw new ArgumentException("The protocol number is too long.", nameof(terms));
        }

        if (terms.Year is < MinYear or > MaxYear)
        {
            throw new ArgumentOutOfRangeException(nameof(terms), "The year is out of range.");
        }

        if (terms.PlafondAmount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(terms), "The ceiling must be positive.");
        }

        if (terms.ValidTo < terms.ValidFrom)
        {
            throw new ArgumentException("The end of the validity cannot be before its start.", nameof(terms));
        }

        if (terms.Notes is { Length: > NotesMaxLength })
        {
            throw new ArgumentException("The notes are too long.", nameof(terms));
        }

        if (terms.PlafondAmount < ConsumedAmount)
        {
            throw new BusinessRuleViolationException(
                PlafondBelowConsumedCode,
                "The ceiling cannot be lower than the amount already consumed.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["consumed"] = ConsumedAmount });
        }

        ContactId = terms.ContactId;
        Direction = terms.Direction;
        ProtocolNumber = terms.ProtocolNumber.Trim();
        ReceiptDate = terms.ReceiptDate;
        Year = terms.Year;
        PlafondAmount = terms.PlafondAmount;
        ValidFrom = terms.ValidFrom;
        ValidTo = terms.ValidTo;
        Notes = terms.Notes;
    }

    /// <summary>
    /// Consumes part of the ceiling with an invoice issued without VAT.
    /// </summary>
    /// <param name="amount">The amount to consume (positive, at most the residual amount).</param>
    /// <exception cref="ArgumentOutOfRangeException">The amount is not positive.</exception>
    /// <exception cref="BusinessRuleViolationException">The amount exceeds the residual ceiling.</exception>
    public void Consume(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > ResidualAmount)
        {
            throw new BusinessRuleViolationException(
                "declaration_of_intent_exhausted",
                "The consumption exceeds the residual ceiling of the declaration of intent.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["residual"] = ResidualAmount });
        }

        ConsumedAmount += amount;
    }

    /// <summary>
    /// Revokes the declaration: it stops covering new invoices.
    /// </summary>
    /// <param name="at">The revocation time.</param>
    /// <param name="reason">The reason of the revocation, when given.</param>
    public void Revoke(DateTime at, string? reason)
    {
        if (reason is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        }

        RevokedAt = at;
        RevocationReason = reason;
    }

    /// <summary>
    /// Refuses the deletion of a declaration whose ceiling was already consumed.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">Part of the ceiling was consumed.</exception>
    public void EnsureDeletable()
    {
        if (ConsumedAmount > 0)
        {
            throw new BusinessRuleViolationException(ConsumedCode, "A declaration of intent that was already consumed cannot be deleted.");
        }
    }
}
