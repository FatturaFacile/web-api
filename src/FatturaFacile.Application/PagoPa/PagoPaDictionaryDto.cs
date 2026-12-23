// <copyright file="PagoPaDictionaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPaEbillHub;

namespace FatturaFacile.Application.PagoPa;

/// <summary>The values the screens of PagoPA offer.</summary>
public sealed record PagoPaDictionaryDto
{
    /// <summary>Gets the aux digits.</summary>
    public IReadOnlyList<string> AuxDigits { get; init; } = [];

    /// <summary>Gets the states of a debt position with GPD.</summary>
    public IReadOnlyList<string> GpdStatuses { get; init; } = [];

    /// <summary>Gets the payment states of a debt position.</summary>
    public IReadOnlyList<string> PaymentStatuses { get; init; } = [];

    /// <summary>Gets the states of a flow of the settlement.</summary>
    public IReadOnlyList<string> FdrStatuses { get; init; } = [];

    /// <summary>Gets the states of an installment.</summary>
    public IReadOnlyList<string> InstallmentStatuses { get; init; } = [];

    /// <summary>Gets the transports.</summary>
    public IReadOnlyList<string> Transports { get; init; } = [];

    /// <summary>Gets the providers.</summary>
    public IReadOnlyList<string> Providers { get; init; } = [];

    /// <summary>Gets the kinds of beneficiary.</summary>
    public IReadOnlyList<string> SplitKinds { get; init; } = [];

    /// <summary>Gets the companies of the tenant.</summary>
    public IReadOnlyList<EbillHubCompanyDto> Companies { get; init; } = [];
}
