// <copyright file="SealJournalBookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Seals the journal book (libro giornale) of a fiscal year in the preservation archive.</summary>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="From">The first posting date to include.</param>
/// <param name="To">The last posting date to include.</param>
/// <param name="FolderId">The folder of the document manager that also receives the file.</param>
/// <param name="PackageId">The open journal_book package that takes the file; when it is absent a package is opened and closed.</param>
public sealed record SealJournalBookCommand(Guid? FiscalYearId, DateOnly? From, DateOnly? To, Guid? FolderId, Guid? PackageId)
    : ICommand<PreservationSealDto>, ITransactionalRequest;
