// <copyright file="SubjectDossierCommercialRecordsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// The commercial records of the exported contact.
/// </summary>
/// <param name="Invoices">The invoices, newest first.</param>
public sealed record SubjectDossierCommercialRecordsDto(IReadOnlyList<SubjectDossierInvoiceDto> Invoices);
