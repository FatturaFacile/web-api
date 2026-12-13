// <copyright file="IMandateBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>The fields of a mandate form.</summary>
public interface IMandateBody
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; }

    /// <summary>Gets the creditor account.</summary>
    public Optional<Guid?> CompanyBankAccountId { get; }

    /// <summary>Gets the scheme.</summary>
    public Optional<string?> SchemeType { get; }

    /// <summary>Gets the reference.</summary>
    public Optional<string?> UniqueMandateReference { get; }

    /// <summary>Gets the creditor identifier.</summary>
    public Optional<string?> CreditorIdentifier { get; }

    /// <summary>Gets the IBAN of the debtor.</summary>
    public Optional<string?> DebtorIban { get; }

    /// <summary>Gets the BIC of the debtor.</summary>
    public Optional<string?> DebtorBic { get; }

    /// <summary>Gets the name of the debtor.</summary>
    public Optional<string?> DebtorName { get; }

    /// <summary>Gets the address of the debtor.</summary>
    public Optional<string?> DebtorAddress { get; }

    /// <summary>Gets the sequence type.</summary>
    public Optional<string?> SequenceType { get; }

    /// <summary>Gets the signature day.</summary>
    public Optional<DateOnly?> SignedAt { get; }

    /// <summary>Gets the prefix of the QR references.</summary>
    public Optional<string?> EsrQrrReferencePrefix { get; }

    /// <summary>Gets the registration flag of the debtor bank.</summary>
    public Optional<bool?> BankMandateRegistered { get; }

    /// <summary>Gets the business flag.</summary>
    public Optional<bool?> DebtorIsBusiness { get; }

    /// <summary>Gets the eBill flag.</summary>
    public Optional<bool?> EbillDirectDebitActive { get; }

    /// <summary>Gets the progress of the move to eBill.</summary>
    public Optional<string?> EbillTransitionStatus { get; }
}
