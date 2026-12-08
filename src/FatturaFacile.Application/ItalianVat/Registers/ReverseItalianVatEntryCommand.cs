// <copyright file="ReverseItalianVatEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Cancels a register line with an opposite line ("POST /api/v1/italian-vat/register-entries/{id}/reverse").
/// </summary>
/// <param name="Id">The line to reverse.</param>
public sealed record ReverseItalianVatEntryCommand(Guid Id) : ICommand<ItalianVatRegisterEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the date of the opposite line.</summary>
    public DateOnly? EntryDate { get; init; }

    /// <summary>Gets the reason, kept as the notes of the opposite line.</summary>
    public string? Reason { get; init; }
}
