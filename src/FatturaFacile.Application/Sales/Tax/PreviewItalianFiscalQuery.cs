// <copyright file="PreviewItalianFiscalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The fiscal figures of an unsaved Italian invoice. For the fund, withholding and ENASARCO options an absent value
/// means the tenant default and a present null disables the option.
/// </summary>
public sealed record PreviewItalianFiscalQuery : IQuery<FiscalPreviewDto>
{
    /// <summary>Gets the customer.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets a value indicating whether the customer is required because ENASARCO options are sent.</summary>
    public bool ContactRequired { get; init; }

    /// <summary>Gets the document date.</summary>
    public DateTime? Date { get; init; }

    /// <summary>Gets the split payment flag.</summary>
    public bool? SplitPayment { get; init; }

    /// <summary>Gets the reverse charge flag.</summary>
    public bool? ReverseCharge { get; init; }

    /// <summary>Gets the VAT payability.</summary>
    public string? VatPayability { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<FiscalPreviewItem>? Items { get; init; }

    /// <summary>Gets the fund option.</summary>
    public Optional<FiscalPreviewFund?> Fund { get; init; }

    /// <summary>Gets the withholding option.</summary>
    public Optional<FiscalPreviewWithholding?> Withholding { get; init; }

    /// <summary>Gets the ENASARCO option.</summary>
    public Optional<FiscalPreviewEnasarco?> Enasarco { get; init; }

    /// <summary>Gets whether the stamp duty is charged to the customer.</summary>
    public bool? StampDutyChargedToCustomer { get; init; }
}
