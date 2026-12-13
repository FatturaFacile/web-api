// <copyright file="MandateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>A direct debit mandate.</summary>
public sealed record MandateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the creditor account.</summary>
    public Guid? CompanyBankAccountId { get; init; }

    /// <summary>Gets the scheme.</summary>
    public string SchemeType { get; init; } = string.Empty;

    /// <summary>Gets the reference.</summary>
    public string UniqueMandateReference { get; init; } = string.Empty;

    /// <summary>Gets the creditor identifier.</summary>
    public string CreditorIdentifier { get; init; } = string.Empty;

    /// <summary>Gets the IBAN of the debtor.</summary>
    public string DebtorIban { get; init; } = string.Empty;

    /// <summary>Gets the BIC of the debtor.</summary>
    public string? DebtorBic { get; init; }

    /// <summary>Gets the name of the debtor.</summary>
    public string DebtorName { get; init; } = string.Empty;

    /// <summary>Gets the address of the debtor.</summary>
    public string? DebtorAddress { get; init; }

    /// <summary>Gets the sequence type.</summary>
    public string SequenceType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the signature day.</summary>
    public DateOnly? SignedAt { get; init; }

    /// <summary>Gets a value indicating whether the signed document is stored.</summary>
    public bool HasSignedDocument { get; init; }

    /// <summary>Gets the revocation time.</summary>
    public DateTime? RevokedAt { get; init; }

    /// <summary>Gets the reason of the revocation.</summary>
    public string? RevocationReason { get; init; }

    /// <summary>Gets the day of the last collection.</summary>
    public DateOnly? LastCollectionDate { get; init; }

    /// <summary>Gets the prefix of the QR references.</summary>
    public string? EsrQrrReferencePrefix { get; init; }

    /// <summary>Gets a value indicating whether the debtor bank registered the mandate.</summary>
    public bool BankMandateRegistered { get; init; }

    /// <summary>Gets a value indicating whether the debtor is a business.</summary>
    public bool DebtorIsBusiness { get; init; }

    /// <summary>Gets a value indicating whether the debtor uses the eBill direct debit.</summary>
    public bool EbillDirectDebitActive { get; init; }

    /// <summary>Gets the progress of the move to eBill.</summary>
    public string? EbillTransitionStatus { get; init; }

    /// <summary>Gets a value indicating whether a remittance can collect with the mandate.</summary>
    public bool IsCollectable { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
