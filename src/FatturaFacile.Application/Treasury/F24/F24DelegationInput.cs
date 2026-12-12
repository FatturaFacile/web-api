// <copyright file="F24DelegationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The taxpayer, payment date and lines of a delegation as sent. The fiscal rules are checked by the validation, not here.</summary>
public sealed record F24DelegationInput
{
    /// <summary>Gets the account debited.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the compliance visto.</summary>
    public Optional<bool?> HasComplianceVisto { get; init; }

    /// <summary>Gets the fiscal code of the taxpayer.</summary>
    public Optional<string?> TaxpayerFiscalCode { get; init; }

    /// <summary>Gets the surname or company name.</summary>
    public Optional<string?> TaxpayerName { get; init; }

    /// <summary>Gets the first name.</summary>
    public Optional<string?> TaxpayerFirstName { get; init; }

    /// <summary>Gets the birth date.</summary>
    public Optional<DateOnly?> TaxpayerBirthDate { get; init; }

    /// <summary>Gets the birth place.</summary>
    public Optional<string?> TaxpayerBirthPlace { get; init; }

    /// <summary>Gets the birth province.</summary>
    public Optional<string?> TaxpayerBirthProvince { get; init; }

    /// <summary>Gets the gender.</summary>
    public Optional<string?> TaxpayerGender { get; init; }

    /// <summary>Gets the payment date.</summary>
    public Optional<DateOnly?> PaymentDate { get; init; }

    /// <summary>Gets the lines.</summary>
    public Optional<IReadOnlyList<F24LineInput>?> Lines { get; init; }
}
