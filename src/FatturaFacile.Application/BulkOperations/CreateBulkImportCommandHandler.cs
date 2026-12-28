// <copyright file="CreateBulkImportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="CreateBulkImportCommand"/>.</summary>
/// <param name="operations">The operations.</param>
/// <param name="files">The files.</param>
/// <param name="texts">The texts.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateBulkImportCommandHandler(IRepository<BulkOperation> operations, IBulkFileStore files, BulkTexts texts, ITenantProvider tenant, ICurrentUserService currentUser, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateBulkImportCommand, BulkImportDto>
{
    /// <inheritdoc/>
    public Task<BulkImportDto> Handle(CreateBulkImportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Key(string value) => string.Concat(value.Where(char.IsLetterOrDigit)).ToUpperInvariant();

    private async Task<Dictionary<string, string?>> SuggestAsync(BulkEntityDefinition entity, IReadOnlyList<string> headers, CancellationToken cancellationToken)
    {
        var index = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var field in entity.Fields)
        {
            foreach (var alias in await texts.AliasesAsync(field.Name, cancellationToken).ConfigureAwait(false))
            {
                _ = index.TryAdd(Key(alias), field.Name);
            }
        }

        var used = new HashSet<string>(StringComparer.Ordinal);
        var mapping = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var header in headers)
        {
            mapping[header] = index.TryGetValue(Key(header), out var field) && used.Add(field) ? field : null;
        }

        return mapping;
    }

    private async Task<BulkImportDto> HandleCoreAsync(CreateBulkImportCommand request, CancellationToken cancellationToken)
    {
        var entity = BulkEntityRegistry.Find(request.Entity)!;
        if (!entity.Importable)
        {
            throw await texts.RejectionAsync("entity", "entity_not_importable", cancellationToken).ConfigureAwait(false);
        }

        var name = Path.GetFileName(request.FileName ?? string.Empty);
        var extension = BulkFileReader.Extension(name)
            ?? throw await texts.RejectionAsync("file", "unsupported_file", cancellationToken).ConfigureAwait(false);

        var content = request.Content!.Value.ToArray();
        var encoding = request.Encoding ?? BulkFileReader.DetectEncoding(content);
        var delimiter = request.Delimiter ?? (string.Equals(extension, "csv", StringComparison.Ordinal) ? BulkFileReader.DetectDelimiter(content, encoding) : ",");
        BulkSheet sheet;
        try
        {
            sheet = BulkFileReader.Read(content, extension, delimiter, encoding);
        }
        catch (InvalidDataException)
        {
            throw await texts.RejectionAsync("file", "unreadable_file", cancellationToken).ConfigureAwait(false);
        }

        if (sheet.Headers.Count == 0 || sheet.Rows.Count == 0)
        {
            throw await texts.RejectionAsync("file", "empty_file", cancellationToken).ConfigureAwait(false);
        }

        if (sheet.Rows.Count > BulkFileReader.MaxRows)
        {
            throw await texts.RejectionAsync("file", "too_many_rows", cancellationToken, new Dictionary<string, string>(StringComparer.Ordinal) { ["max"] = BulkFileReader.MaxRows.ToString(CultureInfo.InvariantCulture) }).ConfigureAwait(false);
        }

        var suggested = await SuggestAsync(entity, sheet.Headers, cancellationToken).ConfigureAwait(false);
        var operation = new BulkOperation
        {
            UserId = currentUser.UserId,
            Type = BulkOperationTypes.Import,
            EntityType = entity.Key,
            FileName = name.Length > 255 ? name[^255..] : name,
            TotalRows = sheet.Rows.Count,
        };
        operation.FilePath = $"{tenant.TenantId:N}/{operation.Id:N}/source.{extension}";
        operation.MetadataJson = BulkJson.Serialize(new BulkOperationMetadata
        {
            File = new BulkFileInfo(operation.FileName, content.Length, extension, delimiter, encoding, sheet.Headers, sheet.Rows.Count),
            Options = new BulkImportOptions { Mapping = new Dictionary<string, string?>(suggested, StringComparer.Ordinal), Delimiter = delimiter, Encoding = encoding },
        });
        await files.SaveAsync(operation.FilePath, content, cancellationToken).ConfigureAwait(false);
        await operations.AddAsync(operation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BulkImportDto>(operation) with { SuggestedMapping = suggested };
    }
}
