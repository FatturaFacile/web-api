// <copyright file="SaveIntrastatLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Adds a line to a declaration that was not submitted, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveIntrastatLineCommand : ICommand<IntrastatLineDto>, ITransactionalRequest
{
    /// <summary>Gets the declaration.</summary>
    public Guid DeclarationId { get; init; }

    /// <summary>Gets the line to change; empty to add one.</summary>
    public Guid? LineId { get; init; }

    /// <summary>Gets the section (1-4); required to add a line and refused to change one.</summary>
    public Optional<int?> Section { get; init; }

    /// <summary>Gets the country of the partner.</summary>
    public Optional<string?> PartnerCountryCode { get; init; }

    /// <summary>Gets the VAT number of the partner.</summary>
    public Optional<string?> PartnerVatNumber { get; init; }

    /// <summary>Gets the amount in euro.</summary>
    public Optional<decimal?> AmountEur { get; init; }

    /// <summary>Gets the amount in the currency of the invoice.</summary>
    public Optional<decimal?> AmountCurrency { get; init; }

    /// <summary>Gets the first part of the nature of the transaction.</summary>
    public Optional<string?> TransactionNatureA { get; init; }

    /// <summary>Gets the second part of the nature of the transaction.</summary>
    public Optional<string?> TransactionNatureB { get; init; }

    /// <summary>Gets the CN8 code of the goods.</summary>
    public Optional<string?> Cn8Code { get; init; }

    /// <summary>Gets the net mass in kilograms.</summary>
    public Optional<decimal?> NetMassKg { get; init; }

    /// <summary>Gets the supplementary units.</summary>
    public Optional<decimal?> SupplementaryUnits { get; init; }

    /// <summary>Gets the statistical value in euro.</summary>
    public Optional<decimal?> StatisticalValueEur { get; init; }

    /// <summary>Gets the delivery terms.</summary>
    public Optional<string?> DeliveryTerms { get; init; }

    /// <summary>Gets the mode of transport.</summary>
    public Optional<string?> TransportMode { get; init; }

    /// <summary>Gets the country of the goods.</summary>
    public Optional<string?> GoodsCountryCode { get; init; }

    /// <summary>Gets the country of origin.</summary>
    public Optional<string?> OriginCountryCode { get; init; }

    /// <summary>Gets the province.</summary>
    public Optional<string?> ProvinceCode { get; init; }

    /// <summary>Gets the number of the invoice.</summary>
    public Optional<string?> InvoiceNumber { get; init; }

    /// <summary>Gets the date of the invoice.</summary>
    public Optional<DateOnly?> InvoiceDate { get; init; }

    /// <summary>Gets the CPA code of the service.</summary>
    public Optional<string?> ServiceCode { get; init; }

    /// <summary>Gets the way the service is supplied.</summary>
    public Optional<string?> SupplyMode { get; init; }

    /// <summary>Gets the way the service is paid.</summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>Gets the country of payment.</summary>
    public Optional<string?> PaymentCountryCode { get; init; }

    /// <summary>Gets the corrected month.</summary>
    public Optional<int?> CorrectedMonth { get; init; }

    /// <summary>Gets the corrected quarter.</summary>
    public Optional<int?> CorrectedQuarter { get; init; }

    /// <summary>Gets the corrected year.</summary>
    public Optional<int?> CorrectedYear { get; init; }

    /// <summary>Gets the sign of a correction.</summary>
    public Optional<string?> Sign { get; init; }

    /// <summary>Gets the customs section of the corrected line.</summary>
    public Optional<string?> CorrectedCustomsSection { get; init; }

    /// <summary>Gets the protocol year of the corrected line.</summary>
    public Optional<int?> CorrectedProtocolYear { get; init; }

    /// <summary>Gets the protocol number of the corrected line.</summary>
    public Optional<string?> CorrectedProtocolNumber { get; init; }

    /// <summary>Gets the number of the corrected line.</summary>
    public Optional<int?> CorrectedLineNumber { get; init; }

    /// <summary>Gets a value indicating whether the line cancels a line of an earlier declaration.</summary>
    public Optional<bool?> IsCancellation { get; init; }
}
