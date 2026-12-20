// <copyright file="OcrExtractionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.DocumentManagement;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.OcrExtraction;
using FluentValidation;

namespace FatturaFacile.Api.OcrExtraction;

/// <summary>Reads the bodies of the requests of the document extraction.</summary>
public static class OcrExtractionPayload
{
    /// <summary>Reads the body of <see cref="EnqueueOcrExtractionCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<EnqueueOcrExtractionCommand> EnqueueAsync(JsonElement body, IValidator<EnqueueOcrExtractionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new EnqueueOcrExtractionCommand(reader.ReadGuid(body, "dms_document_id").Value, reader.ReadString(body, "document_category").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the form of <see cref="CaptureOcrDocumentCommand"/>.</summary>
    /// <param name="form">The form with its files.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CaptureOcrDocumentCommand> CaptureAsync(IFormCollection form, IValidator<CaptureOcrDocumentCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return CaptureCoreAsync(form, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ConfirmOcrExtractionCommand"/>.</summary>
    /// <param name="id">The job.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmOcrExtractionCommand> ConfirmAsync(Guid id, JsonElement body, IValidator<ConfirmOcrExtractionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmOcrExtractionCommand(id, ReadReviewed(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveOcrDraftCommand"/>.</summary>
    /// <param name="id">The job.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveOcrDraftCommand> DraftAsync(Guid id, JsonElement body, IValidator<SaveOcrDraftCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveOcrDraftCommand(id, ReadReviewed(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RejectOcrExtractionCommand"/>.</summary>
    /// <param name="id">The job.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectOcrExtractionCommand> RejectAsync(Guid id, JsonElement body, IValidator<RejectOcrExtractionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectOcrExtractionCommand(id, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateOcrConfigurationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateOcrConfigurationCommand> ConfigurationAsync(JsonElement body, IValidator<UpdateOcrConfigurationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateOcrConfigurationCommand(
            reader.ReadString(body, "primary_provider").Value,
            reader.ReadString(body, "fallback_provider").Value,
            ReadProviderSettings(reader, body),
            reader.ReadDecimal(body, "auto_confirm_confidence_threshold").Value,
            reader.ReadBoolean(body, "auto_confirm_enabled").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ReceiveInboundEmailCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReceiveInboundEmailCommand> InboundEmailAsync(JsonElement body, IValidator<ReceiveInboundEmailCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var attachments = reader.ReadArray(body, "attachments").Value?
            .Select((item, index) =>
            {
                var key = "attachments." + index.ToString(CultureInfo.InvariantCulture) + ".";
                return new OcrInboundAttachment(
                    reader.ReadString(item, "filename", key + "filename").Value,
                    reader.ReadString(item, "content_type", key + "content_type").Value,
                    reader.ReadString(item, "content_base64", key + "content_base64").Value);
            })
            .ToList();
        var command = new ReceiveInboundEmailCommand(
            reader.ReadString(body, "to").Value,
            reader.ReadString(body, "from").Value,
            reader.ReadString(body, "subject").Value,
            reader.ReadString(body, "message_id").Value,
            attachments);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static async Task<CaptureOcrDocumentCommand> CaptureCoreAsync(IFormCollection form, IValidator<CaptureOcrDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var body = DmsFormJson.ToJson(form);
        var reader = new JsonFieldReader();
        var pages = new List<DmsUpload>();
        foreach (var page in form.Files.Where(IsPage))
        {
            pages.Add((await DmsDocumentPayload.ReadFileAsync(page, cancellationToken).ConfigureAwait(false))!);
        }

        var command = new CaptureOcrDocumentCommand(
            await DmsDocumentPayload.ReadFileAsync(form.Files.GetFile("file"), cancellationToken).ConfigureAwait(false),
            pages,
            reader.ReadString(body, "document_category").Value,
            reader.ReadString(body, "client_reference").Value,
            reader.ReadDate(body, "captured_at").Value,
            reader.ReadString(body, "device").Value);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    private static bool IsPage(IFormFile file) =>
        string.Equals(file.Name, "pages", StringComparison.Ordinal) || file.Name.StartsWith("pages[", StringComparison.Ordinal);

    private static Dictionary<string, OcrProviderSettingsInput>? ReadProviderSettings(JsonFieldReader reader, JsonElement body)
    {
        var settings = reader.ReadObject(body, "provider_settings").Value;
        if (settings is null)
        {
            return null;
        }

        var result = new Dictionary<string, OcrProviderSettingsInput>(StringComparer.Ordinal);
        foreach (var (name, item) in settings)
        {
            var prefix = "provider_settings." + name + ".";
            result[name] = new OcrProviderSettingsInput(
                reader.ReadString(item, "endpoint", prefix + "endpoint").Value,
                reader.ReadString(item, "model", prefix + "model").Value,
                reader.ReadString(item, "api_key", prefix + "api_key"),
                reader.ReadString(item, "languages", prefix + "languages").Value);
        }

        return result;
    }

    private static OcrReviewedDocument ReadReviewed(JsonFieldReader reader, JsonElement body) =>
        new(
            reader.ReadString(body, "category").Value,
            reader.ReadGuid(body, "vendor_id").Value,
            ReadHeader(reader, body),
            ReadTotals(reader, body),
            ReadLines(reader, body),
            reader.ReadNullableGuidList(body, "purchase_order_ids").Value,
            reader.ReadNullableGuidList(body, "goods_receipt_ids").Value,
            reader.ReadString(body, "match_override_reason").Value,
            reader.ReadGuid(body, "expense_category_id").Value,
            reader.ReadGuid(body, "rfq_id").Value,
            reader.ReadGuid(body, "warehouse_id").Value);

    private static OcrReviewedHeader? ReadHeader(JsonFieldReader reader, JsonElement body)
    {
        return reader.ReadStructure(body, "header").Value is { ValueKind: JsonValueKind.Object } header
            ? new OcrReviewedHeader(
                reader.ReadString(header, "number", "header.number").Value,
                Day(reader.ReadDate(header, "issue_date", "header.issue_date").Value),
                Day(reader.ReadDate(header, "due_date", "header.due_date").Value),
                reader.ReadString(header, "currency", "header.currency").Value,
                reader.ReadString(header, "qr_reference", "header.qr_reference").Value)
            : null;
    }

    private static OcrReviewedTotals? ReadTotals(JsonFieldReader reader, JsonElement body)
    {
        return reader.ReadStructure(body, "totals").Value is { ValueKind: JsonValueKind.Object } totals
            ? new OcrReviewedTotals(
                reader.ReadDecimal(totals, "net", "totals.net").Value,
                reader.ReadDecimal(totals, "vat", "totals.vat").Value,
                reader.ReadDecimal(totals, "gross", "totals.gross").Value)
            : null;
    }

    private static List<OcrReviewedLine>? ReadLines(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "lines").Value?
            .Select((line, index) =>
            {
                var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
                return new OcrReviewedLine(
                    reader.ReadString(line, "description", prefix + "description").Value,
                    reader.ReadDecimal(line, "quantity", prefix + "quantity").Value,
                    reader.ReadDecimal(line, "unit_price", prefix + "unit_price").Value,
                    reader.ReadDecimal(line, "net_amount", prefix + "net_amount").Value,
                    reader.ReadDecimal(line, "vat_rate", prefix + "vat_rate").Value,
                    reader.ReadGuid(line, "gl_account_id", prefix + "gl_account_id").Value,
                    reader.ReadGuid(line, "vat_code_id", prefix + "vat_code_id").Value,
                    reader.ReadGuid(line, "cost_center_id", prefix + "cost_center_id").Value,
                    reader.ReadGuid(line, "purchase_order_line_id", prefix + "purchase_order_line_id").Value,
                    reader.ReadGuid(line, "rfq_line_id", prefix + "rfq_line_id").Value,
                    reader.ReadInt(line, "source_line_index", prefix + "source_line_index").Value);
            })
            .ToList();

    private static DateOnly? Day(DateTime? value) => value is { } date ? DateOnly.FromDateTime(date) : null;
}
