// <copyright file="BulkImportSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Resolves the options of an import and reads its file.</summary>
/// <param name="files">The file store.</param>
/// <param name="texts">The texts.</param>
public sealed class BulkImportSource(IBulkFileStore files, BulkTexts texts)
{
    /// <summary>Checks that the operation is an import that was not started.</summary>
    /// <param name="operation">The operation.</param>
    /// <exception cref="ConflictException">The request cannot be applied.</exception>
    public static void EnsurePending(BulkOperation operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        if (!string.Equals(operation.Type, BulkOperationTypes.Import, StringComparison.Ordinal))
        {
            throw BulkTexts.Conflict("not_an_import");
        }

        if (!string.Equals(operation.Status, BulkOperationStatuses.Pending, StringComparison.Ordinal))
        {
            throw BulkTexts.Conflict("import_not_pending");
        }
    }

    /// <summary>Overlays the request on the stored options.</summary>
    /// <param name="operation">The operation.</param>
    /// <param name="input">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The options.</returns>
    /// <exception cref="RequestValidationException">The request cannot be applied.</exception>
    public Task<BulkImportOptions> OptionsAsync(BulkOperation operation, BulkImportInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(input);
        return OptionsCoreAsync(operation, input, cancellationToken);
    }

    /// <summary>Checks that the mapping is complete and unambiguous.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="options">The options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="RequestValidationException">The request cannot be applied.</exception>
    public Task EnsureMappingAsync(BulkEntityDefinition entity, BulkImportOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(options);
        return EnsureMappingCoreAsync(entity, options, cancellationToken);
    }

    /// <summary>Reads the uploaded file.</summary>
    /// <param name="operation">The operation.</param>
    /// <param name="options">The options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sheet.</returns>
    /// <exception cref="RequestValidationException">The request cannot be applied.</exception>
    /// <exception cref="ConflictException">The file is gone.</exception>
    public Task<BulkSheet> ReadAsync(BulkOperation operation, BulkImportOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(options);
        return ReadCoreAsync(operation, options, cancellationToken);
    }

    private async Task<BulkImportOptions> OptionsCoreAsync(BulkOperation operation, BulkImportInput input, CancellationToken cancellationToken)
    {
        var stored = BulkJson.Deserialize<BulkOperationMetadata>(operation.MetadataJson).Options ?? new BulkImportOptions();
        var options = stored with
        {
            Mapping = input.Mapping is null ? stored.Mapping : input.Mapping.ToDictionary(p => p.Key, p => string.IsNullOrEmpty(p.Value) ? null : p.Value, StringComparer.Ordinal),
            DedupeKey = input.DedupeKey switch
            {
                null => stored.DedupeKey,
                "" => null,
                var key => key,
            },
            DedupeStrategy = input.DedupeStrategy ?? stored.DedupeStrategy,
            UpdateMode = input.UpdateMode ?? stored.UpdateMode,
            Normalizations = input.Normalizations ?? stored.Normalizations,
            Delimiter = input.Delimiter ?? stored.Delimiter,
            Encoding = input.Encoding ?? stored.Encoding,
        };
        var entity = BulkEntityRegistry.Find(operation.EntityType)!;
        return options.DedupeKey is { } dedupeKey && !entity.DedupeKeys.ContainsKey(dedupeKey)
            ? throw await texts.RejectionAsync("dedupe_key", "unknown_dedupe_key", cancellationToken).ConfigureAwait(false)
            : options;
    }

    private async Task EnsureMappingCoreAsync(BulkEntityDefinition entity, BulkImportOptions options, CancellationToken cancellationToken)
    {
        var mapped = options.Mapping.Values.Where(v => v is not null).Select(v => v!).ToList();
        if (mapped.Find(name => entity.Field(name) is null) is { } unknown)
        {
            throw await texts.RejectionAsync("mapping", "unknown_field", cancellationToken, new Dictionary<string, string>(StringComparer.Ordinal) { ["field"] = unknown }).ConfigureAwait(false);
        }

        if (mapped.Distinct(StringComparer.Ordinal).Take(mapped.Count).Count() != mapped.Count)
        {
            throw await texts.RejectionAsync("mapping", "duplicate_mapping", cancellationToken).ConfigureAwait(false);
        }

        var missing = entity.Fields.Where(f => f.Required && !mapped.Contains(f.Name, StringComparer.Ordinal)).Select(f => f.Name).ToList();
        if (entity.AtLeastOne.Count > 0 && !entity.AtLeastOne.Any(name => mapped.Contains(name, StringComparer.Ordinal)))
        {
            missing.Add(string.Join('|', entity.AtLeastOne));
        }

        if (missing.Count > 0)
        {
            throw await texts.RejectionAsync("mapping", "mapping_incomplete", cancellationToken, new Dictionary<string, string>(StringComparer.Ordinal) { ["fields"] = string.Join(", ", missing) }).ConfigureAwait(false);
        }
    }

    private async Task<BulkSheet> ReadCoreAsync(BulkOperation operation, BulkImportOptions options, CancellationToken cancellationToken)
    {
        var content = await files.ReadAsync(operation.FilePath!, cancellationToken).ConfigureAwait(false)
            ?? throw BulkTexts.Conflict("file_missing");
        try
        {
            return BulkFileReader.Read(content, BulkFileReader.Extension(operation.FileName) ?? "csv", options.Delimiter, options.Encoding);
        }
        catch (InvalidDataException)
        {
            throw await texts.RejectionAsync("file", "unreadable_file", cancellationToken).ConfigureAwait(false);
        }
    }
}
