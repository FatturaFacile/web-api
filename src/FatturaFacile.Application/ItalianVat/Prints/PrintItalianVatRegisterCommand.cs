// <copyright file="PrintItalianVatRegisterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Prints a sectional definitively up to a date ("POST /api/v1/italian-vat/registers/{sectionId}/prints").
/// </summary>
/// <param name="SectionId">The sectional.</param>
public sealed record PrintItalianVatRegisterCommand(Guid SectionId) : ICommand<ItalianVatRegisterPrintDto>, ITransactionalRequest
{
    /// <summary>Gets the register year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the date the print closes.</summary>
    public DateOnly? PeriodTo { get; init; }
}
