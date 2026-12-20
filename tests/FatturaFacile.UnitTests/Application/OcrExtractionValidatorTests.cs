// <copyright file="OcrExtractionValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.OcrExtraction;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the requests of the document extraction.</summary>
public sealed class OcrExtractionValidatorTests
{
    private static readonly OcrReviewedHeader Header = new("N1", new DateOnly(2026, 3, 1), null, "CHF", null);
    private static readonly OcrReviewedLine Line = new("Item", 1m, 2m, 2m, 8.1m, null, null, null, null, null, 0);

    /// <summary>The inbox accepts the inbox states, one job and up to 100 rows.</summary>
    [Fact]
    public void Inbox_ChecksTheFilters()
    {
        var validator = new ListOcrInboxQueryValidator();

        Assert.True(validator.Validate(new ListOcrInboxQuery(new GridRequest(), null, null)).IsValid);
        Assert.True(validator.Validate(new ListOcrInboxQuery(new GridRequest(1, 100), "failed", Guid.NewGuid())).IsValid);
        Assert.Equal("status", Assert.Single(validator.Validate(new ListOcrInboxQuery(new GridRequest(), "confirmed", null)).Errors).PropertyName);
        Assert.Equal("job_id", Assert.Single(validator.Validate(new ListOcrInboxQuery(new GridRequest(), null, Guid.Empty)).Errors).PropertyName);
        Assert.Equal("per_page", Assert.Single(validator.Validate(new ListOcrInboxQuery(new GridRequest { PerPage = 101 }, null, null)).Errors).PropertyName);
    }

    /// <summary>A document needs an id and a known category.</summary>
    [Fact]
    public void Enqueue_ChecksTheDocumentAndTheCategory()
    {
        var validator = new EnqueueOcrExtractionCommandValidator();

        Assert.True(validator.Validate(new EnqueueOcrExtractionCommand(Guid.NewGuid(), null)).IsValid);
        Assert.True(validator.Validate(new EnqueueOcrExtractionCommand(Guid.NewGuid(), "other")).IsValid);
        Assert.Equal("dms_document_id", Assert.Single(validator.Validate(new EnqueueOcrExtractionCommand(null, null)).Errors).PropertyName);
        Assert.Equal("dms_document_id", Assert.Single(validator.Validate(new EnqueueOcrExtractionCommand(Guid.Empty, null)).Errors).PropertyName);
        Assert.Equal("document_category", Assert.Single(validator.Validate(new EnqueueOcrExtractionCommand(Guid.NewGuid(), "x")).Errors).PropertyName);
    }

    /// <summary>A capture needs a file or pages that can be embedded.</summary>
    [Fact]
    public void Capture_ChecksTheFilesAndTheText()
    {
        var validator = new CaptureOcrDocumentCommandValidator();
        var png = new DmsUpload("p.png", new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x00 });

        Assert.True(validator.Validate(new CaptureOcrDocumentCommand(new DmsUpload("a.pdf", "%PDF-1"u8.ToArray()), null, null, "ref", null, "dev")).IsValid);
        Assert.Contains(validator.Validate(new CaptureOcrDocumentCommand(null, null, null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "file", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureOcrDocumentCommand(new DmsUpload("a.exe", new byte[] { 1 }), null, null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "file", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureOcrDocumentCommand(null, [png], null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "pages.0", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureOcrDocumentCommand(null, [new DmsUpload("a.gif", "GIF8"u8.ToArray())], null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "pages.0", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureOcrDocumentCommand(null, [.. Enumerable.Repeat(png, 21)], null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "pages", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureOcrDocumentCommand(null, [new DmsUpload("big.jpg", new byte[(15360 * 1024) + 1])], null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "pages.0", StringComparison.Ordinal));
        var errors = validator.Validate(new CaptureOcrDocumentCommand(new DmsUpload("a.pdf", "%PDF-1"u8.ToArray()), null, "x", new string('a', 121), null, new string('b', 121))).Errors;
        Assert.Equal(["document_category", "client_reference", "device"], errors.Select(e => e.PropertyName));
    }

    /// <summary>The settings need a known primary engine and a different, known fallback.</summary>
    [Fact]
    public void Configuration_ChecksTheEngines()
    {
        var validator = new UpdateOcrConfigurationCommandValidator();
        var good = new Dictionary<string, OcrProviderSettingsInput> { ["tesseract"] = new("https://x.test", "m", new Optional<string?>("key"), "ita+deu") };
        var bad = new Dictionary<string, OcrProviderSettingsInput>
        {
            ["tesseract"] = new("ftp://x.test", new string('m', 101), new Optional<string?>(new string('k', 501)), "ITA"),
            ["unknown"] = new(null, null, default, null),
            ["aws_textract"] = new(new string('h', 300), null, default, new string('a', 51)),
        };

        Assert.True(validator.Validate(new UpdateOcrConfigurationCommand("native", "tesseract", good, 95m, true)).IsValid);
        Assert.True(validator.Validate(new UpdateOcrConfigurationCommand("native", null, null, null, null)).IsValid);
        Assert.Equal("primary_provider", Assert.Single(validator.Validate(new UpdateOcrConfigurationCommand(null, null, null, null, null)).Errors).PropertyName);
        Assert.Equal("primary_provider", Assert.Single(validator.Validate(new UpdateOcrConfigurationCommand("x", null, null, null, null)).Errors).PropertyName);
        Assert.Equal("fallback_provider", Assert.Single(validator.Validate(new UpdateOcrConfigurationCommand("native", "x", null, null, null)).Errors).PropertyName);
        Assert.Equal("fallback_provider", Assert.Single(validator.Validate(new UpdateOcrConfigurationCommand("native", "native", null, null, null)).Errors).PropertyName);
        Assert.Equal("auto_confirm_confidence_threshold", Assert.Single(validator.Validate(new UpdateOcrConfigurationCommand("native", null, null, 49m, null)).Errors).PropertyName);
        Assert.Equal("auto_confirm_confidence_threshold", Assert.Single(validator.Validate(new UpdateOcrConfigurationCommand("native", null, null, 101m, null)).Errors).PropertyName);
        var names = validator.Validate(new UpdateOcrConfigurationCommand("native", null, bad, null, null)).Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("provider_settings.tesseract.endpoint", names);
        Assert.Contains("provider_settings.tesseract.model", names);
        Assert.Contains("provider_settings.tesseract.api_key", names);
        Assert.Contains("provider_settings.tesseract.languages", names);
        Assert.Contains("provider_settings.unknown", names);
        Assert.Contains("provider_settings.aws_textract.endpoint", names);
        Assert.Contains("provider_settings.aws_textract.languages", names);
    }

    /// <summary>A reviewed document needs its header and lines and the totals have to add up.</summary>
    [Fact]
    public void Review_ChecksTheDocument()
    {
        var confirm = new ConfirmOcrExtractionCommandValidator();
        var draft = new SaveOcrDraftCommandValidator();
        var valid = new OcrReviewedDocument("other", Guid.NewGuid(), Header, new OcrReviewedTotals(100m, 22m, 122.04m), [Line], [Guid.NewGuid()], [Guid.NewGuid()], "ok", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        Assert.True(confirm.Validate(new ConfirmOcrExtractionCommand(Guid.NewGuid(), valid)).IsValid);
        Assert.True(draft.Validate(new SaveOcrDraftCommand(Guid.NewGuid(), valid)).IsValid);
        Assert.True(confirm.Validate(new ConfirmOcrExtractionCommand(Guid.NewGuid(), valid with { Totals = new OcrReviewedTotals(100m, null, 50m) })).IsValid);
        Assert.Equal("totals.gross", Assert.Single(confirm.Validate(new ConfirmOcrExtractionCommand(Guid.NewGuid(), valid with { Totals = new OcrReviewedTotals(100m, 22m, 130m) })).Errors).PropertyName);
        Assert.True(draft.Validate(new SaveOcrDraftCommand(Guid.NewGuid(), valid with { Totals = new OcrReviewedTotals(100m, 22m, 130m) })).IsValid);
        Assert.Equal(["header", "lines"], confirm.Validate(new ConfirmOcrExtractionCommand(Guid.NewGuid(), null!)).Errors.Select(e => e.PropertyName));
    }

    /// <summary>Every rule of the reviewed document names its field.</summary>
    [Fact]
    public void Review_NamesTheFieldsThatFail()
    {
        var validator = new SaveOcrDraftCommandValidator();
        var empty = Guid.Empty;
        var broken = new OcrReviewedDocument(
            "x",
            empty,
            new OcrReviewedHeader(new string('n', 101), null, null, "EU", new string('q', 51)),
            null,
            [
                new OcrReviewedLine(null, null, null, null, 101m, empty, empty, empty, empty, empty, -1),
                new OcrReviewedLine(new string('d', 501), null, null, null, -1m, null, null, null, null, null, null),
            ],
            [null],
            [empty],
            new string('m', 501),
            empty,
            empty,
            empty);

        var names = validator.Validate(new SaveOcrDraftCommand(Guid.NewGuid(), broken)).Errors.ConvertAll(e => e.PropertyName);

        string[] expected =
        [
            "category", "vendor_id", "expense_category_id", "rfq_id", "warehouse_id", "header.number", "header.issue_date", "header.currency",
            "header.qr_reference", "lines.0.description", "lines.0.vat_rate", "lines.0.source_line_index", "lines.0.gl_account_id", "lines.0.vat_code_id",
            "lines.0.cost_center_id", "lines.0.purchase_order_line_id", "lines.0.rfq_line_id", "lines.1.description", "lines.1.vat_rate",
            "purchase_order_ids", "goods_receipt_ids", "match_override_reason",
        ];
        Assert.All(expected, name => Assert.Contains(name, names));
        Assert.Contains("header", validator.Validate(new SaveOcrDraftCommand(Guid.NewGuid(), broken with { Header = null })).Errors.Select(e => e.PropertyName));
        Assert.Contains("header.currency", validator.Validate(new SaveOcrDraftCommand(Guid.NewGuid(), broken with { Header = Header with { Currency = null } })).Errors.Select(e => e.PropertyName));
        Assert.Contains("lines", validator.Validate(new SaveOcrDraftCommand(Guid.NewGuid(), broken with { Lines = null })).Errors.Select(e => e.PropertyName));
        Assert.Contains("lines", validator.Validate(new SaveOcrDraftCommand(Guid.NewGuid(), broken with { Lines = [] })).Errors.Select(e => e.PropertyName));
        Assert.Contains("lines", validator.Validate(new SaveOcrDraftCommand(Guid.NewGuid(), broken with { Lines = [.. Enumerable.Repeat(Line, 501)] })).Errors.Select(e => e.PropertyName));
    }

    /// <summary>A rejection needs a reason.</summary>
    [Fact]
    public void Reject_NeedsAReason()
    {
        var validator = new RejectOcrExtractionCommandValidator();

        Assert.True(validator.Validate(new RejectOcrExtractionCommand(Guid.NewGuid(), "duplicate")).IsValid);
        Assert.Equal("reason", Assert.Single(validator.Validate(new RejectOcrExtractionCommand(Guid.NewGuid(), null)).Errors).PropertyName);
        Assert.Equal("reason", Assert.Single(validator.Validate(new RejectOcrExtractionCommand(Guid.NewGuid(), new string('r', 501))).Errors).PropertyName);
    }

    /// <summary>An inbound e-mail needs a recipient, a message id and attachments.</summary>
    [Fact]
    public void InboundEmail_ChecksTheMessage()
    {
        var validator = new ReceiveInboundEmailCommandValidator();
        var attachment = new OcrInboundAttachment("a.pdf", "application/pdf", "AAAA");

        Assert.True(validator.Validate(new ReceiveInboundEmailCommand("ocr-x@y.test", "me@y.test", "Hi", "m1", [attachment])).IsValid);
        Assert.True(validator.Validate(new ReceiveInboundEmailCommand("ocr-x@y.test", null, null, "m1", [attachment])).IsValid);
        var names = validator.Validate(new ReceiveInboundEmailCommand(null, new string('f', 256), new string('s', 501), " ", null)).Errors.ConvertAll(e => e.PropertyName);
        Assert.Equal(["to", "from", "subject", "message_id", "attachments"], names);
        Assert.Contains("attachments", validator.Validate(new ReceiveInboundEmailCommand("t", null, null, "m", [])).Errors.Select(e => e.PropertyName));
        Assert.Contains("attachments", validator.Validate(new ReceiveInboundEmailCommand("t", null, null, "m", [.. Enumerable.Repeat(attachment, 21)])).Errors.Select(e => e.PropertyName));
        var items = validator.Validate(new ReceiveInboundEmailCommand("t", null, null, "m", [new OcrInboundAttachment(null, new string('c', 101), null)])).Errors.ConvertAll(e => e.PropertyName);
        Assert.Equal(["attachments.0.filename", "attachments.0.content_type", "attachments.0.content_base64"], items);
    }
}
