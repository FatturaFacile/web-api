// <copyright file="ImportStatementFileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Handles <see cref="ImportStatementFileCommand"/> (Laravel "StatementImportController::import"): a camt file goes through the statement
/// importer, a CSV is read through the saved profile or the inline mapping. The response summarises the import.
/// </summary>
/// <param name="importer">The statement importer.</param>
/// <param name="profiles">The CSV profiles.</param>
public sealed class ImportStatementFileCommandHandler(BankStatementImporter importer, IRepository<StatementCsvProfile> profiles)
    : IRequestHandler<ImportStatementFileCommand, StatementImportDto>
{
    /// <inheritdoc/>
    public Task<StatementImportDto> Handle(ImportStatementFileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Thousands(string? sent)
    {
        var text = sent ?? CsvStatementMapping.DefaultThousandsSeparator;
        return text.Length == 0 ? null : text;
    }

    private static Dictionary<string, string> Filled(IReadOnlyDictionary<string, string>? columns) =>
        columns?.Where(c => !string.IsNullOrEmpty(c.Value)).ToDictionary(c => c.Key, c => c.Value, StringComparer.Ordinal) ?? [with(StringComparer.Ordinal)];

    private static CsvStatementMapping Inline(CsvStatementInput input) =>
        new(
            Filled(input.Columns),
            CsvStatementParser.Compact(input.AccountIban ?? string.Empty),
            (input.Currency ?? CsvStatementMapping.DefaultCurrency).ToUpperInvariant(),
            input.Delimiter ?? CsvStatementMapping.DefaultDelimiter,
            input.HasHeader is null || (BankStatementUpload.TryReadFlag(input.HasHeader, out var flag) && flag),
            input.DateFormat ?? CsvStatementMapping.DefaultDateFormat,
            input.DecimalSeparator ?? CsvStatementMapping.DefaultDecimalSeparator,
            Thousands(input.ThousandsSeparator));

    private static CsvStatementMapping FromProfile(StatementCsvProfile profile) =>
        new(
            CsvProfilePresenter.ColumnsOf(profile).Where(c => !string.IsNullOrEmpty(c.Value)).ToDictionary(c => c.Key, c => c.Value!, StringComparer.Ordinal),
            CsvStatementParser.Compact(profile.AccountIban ?? string.Empty),
            profile.Currency,
            profile.Delimiter,
            profile.HasHeader,
            profile.DateFormat,
            profile.DecimalSeparator,
            string.IsNullOrEmpty(profile.ThousandsSeparator) ? null : profile.ThousandsSeparator);

    private async Task<StatementImportDto> HandleCoreAsync(ImportStatementFileCommand command, CancellationToken cancellationToken)
    {
        var reconcile = BankStatementUpload.ShouldReconcile(command);
        var content = command.Content!;
        var imported = string.Equals(command.Format, ImportStatementFileCommandValidator.CsvFormat, StringComparison.Ordinal)
            ? await ImportCsvAsync(command, content, reconcile, cancellationToken).ConfigureAwait(false)
            : await importer.ImportAsync(content, reconcile, cancellationToken).ConfigureAwait(false);
        var statement = imported.Statement;
        return new StatementImportDto(
            statement.Id,
            statement.SourceFormat,
            statement.AccountIban,
            statement.Currency,
            statement.StatementDate,
            statement.OpeningBalance,
            statement.ClosingBalance,
            statement.TotalEntries + imported.Duplicates,
            statement.TotalEntries,
            imported.Duplicates,
            imported.Reconciled,
            statement.TotalEntries - imported.Reconciled,
            statement.Status);
    }

    private async Task<BankStatementImport> ImportCsvAsync(ImportStatementFileCommand command, string content, bool reconcile, CancellationToken cancellationToken)
    {
        CsvStatementMapping mapping;
        if (Guid.TryParse(command.CsvProfileId, out var profileId))
        {
            var profile = await profiles.GetByIdAsync(profileId, cancellationToken).ConfigureAwait(false)
                ?? throw TreasuryErrors.CsvProfileNotFound();
            mapping = FromProfile(profile);
        }
        else
        {
            mapping = Inline(command.Csv!);
        }

        var parsed = CsvStatementParser.Parse(content, mapping);
        return await importer.ImportParsedAsync(parsed, BankStatementImporter.HashOf(content.Trim()), reconcile, cancellationToken).ConfigureAwait(false);
    }
}
