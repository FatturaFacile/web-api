// <copyright file="PlmDocumentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Plm.CadImports;
using FatturaFacile.Application.Plm.Documents;
using FluentValidation;

namespace FatturaFacile.Api.Plm;

/// <summary>Reads the bodies of the technical document and CAD import requests.</summary>
public static class PlmDocumentPayload
{
    private static readonly string[] Immutable = ["mfg_item_id", "revision_id", "code", "file"];

    /// <summary>Reads an uploaded file, up to one byte over the limit.</summary>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or null when none was sent.</returns>
    public static async Task<DocumentFile?> ReadFileAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        var buffer = new byte[(int)Math.Min(file.Length, DocumentUploadRules.MaxBytes + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new DocumentFile(file.FileName, file.ContentType, buffer);
    }

    /// <summary>Reads the form of a new document.</summary>
    /// <param name="form">The form.</param>
    /// <param name="file">The file.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateDocumentCommand> CreateAsync(IFormCollection form, DocumentFile? file, IValidator<CreateDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var body = ToJson(form);
        var reader = new JsonFieldReader();
        var command = new CreateDocumentCommand
        {
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            RevisionId = reader.ReadGuid(body, "revision_id"),
            Code = reader.ReadString(body, "code"),
            Title = reader.ReadString(body, "title"),
            Category = reader.ReadString(body, "category"),
            Description = reader.ReadString(body, "description"),
            ChangeNote = reader.ReadString(body, "change_note"),
            File = file,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the form of a new version.</summary>
    /// <param name="id">The document.</param>
    /// <param name="form">The form.</param>
    /// <param name="file">The file.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddDocumentVersionCommand> VersionAsync(Guid id, IFormCollection form, DocumentFile? file, IValidator<AddDocumentVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddDocumentVersionCommand { Id = id, ChangeNote = reader.ReadString(ToJson(form), "change_note"), File = file };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a metadata change.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateDocumentCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateDocumentCommand
        {
            Id = id,
            Title = reader.ReadString(body, "title"),
            Category = reader.ReadString(body, "category"),
            Description = reader.ReadString(body, "description"),
            Prohibited = body.ValueKind == JsonValueKind.Object ? [.. Immutable.Where(name => body.TryGetProperty(name, out _))] : [],
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a decision.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DecideDocumentCommand> DecisionAsync(Guid id, JsonElement body, IValidator<DecideDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DecideDocumentCommand { Id = id, Decision = reader.ReadString(body, "decision"), Comment = reader.ReadString(body, "comment") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a CAD import.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportCadBomCommand> CadImportAsync(JsonElement body, IValidator<ImportCadBomCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var parts = reader.ReadArray(body, "parts");
        var command = new ImportCadBomCommand
        {
            CadSourceSystem = reader.ReadString(body, "cad_source_system"),
            ProductCode = reader.ReadString(body, "product_code"),
            RevisionCode = reader.ReadString(body, "revision_code"),
            BomName = reader.ReadString(body, "bom_name"),
            RawPayload = reader.ReadString(body, "raw_payload"),
            PayloadFormat = reader.ReadString(body, "payload_format"),
            Parts = Parts(reader, parts),
            SourceFileMetadata = reader.ReadStructure(body, "source_file_metadata"),
            CadAttachments = reader.ReadStructure(body, "cad_attachments"),
            AutoCreateMissingParts = reader.ReadBoolean(body, "auto_create_missing_parts"),
            CommitToMbom = reader.ReadBoolean(body, "commit_to_mbom"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<CadPartInput>?> Parts(JsonFieldReader reader, Optional<IReadOnlyList<JsonElement>?> lines)
    {
        if (!lines.HasValue)
        {
            return default;
        }

        IReadOnlyList<CadPartInput>? parts = lines.Value is null ? null : [.. lines.Value.Select((line, index) => Part(reader, line, index))];
        return new Optional<IReadOnlyList<CadPartInput>?>(parts);
    }

    private static CadPartInput Part(JsonFieldReader reader, JsonElement line, int index)
    {
        var prefix = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"parts.{index}.");
        return new CadPartInput
        {
            ItemCode = reader.ReadString(line, "item_code", prefix + "item_code"),
            Name = reader.ReadString(line, "name", prefix + "name"),
            Quantity = reader.ReadDecimal(line, "quantity", prefix + "quantity"),
            Uom = reader.ReadString(line, "uom", prefix + "uom"),
            UnitCost = reader.ReadDecimal(line, "unit_cost", prefix + "unit_cost"),
            Level = reader.ReadInt(line, "level", prefix + "level"),
            ParentCode = reader.ReadString(line, "parent_code", prefix + "parent_code"),
            DrawingNumber = reader.ReadString(line, "drawing_number", prefix + "drawing_number"),
            RohsCompliant = reader.ReadBoolean(line, "rohs_compliant", prefix + "rohs_compliant"),
            ReachCompliant = reader.ReadBoolean(line, "reach_compliant", prefix + "reach_compliant"),
            ConflictMineralsCompliant = reader.ReadBoolean(line, "conflict_minerals_compliant", prefix + "conflict_minerals_compliant"),
        };
    }

    private static JsonElement ToJson(IFormCollection form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return JsonSerializer.SerializeToElement(form.ToDictionary(f => f.Key, f => f.Value.ToString(), StringComparer.Ordinal));
    }
}
