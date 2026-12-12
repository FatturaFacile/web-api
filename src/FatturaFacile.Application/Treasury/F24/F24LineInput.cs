// <copyright file="F24LineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A line of a delegation as sent.</summary>
public sealed record F24LineInput
{
    /// <summary>Gets the section.</summary>
    public Optional<string?> Section { get; init; }

    /// <summary>Gets the tributo or causale code.</summary>
    public Optional<string?> TaxCode { get; init; }

    /// <summary>Gets the institution code.</summary>
    public Optional<string?> InstitutionCode { get; init; }

    /// <summary>Gets the reference number.</summary>
    public Optional<string?> ReferenceNumber { get; init; }

    /// <summary>Gets the installment.</summary>
    public Optional<string?> Installment { get; init; }

    /// <summary>Gets the reference period.</summary>
    public Optional<string?> ReferencePeriod { get; init; }

    /// <summary>Gets the end of the reference period.</summary>
    public Optional<string?> ReferencePeriodTo { get; init; }

    /// <summary>Gets the reference year.</summary>
    public Optional<string?> ReferenceYear { get; init; }

    /// <summary>Gets the debit.</summary>
    public Optional<decimal?> DebitAmount { get; init; }

    /// <summary>Gets the credit.</summary>
    public Optional<decimal?> CreditAmount { get; init; }

    /// <summary>Gets the kind of line.</summary>
    public Optional<string?> LineKind { get; init; }

    /// <summary>Gets the type of the record the line pays.</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the record the line pays.</summary>
    public Optional<Guid?> SourceId { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the IMU flags.</summary>
    public F24ImuFlags? ImuFlags { get; init; }
}
