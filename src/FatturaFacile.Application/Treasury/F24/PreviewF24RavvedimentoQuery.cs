// <copyright file="PreviewF24RavvedimentoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Computes the reduced penalty and legal interest of a late tax. Nothing is stored.</summary>
public sealed record PreviewF24RavvedimentoQuery : IQuery<F24RavvedimentoDto>
{
    /// <summary>Gets the section.</summary>
    public Optional<string?> Section { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> TaxCode { get; init; }

    /// <summary>Gets the installment.</summary>
    public Optional<string?> Installment { get; init; }

    /// <summary>Gets the reference year.</summary>
    public Optional<string?> ReferenceYear { get; init; }

    /// <summary>Gets the late amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the day it was due.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the day it is paid.</summary>
    public Optional<DateOnly?> PaymentDate { get; init; }

    /// <summary>Gets the yearly legal interest; 2.50 when left out.</summary>
    public Optional<decimal?> LegalInterestPercent { get; init; }
}
