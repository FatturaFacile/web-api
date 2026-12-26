// <copyright file="ImportSpreadsheetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>
/// Imports contacts row by row: a bad row never blocks the good ones, and a row whose VAT number or e-mail already
/// exists is skipped.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="executor">The query executor.</param>
/// <param name="audit">The audit.</param>
public sealed class ImportSpreadsheetCommandHandler(IRepository<Contact> contacts, IQueryExecutor executor, DataExportAudit audit)
    : IRequestHandler<ImportSpreadsheetCommand, SpreadsheetImportResultDto>
{
    private static readonly ImportedContactValidator Rules = new();

    /// <inheritdoc/>
    public Task<SpreadsheetImportResultDto> Handle(ImportSpreadsheetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ImportedContact ContactOf(IReadOnlyDictionary<string, string> mapping, IReadOnlyDictionary<string, string> row)
    {
        string? Value(string field) =>
            mapping.TryGetValue(field, out var header) && row.TryGetValue(header, out var value) && value.Length > 0 ? value : null;

        return new ImportedContact(
            Value("type")?.ToLowerInvariant() ?? ContactTypes.Customer,
            Value("country")?.ToUpperInvariant() ?? "IT",
            Value("company_name"),
            Value("first_name"),
            Value("last_name"),
            Value("email"),
            Value("phone"),
            Value("vat_number"),
            Value("fiscal_code"),
            Value("pec"),
            Value("sdi_code"));
    }

    private static Contact Create(ImportedContact values)
    {
        var contact = new Contact(values.Type, values.Country);
        contact.SetLegalProfile(values.CompanyName is null ? LegalTypes.Person : LegalTypes.Company, values.CompanyName, values.FirstName, values.LastName);
        contact.SetChannels(values.Email, values.Phone);
        contact.SetFiscalIdentifiers(values.VatNumber, values.FiscalCode, uidNumber: null, eoriNumber: null);
        contact.SetInvoicing(values.SdiCode, values.Pec, defaultIncoterm: null);
        return contact;
    }

    private static IEnumerable<string> Keys(string? vatNumber, string? email)
    {
        if (Contact.NormalizeIdentifier(vatNumber) is { Length: > 0 } vat)
        {
            yield return "vat:" + vat;
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            yield return "mail:" + email.Trim().ToUpperInvariant();
        }
    }

    private async Task<SpreadsheetImportResultDto> HandleCoreAsync(ImportSpreadsheetCommand request, CancellationToken cancellationToken)
    {
        var sheet = SpreadsheetImport.Read(request.FileName!, request.Content);
        var existing = await executor
            .ToListAsync(contacts.Query().Select(c => new { c.VatNumber, c.Email }), cancellationToken)
            .ConfigureAwait(false);
        var seen = existing.SelectMany(c => Keys(c.VatNumber, c.Email)).ToHashSet(StringComparer.Ordinal);
        var errors = new List<SpreadsheetRowErrorDto>();
        var duplicates = new List<int>();
        var created = 0;
        foreach (var row in sheet.Rows)
        {
            var values = ContactOf(request.Mapping, SpreadsheetImport.Values(sheet.Headers, row));
            var check = await Rules.ValidateAsync(values, cancellationToken).ConfigureAwait(false);
            if (!check.IsValid)
            {
                errors.Add(new SpreadsheetRowErrorDto(row.Number, [.. check.Errors.Select(e => e.ErrorMessage).Distinct(StringComparer.Ordinal)]));
                continue;
            }

            var keys = Keys(values.VatNumber, values.Email).ToList();
            if (keys.Exists(seen.Contains))
            {
                duplicates.Add(row.Number);
                continue;
            }

            seen.UnionWith(keys);
            if (!request.DryRun)
            {
                await contacts.AddAsync(Create(values), cancellationToken).ConfigureAwait(false);
            }

            created++;
        }

        if (!request.DryRun)
        {
            await audit.AppendAsync(
                DataExportAudit.Imported,
                "contacts",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["created"] = created, ["skipped"] = duplicates.Count, ["failed"] = errors.Count },
                cancellationToken).ConfigureAwait(false);
        }

        return new SpreadsheetImportResultDto(request.DryRun, sheet.Rows.Count, created, duplicates.Count, errors.Count, errors, duplicates);
    }
}
