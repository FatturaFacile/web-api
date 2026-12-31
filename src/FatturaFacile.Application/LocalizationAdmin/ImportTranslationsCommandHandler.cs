// <copyright file="ImportTranslationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Exchange;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>
/// Handles <see cref="ImportTranslationsCommand"/>: the preview reports every text; the commit writes nothing when a row is
/// refused (422) or touches a statutory text (403).
/// </summary>
/// <param name="access">The caller.</param>
/// <param name="dictionary">The dictionary.</param>
/// <param name="overrides">The overrides.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportTranslationsCommandHandler(LocalizationAccess access, ITranslationDictionaryReader dictionary, TranslationOverrides overrides, IUnitOfWork unitOfWork) : IRequestHandler<ImportTranslationsCommand, TranslationImportDto>
{
    private const int MaxRows = 20_000;
    private const string Create = "create";
    private const string Changed = "update";
    private const string Unchanged = "unchanged";
    private const string Rejected = "rejected";
    private const string Blocked = "blocked";

    /// <inheritdoc/>
    public Task<TranslationImportDto> Handle(ImportTranslationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RequestValidationException FileError(params string[] messages) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["file"] = messages });

    private static IReadOnlyList<BudgetSheetRow> Read(ImportTranslationsCommand request)
    {
        try
        {
            return request.FileName!.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)
                ? BudgetXlsxReader.Read(request.Content, MaxRows + 2)
                : BudgetCsvReader.Read(request.Content.Span, MaxRows + 2);
        }
        catch (InvalidDataException exception)
        {
            throw FileError(exception.Message);
        }
    }

    private static TranslationImportRowDto Classify(int row, string key, string locale, string value, TranslationRowDto? current)
    {
        var (action, error) = current switch
        {
            null => (Rejected, "unknown_key"),
            _ when value.Length > TranslationKeys.ValueMaxLength => (Rejected, "value_too_long"),

            // A text that does not change is no violation, even on a locked key: an exported sheet imports back cleanly.
            _ when !current.IsMissing && string.Equals(current.Value, value, StringComparison.Ordinal) => (Unchanged, null),
            { IsLocked: true } => (Blocked, "locked_key"),
            { IsOverridden: true } => (Changed, null),
            _ => (Create, null),
        };
        return new TranslationImportRowDto(row, key, locale, action, current?.Value, value, error);
    }

    private async Task<TranslationImportDto> HandleCoreAsync(ImportTranslationsCommand request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var sheet = Read(request);
        if (sheet.Count is 0 or > MaxRows + 1)
        {
            throw FileError("The sheet has a header and at most 20000 rows.");
        }

        var header = sheet[0].Cells;
        var locales = header.Skip(1).ToList();
        if (header.Count < 2 || !string.Equals(header[0], TranslationSheet.KeyColumn, StringComparison.OrdinalIgnoreCase)
            || !locales.TrueForAll(LocaleCodes.IsSupported) || new HashSet<string>(locales, StringComparer.Ordinal).Count != locales.Count)
        {
            throw FileError("The header is \"key\" followed by distinct supported locales.");
        }

        var rows = new List<TranslationImportRowDto>();
        for (var column = 0; column < locales.Count; column++)
        {
            var current = (await dictionary.ReadAsync(LocaleCodes.Get(locales[column]), cancellationToken).ConfigureAwait(false))
                .ToDictionary(r => r.Key, StringComparer.Ordinal);
            foreach (var line in sheet.Skip(1))
            {
                var key = line.Cells.Count > 0 ? line.Cells[0] : string.Empty;
                var value = line.Cells.Count > column + 1 ? TranslationSheet.Unguard(line.Cells[column + 1]) : string.Empty;
                if (value.Length > 0)
                {
                    rows.Add(Classify(line.Number, key, locales[column], value, current.GetValueOrDefault(key)));
                }
            }
        }

        var result = new TranslationImportDto(
            request.DryRun,
            rows.Count(r => string.Equals(r.Action, Create, StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.Action, Changed, StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.Action, Unchanged, StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.Action, Rejected, StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.Action, Blocked, StringComparison.Ordinal)),
            [.. rows.OrderBy(r => r.Row).ThenBy(r => r.Locale, StringComparer.Ordinal)]);
        if (request.DryRun)
        {
            return result;
        }

        if (result.Rejected > 0)
        {
            throw FileError([.. rows.Where(r => string.Equals(r.Action, Rejected, StringComparison.Ordinal)).Take(50).Select(r => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Row {r.Row} ({r.Locale}): {r.Error}."))]);
        }

        if (rows.Find(r => string.Equals(r.Action, Blocked, StringComparison.Ordinal)) is { } locked)
        {
            throw TranslationErrors.Locked(locked.Key);
        }

        foreach (var group in rows.Where(r => string.Equals(r.Action, Create, StringComparison.Ordinal) || string.Equals(r.Action, Changed, StringComparison.Ordinal)).GroupBy(r => r.Locale, StringComparer.Ordinal))
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var row in group)
            {
                values[row.Key] = row.NewValue;
            }

            await overrides.SetAsync(LocaleCodes.Get(group.Key), values, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
