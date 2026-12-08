// <copyright file="RegisterItalianVatReceiptsByRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// Registers takings already split by rate.
/// </summary>
/// <param name="EntryDate">The day of the takings.</param>
/// <param name="Lines">The takings by rate.</param>
/// <param name="SectionId">The receipts sectional; the first one when not given.</param>
public sealed record RegisterItalianVatReceiptsByRateCommand(DateOnly? EntryDate, IReadOnlyList<ItalianVatReceiptLine>? Lines, Guid? SectionId)
    : ICommand<IReadOnlyList<ItalianVatRegisterEntryDto>>, ITransactionalRequest;
