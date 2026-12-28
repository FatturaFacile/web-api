// <copyright file="CreateBulkExportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="CreateBulkExportCommand"/> inside the request.</summary>
/// <param name="selector">The record selector.</param>
/// <param name="adapters">The record sources.</param>
/// <param name="operations">The operations.</param>
/// <param name="files">The file store.</param>
/// <param name="texts">The texts.</param>
/// <param name="guard">The scope guard.</param>
/// <param name="reader">The operation reader.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateBulkExportCommandHandler(
    BulkRecordSelector selector,
    BulkRecordAdapters adapters,
    IRepository<BulkOperation> operations,
    IBulkFileStore files,
    BulkTexts texts,
    BulkScopeGuard guard,
    BulkOperationReader reader,
    ITenantProvider tenant,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateBulkExportCommand, BulkOperationDto>
{
    /// <inheritdoc/>
    public Task<BulkOperationDto> Handle(CreateBulkExportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<BulkOperationDto> HandleCoreAsync(BulkExportInput input, CancellationToken cancellationToken)
    {
        var entity = BulkEntityRegistry.Find(input.Entity)!;
        if (!entity.Exportable)
        {
            throw await texts.RejectionAsync("entity", "entity_not_exportable", cancellationToken).ConfigureAwait(false);
        }

        var columns = input.Columns is { Count: > 0 } chosen ? chosen : entity.Fields.Select(f => f.Name).ToArray();
        if (columns.FirstOrDefault(c => entity.Field(c) is null) is { } unknown)
        {
            throw await texts.RejectionAsync("columns", "unknown_field", cancellationToken, new Dictionary<string, string>(StringComparer.Ordinal) { ["field"] = unknown }).ConfigureAwait(false);
        }

        var filters = input.Filters?.Where(p => BulkJsonValues.Text(p.Value) is not null)
            .ToDictionary(p => p.Key, p => BulkJsonValues.Text(p.Value)!, StringComparer.Ordinal);
        var options = new BulkExportOptions(input.Format!, input.Delimiter ?? ";", input.Bom ?? true, columns, filters, input.Search);
        var records = await selector.SelectAsync(entity, input, cancellationToken).ConfigureAwait(false);
        var content = await WriteAsync(entity, options, records, cancellationToken).ConfigureAwait(false);

        var now = DateTime.UtcNow;
        var operation = new BulkOperation
        {
            UserId = currentUser.UserId,
            Type = BulkOperationTypes.Export,
            EntityType = entity.Key,
            Status = BulkOperationStatuses.Completed,
            FileName = $"export-{entity.Key}-{now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)}.{options.Format}",
            TotalRows = records.Count,
            ProcessedRows = records.Count,
            SuccessRows = records.Count,
            StartedAt = now,
            CompletedAt = now,
            MetadataJson = BulkJson.Serialize(new BulkOperationMetadata { Export = options, Scope = guard.Capture(entity.Key) }),
        };
        operation.OutputPath = $"{tenant.TenantId:N}/{operation.Id:N}/output.{options.Format}";
        await files.SaveAsync(operation.OutputPath, content, cancellationToken).ConfigureAwait(false);
        await operations.AddAsync(operation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(operation, cancellationToken).ConfigureAwait(false);
    }

    private async Task<byte[]> WriteAsync(BulkEntityDefinition entity, BulkExportOptions options, IReadOnlyList<BulkRecord> records, CancellationToken cancellationToken)
    {
        var fields = options.Columns.Select(c => entity.Field(c)!).ToList();
        var labels = new Dictionary<string, IReadOnlyDictionary<Guid, string>>(StringComparer.Ordinal);
        var headers = new List<string>();
        foreach (var field in fields)
        {
            headers.Add(await texts.TextAsync("FIELD." + field.Name, locale: null, parameters: null, cancellationToken).ConfigureAwait(false));
            if (field.LookupEntity is { } source && !labels.ContainsKey(source))
            {
                labels[source] = await adapters.For(source).LabelsAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        object? Cell(BulkRecord record, BulkField field)
        {
            var value = record.Values.GetValueOrDefault(field.Column);
            return field.LookupEntity is { } source && Guid.TryParse(value, out var id) ? labels[source].GetValueOrDefault(id) : value;
        }

        var rows = records.Select(r => (IReadOnlyList<object?>)[.. fields.Select(f => Cell(r, f))]).ToList();
        return string.Equals(options.Format, "xlsx", StringComparison.Ordinal)
            ? new XlsxWorkbookWriter().AddSheet(entity.Key, headers, rows).ToArray()
            : BulkCsvWriter.Write([headers, .. rows], options.Delimiter, options.Bom);
    }
}
