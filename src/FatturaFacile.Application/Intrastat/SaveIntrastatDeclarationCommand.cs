// <copyright file="SaveIntrastatDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Creates a declaration, or changes one that was not submitted; a field that is not sent keeps its value.</summary>
public sealed record SaveIntrastatDeclarationCommand : ICommand<IntrastatDeclarationDto>, ITransactionalRequest
{
    /// <summary>Gets the declaration to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the flow; required to create a declaration and refused to change one.</summary>
    public Optional<string?> Flow { get; init; }

    /// <summary>Gets the year.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the periodicity.</summary>
    public Optional<string?> Periodicity { get; init; }

    /// <summary>Gets the month or quarter.</summary>
    public Optional<int?> Period { get; init; }

    /// <summary>Gets the reference number; the next free one is used when a declaration is created without it.</summary>
    public Optional<int?> ReferenceNumber { get; init; }

    /// <summary>Gets the content code.</summary>
    public Optional<int?> ContentCode { get; init; }

    /// <summary>Gets the special case code.</summary>
    public Optional<int?> SpecialCaseCode { get; init; }

    /// <summary>Gets the VAT number of the obligated party.</summary>
    public Optional<string?> ObligatedVatNumber { get; init; }

    /// <summary>Gets the VAT number of the delegate.</summary>
    public Optional<string?> DelegateVatNumber { get; init; }

    /// <summary>Gets a value indicating whether the declaration carries statistical data.</summary>
    public Optional<bool?> IncludesStatisticalData { get; init; }

    /// <summary>Gets a value indicating whether the annual flows are above 20 million euro.</summary>
    public Optional<bool?> HasAnnualFlowsAbove20Million { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
