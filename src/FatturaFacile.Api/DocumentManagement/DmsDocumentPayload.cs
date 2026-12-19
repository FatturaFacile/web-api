// <copyright file="DmsDocumentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Api.DocumentManagement;

/// <summary>Reads the bodies and forms of the document routes into commands.</summary>
public static class DmsDocumentPayload
{
    /// <summary>Reads the form of <see cref="CreateDocumentCommand"/>.</summary>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<CreateDocumentCommand> CreateAsync(IFormFile? upload, IFormCollection form, IValidator<CreateDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var body = DmsFormJson.ToJson(form);
        var reader = new JsonFieldReader();
        var command = new CreateDocumentCommand(
            reader.ReadString(body, "title").Value,
            await ReadFileAsync(upload, cancellationToken).ConfigureAwait(false),
            reader.ReadString(body, "comment").Value,
            reader.ReadBoolean(body, "allow_duplicate").Value,
            reader.ReadBoolean(body, "is_confidential").Value);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the form of <see cref="CaptureDocumentCommand"/>.</summary>
    /// <param name="upload">The uploaded picture.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<CaptureDocumentCommand> CaptureAsync(IFormFile? upload, IFormCollection form, IValidator<CaptureDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var body = DmsFormJson.ToJson(form);
        var reader = new JsonFieldReader();
        var command = new CaptureDocumentCommand(
            await ReadFileAsync(upload, cancellationToken).ConfigureAwait(false),
            reader.ReadString(body, "title").Value,
            reader.ReadString(body, "document_type").Value,
            reader.ReadGuid(body, "folder_id").Value,
            reader.ReadBoolean(body, "is_confidential").Value,
            reader.ReadBoolean(body, "allow_duplicate").Value,
            reader.ReadNullableGuidList(body, "tag_ids").Value,
            reader.ReadString(body, "linkable_type").Value,
            reader.ReadGuid(body, "linkable_id").Value,
            ReadCapture(reader, body));
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the body of <see cref="ImportAttachmentCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportAttachmentCommand> ImportAsync(JsonElement body, IValidator<ImportAttachmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ImportAttachmentCommand(reader.ReadGuid(body, "attachment_id").Value, reader.ReadGuid(body, "folder_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateDocumentCommand"/>.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateDocumentCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateDocumentCommand(
            id,
            reader.ReadString(body, "title"),
            reader.ReadString(body, "status"),
            reader.ReadBoolean(body, "is_confidential"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RequestApprovalCommand"/>.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RequestApprovalCommand> RequestApprovalAsync(Guid id, JsonElement body, IValidator<RequestApprovalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RequestApprovalCommand(id, reader.ReadGuid(body, "template_id").Value, reader.ReadString(body, "note").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CheckOutDocumentCommand"/>.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CheckOutDocumentCommand> CheckOutAsync(Guid id, JsonElement body, IValidator<CheckOutDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CheckOutDocumentCommand(id, reader.ReadString(body, "note").Value, reader.ReadInt(body, "expires_in_minutes").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the form of <see cref="CheckInDocumentCommand"/>.</summary>
    /// <param name="id">The document.</param>
    /// <param name="upload">The uploaded file, if any.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<CheckInDocumentCommand> CheckInAsync(Guid id, IFormFile? upload, IFormCollection form, IValidator<CheckInDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var body = DmsFormJson.ToJson(form);
        var reader = new JsonFieldReader();
        var command = new CheckInDocumentCommand(
            id,
            await ReadFileAsync(upload, cancellationToken).ConfigureAwait(false),
            reader.ReadString(body, "comment").Value);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the form of <see cref="AddDocumentVersionCommand"/>.</summary>
    /// <param name="id">The document.</param>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<AddDocumentVersionCommand> AddVersionAsync(Guid id, IFormFile? upload, IFormCollection form, IValidator<AddDocumentVersionCommand> validator, CancellationToken cancellationToken)
    {
        var body = DmsFormJson.ToJson(form);
        var reader = new JsonFieldReader();
        var command = new AddDocumentVersionCommand(
            id,
            await ReadFileAsync(upload, cancellationToken).ConfigureAwait(false),
            reader.ReadString(body, "comment").Value);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the body of <see cref="PlaceLegalHoldCommand"/>.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PlaceLegalHoldCommand> LegalHoldAsync(Guid id, JsonElement body, IValidator<PlaceLegalHoldCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PlaceLegalHoldCommand(id, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddDocumentLinkCommand"/>.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddDocumentLinkCommand> LinkAsync(Guid id, JsonElement body, IValidator<AddDocumentLinkCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddDocumentLinkCommand(id, reader.ReadString(body, "linkable_type").Value, reader.ReadGuid(body, "linkable_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an uploaded file into memory, never more than one byte past the size limit.</summary>
    /// <param name="file">The uploaded file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The upload, or <see langword="null"/> when nothing was sent.</returns>
    public static async Task<DmsUpload?> ReadFileAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        // Only one byte more than the limit is read, so an oversized upload fails the size rule without being held whole.
        var buffer = new byte[(int)Math.Min(file.Length, (DmsFileRules.MaxKilobytes * 1024L) + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new DmsUpload(file.FileName, buffer);
    }

    private static DmsCaptureInput? ReadCapture(JsonFieldReader reader, JsonElement body)
    {
        var structure = reader.ReadStructure(body, "capture").Value;
        if (structure is not { ValueKind: JsonValueKind.Object } capture)
        {
            return null;
        }

        var corners = reader.ReadArray(capture, "corners", "capture.corners").Value?
            .Select((item, index) => new DmsCaptureCorner(
                reader.ReadDecimal(item, "x", string.Create(CultureInfo.InvariantCulture, $"capture.corners.{index}.x")).Value,
                reader.ReadDecimal(item, "y", string.Create(CultureInfo.InvariantCulture, $"capture.corners.{index}.y")).Value))
            .ToList();
        return new DmsCaptureInput
        {
            Rotation = reader.ReadInt(capture, "rotation", "capture.rotation").Value,
            DeskewAngle = reader.ReadDecimal(capture, "deskew_angle", "capture.deskew_angle").Value,
            AutoEnhance = reader.ReadBoolean(capture, "auto_enhance", "capture.auto_enhance").Value,
            ClientCorrected = reader.ReadBoolean(capture, "client_corrected", "capture.client_corrected").Value,
            Corners = corners,
            Device = reader.ReadString(capture, "device", "capture.device").Value,
            AppVersion = reader.ReadString(capture, "app_version", "capture.app_version").Value,
            CapturedAt = reader.ReadDate(capture, "captured_at", "capture.captured_at").Value,
        };
    }
}
