// <copyright file="CreditNoteLinkedDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// The linked document block of the electronic credit note ("DatiFattureCollegate").
/// </summary>
/// <param name="IdDocumento">The number of the original invoice.</param>
/// <param name="Data">The date of the original invoice.</param>
/// <param name="RmaNumber">The number of the customer return.</param>
public sealed record CreditNoteLinkedDocumentDto(string IdDocumento, DateOnly Data, string RmaNumber);
