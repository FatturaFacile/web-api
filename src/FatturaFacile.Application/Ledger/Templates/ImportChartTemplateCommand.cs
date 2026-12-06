// <copyright file="ImportChartTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// Loads a standard chart of accounts into the active tenant ("POST /api/v1/general-ledger/account-templates/{template}/import");
/// accounts whose code already exists are skipped, so the import can run again.
/// </summary>
/// <param name="Key">The template key.</param>
/// <param name="IncludeDefaultMappings">Whether the default mappings are created too; <see langword="null"/> means yes.</param>
/// <param name="Language">The language of the account names: "it", "en", "de" or "fr"; <see langword="null"/> takes the language of the request.</param>
/// <param name="RequestLanguage">The language of the request, used when <paramref name="Language"/> is not sent.</param>
public sealed record ImportChartTemplateCommand(string Key, bool? IncludeDefaultMappings, string? Language, string RequestLanguage)
    : ICommand<ChartTemplateImportDto>, ITransactionalRequest;
