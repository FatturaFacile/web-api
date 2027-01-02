// <copyright file="PreviewRegistryImportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Mail;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>Analyses the file, reports errors and duplicates of each row and keeps the rows for the confirmation.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="batches">The imports.</param>
/// <param name="registryTypes">The registry types.</param>
/// <param name="duplicates">The duplicate detector.</param>
/// <param name="options">The options of the module.</param>
/// <param name="protector">The protector of personal data.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class PreviewRegistryImportCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationImportBatch> batches,
    IRepository<AssociationRegistryType> registryTypes,
    RegistryDuplicateDetector duplicates,
    IOptions<AssociationOptions> options,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<PreviewRegistryImportCommand, RegistryImportDto>
{
    private static readonly string[] UniqueColumns = ["tax_code", "email"];

    private static readonly (string Column, int Maximum)[] Lengths =
        [("first_name", 255), ("last_name", 255), ("email", 255), ("phone", 50), ("tax_code", 30), ("birth_place", 255), ("gender", 20)];

    /// <inheritdoc/>
    public Task<RegistryImportDto> Handle(PreviewRegistryImportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Value(Dictionary<string, string> data, string key) => data.TryGetValue(key, out var value) ? value : string.Empty;

    private async Task<RegistryImportDto> HandleCoreAsync(PreviewRegistryImportCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var maximum = options.Value.ImportMaxRows;
        var read = RegistryCsvReader.Read(request.Content!.Value.Span, maximum);
        if (read.Count == 0 || read.Count > maximum)
        {
            throw AssociationErrors.RuleViolation("associations.import_file_invalid", "The file has no rows or more rows than an import may carry.");
        }

        var types = (await registryTypes.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).Select(t => t.Code).ToHashSet(StringComparer.Ordinal);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var rows = new List<RegistryImportRowDto>(read.Count);
        foreach (var raw in read)
        {
            var data = raw.Where(pair => RegistryImportRules.Columns.Contains(pair.Key, StringComparer.Ordinal))
                .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
            var duplicate = await duplicates.FindAsync(data, cancellationToken).ConfigureAwait(false);
            foreach (var key in UniqueColumns)
            {
                var value = Value(data, key).ToUpperInvariant();
                if (value.Length > 0 && !seen.Add(key + ":" + value))
                {
                    duplicate ??= new RegistryImportDuplicateDto(MemberId: null, key + "_in_file");
                }
            }

            rows.Add(new RegistryImportRowDto(rows.Count + 1, data, Errors(data, types), duplicate));
        }

        var summary = new RegistryImportSummaryDto(
            rows.Count,
            rows.Count(r => r.Errors.Count == 0 && r.Duplicate is null),
            rows.Count(r => r.Errors.Count > 0),
            rows.Count(r => r.Duplicate is not null));
        var name = Path.GetFileName(request.FileName ?? string.Empty);
        var batch = new AssociationImportBatch
        {
            OriginalName = name.Length > 255 ? name[^255..] : name,
            Status = RegistryImportRules.Preview,
            RowsProtected = protector.Protect(JsonSerializer.Serialize(rows)),
            SummaryJson = JsonSerializer.Serialize(summary),
        };
        await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RegistryImportDto(batch.Id, batch.Status, summary, rows);
    }

    /// <summary>The messages name the column: the preview is read next to the file.</summary>
    /// <param name="data">The values of the row.</param>
    /// <param name="types">The registry type codes.</param>
    /// <returns>The errors of the row.</returns>
    private List<string> Errors(Dictionary<string, string> data, HashSet<string> types)
    {
        var errors = new List<string>();
        foreach (var column in new[] { "first_name", "last_name" })
        {
            if (Value(data, column).Length == 0)
            {
                errors.Add($"{column}: required");
            }
        }

        errors.AddRange(Lengths.Where(rule => Value(data, rule.Column).Length > rule.Maximum).Select(rule => $"{rule.Column}: too long"));
        var email = Value(data, "email");
        if (email.Length > 0 && !(MailAddress.TryCreate(email, out var address) && string.Equals(address.Address, email, StringComparison.Ordinal)))
        {
            errors.Add("email: invalid");
        }

        var birthDate = Value(data, "birth_date");
        if (birthDate.Length > 0 && !(AssociationInput.Day(birthDate) is { } day && day < DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime)))
        {
            errors.Add("birth_date: invalid");
        }

        var type = Value(data, "registry_type");
        if (type.Length > 0 && !types.Contains(type))
        {
            errors.Add($"registry_type: unknown {type}");
        }

        return errors;
    }
}
