// <copyright file="ImportCustomPrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="ImportCustomPrintTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="repository">The repository.</param>
/// <param name="layouts">The layouts.</param>
/// <param name="texts">The texts.</param>
/// <param name="tenantProvider">The tenantProvider.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ImportCustomPrintTemplateCommandHandler(
    CustomPrintTemplates templates,
    IRepository<CustomPrintTemplate> repository,
    CustomFieldLayouts layouts,
    CustomFieldTexts texts,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ImportCustomPrintTemplateCommand, PrintImportResult>
{
    /// <inheritdoc/>
    public Task<PrintImportResult> Handle(ImportCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsValid(PrintTemplateInput input, string documentType) =>
        input.Blocks.Value is { ValueKind: JsonValueKind.Array } blocks
        && !PrintTemplateRules.Check(input, string.Empty, requireName: true).Any()
        && !CustomPrintTemplates.DisallowedBlocks(blocks, documentType).Any();

    private async Task<PrintImportResult> HandleCoreAsync(ImportCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var (input, type) = await ReadAsync(request.Envelope!.Value, cancellationToken).ConfigureAwait(false);
        var warnings = await WarningsAsync(input.Blocks.Value!.Value, type, cancellationToken).ConfigureAwait(false);
        var existing = input.Code.Value is { } code ? await ExistingAsync(type, code, cancellationToken).ConfigureAwait(false) : null;
        var (status, template) = (existing, request.Strategy) switch
        {
            ({ } found, "skip") => ("skipped", found),
            ({ } found, "replace") => ("replaced", Replace(found, input)),
            _ => ("created", await templates.AddAsync(input, type, cancellationToken).ConfigureAwait(false)),
        };
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PrintImportResult(status, PrintTemplateDtos.Of(mapper, template, full: true), warnings);
    }

    private async Task<(PrintTemplateInput Input, string DocumentType)> ReadAsync(JsonElement envelope, CancellationToken cancellationToken)
    {
        if (!string.Equals(PrintJson.Text(envelope, "format"), PrintTemplatePortability.Format, StringComparison.Ordinal))
        {
            throw await RejectAsync("import_format", cancellationToken).ConfigureAwait(false);
        }

        if (PrintJson.Get(envelope, "schema_version") is not { ValueKind: JsonValueKind.Number } version
            || !version.TryGetInt32(out var schema)
            || schema is < 1 or > PrintTemplatePortability.SchemaVersion)
        {
            throw await RejectAsync("import_version", cancellationToken).ConfigureAwait(false);
        }

        var input = PrintJson.Get(envelope, "template") is { ValueKind: JsonValueKind.Object } template ? PrintTemplatePortability.Input(template) : null;
        var type = input?.DocumentType.Value;
        return input is not null && type is not null && IsValid(input, type)
            ? (input, type)
            : throw await RejectAsync("import_invalid", cancellationToken).ConfigureAwait(false);
    }

    private Task<Exceptions.RequestValidationException> RejectAsync(string code, CancellationToken cancellationToken) =>
        texts.RejectionAsync([new CustomFieldProblem("envelope", code)], cancellationToken);

    private async Task<CustomPrintTemplate?> ExistingAsync(string type, string code, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId;
        var found = await repository.ListAsync(
            t => t.TenantId == tenantId && !t.IsSystem && t.DocumentType == type && t.Code == code,
            cancellationToken).ConfigureAwait(false);
        return found.FirstOrDefault();
    }

    private CustomPrintTemplate Replace(CustomPrintTemplate template, PrintTemplateInput input)
    {
        CustomPrintTemplates.Apply(template, input);
        template.IsDefault = false;
        template.Version++;
        repository.Update(template);
        return template;
    }

    private async Task<IReadOnlyList<PrintImportWarning>> WarningsAsync(JsonElement blocks, string type, CancellationToken cancellationToken)
    {
        var warnings = new List<PrintImportWarning>();
        foreach (var group in PrintTemplatePortability.Fields(blocks, type).GroupBy(f => f.Entity, StringComparer.Ordinal))
        {
            var known = (await layouts.ActiveAsync(group.Key, cancellationToken).ConfigureAwait(false))
                .Select(d => d.Key)
                .ToHashSet(StringComparer.Ordinal);
            warnings.AddRange(group.Where(f => !known.Contains(f.Key)).Select(f => new PrintImportWarning("missing_custom_field", f.Entity, f.Key)));
        }

        return warnings;
    }
}
