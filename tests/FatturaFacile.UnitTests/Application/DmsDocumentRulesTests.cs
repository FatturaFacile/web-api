// <copyright file="DmsDocumentRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The file rules, locks, capture JSON and validators of the documents of the document manager.</summary>
public sealed class DmsDocumentRulesTests
{
    private static readonly DateTime Now = new(2026, 12, 19, 10, 0, 0, DateTimeKind.Utc);

    /// <summary>Each accepted type needs the signature of its format.</summary>
    [Fact]
    public void ContentTypes_NeedTheSignatureOfTheFormat()
    {
        var library = DmsFileRules.Library;
        var capture = DmsFileRules.Capture;

        Assert.Equal("application/pdf", DmsFileRules.ContentTypeOf(Text("a.PDF", "%PDF-1.7"), library));
        Assert.Equal("image/jpeg", DmsFileRules.ContentTypeOf(Upload("a.jpg", 0xFF, 0xD8, 0xFF, 0xE0), library));
        Assert.Equal("image/jpeg", DmsFileRules.ContentTypeOf(Upload("a.jpeg", 0xFF, 0xD8, 0xFF, 0xE0), capture));
        Assert.Equal("image/png", DmsFileRules.ContentTypeOf(Upload("a.png", 0x89, 0x50, 0x4E, 0x47), library));
        Assert.Equal("image/gif", DmsFileRules.ContentTypeOf(Text("a.gif", "GIF89a"), library));
        Assert.Equal("image/webp", DmsFileRules.ContentTypeOf(Text("a.webp", "RIFF1234WEBPVP8 "), capture));
        Assert.Equal("image/tiff", DmsFileRules.ContentTypeOf(Upload("a.tif", 0x49, 0x49, 0x2A, 0x00), library));
        Assert.Equal("image/tiff", DmsFileRules.ContentTypeOf(Upload("a.tiff", 0x4D, 0x4D, 0x00, 0x2A), capture));
        Assert.Equal("application/msword", DmsFileRules.ContentTypeOf(Upload("a.doc", 0xD0, 0xCF, 0x11, 0xE0), library));
        Assert.Equal("application/vnd.ms-excel", DmsFileRules.ContentTypeOf(Upload("a.xls", 0xD0, 0xCF, 0x11, 0xE0), library));
        Assert.Equal("application/vnd.ms-outlook", DmsFileRules.ContentTypeOf(Upload("a.msg", 0xD0, 0xCF, 0x11, 0xE0), library));
        Assert.Contains("wordprocessingml", DmsFileRules.ContentTypeOf(Upload("a.docx", 0x50, 0x4B, 3, 4), library), StringComparison.Ordinal);
        Assert.Contains("spreadsheetml", DmsFileRules.ContentTypeOf(Upload("a.xlsx", 0x50, 0x4B, 3, 4), library), StringComparison.Ordinal);
        Assert.Equal("application/zip", DmsFileRules.ContentTypeOf(Upload("a.zip", 0x50, 0x4B, 3, 4), library));
        Assert.Equal("text/csv", DmsFileRules.ContentTypeOf(Text("a.csv", "a;b"), library));
        Assert.Equal("text/plain", DmsFileRules.ContentTypeOf(Text("a.txt", "hello"), library));
        Assert.Equal("application/xml", DmsFileRules.ContentTypeOf(Text("a.xml", "<a/>"), library));
        Assert.Equal("message/rfc822", DmsFileRules.ContentTypeOf(Text("a.eml", "Subject: x"), library));
    }

    /// <summary>A file with the wrong signature, the wrong extension or no content is not accepted.</summary>
    [Fact]
    public void ContentTypes_RefuseWhatDoesNotMatch()
    {
        Assert.Null(DmsFileRules.ContentTypeOf(Text("a.pdf", "not a pdf"), DmsFileRules.Library));
        Assert.Null(DmsFileRules.ContentTypeOf(Text("a.exe", "%PDF"), DmsFileRules.Library));
        Assert.Null(DmsFileRules.ContentTypeOf(Text("a.webp", "RIFF1234WEBPVP8 "), DmsFileRules.Library));
        Assert.Null(DmsFileRules.ContentTypeOf(Text("a.pdf", "%PDF"), DmsFileRules.Capture));
        Assert.Null(DmsFileRules.ContentTypeOf(Text("a.webp", "RIFF"), DmsFileRules.Capture));
        Assert.Null(DmsFileRules.ContentTypeOf(Upload("a.txt", 65, 0, 66), DmsFileRules.Library));
        Assert.Null(DmsFileRules.ContentTypeOf(Upload("a.txt"), DmsFileRules.Library));
        Assert.Null(DmsFileRules.ContentTypeOf(Upload("noextension", 1), DmsFileRules.Library));
        Assert.Throws<ArgumentNullException>(() => DmsFileRules.ContentTypeOf(null!, DmsFileRules.Library));
        Assert.Throws<ArgumentNullException>(() => DmsFileRules.ContentTypeOf(Upload("a.pdf"), null!));
    }

    /// <summary>Client file names are reduced to a base name of at most 255 characters.</summary>
    [Fact]
    public void FileNames_AreReducedToTheBaseName()
    {
        Assert.Equal("c.pdf", DmsFileRules.NameOf(@"C:\docs\c.pdf"));
        Assert.Equal("c.pdf", DmsFileRules.NameOf("a/b/c.pdf"));
        Assert.Equal(255, DmsFileRules.NameOf(new string('n', 300) + ".pdf").Length);
        Assert.Equal("pdf", DmsFileRules.ExtensionOf("x/Report.PDF"));
        Assert.Equal(string.Empty, DmsFileRules.ExtensionOf("noextension"));
        Assert.Throws<ArgumentNullException>(() => DmsFileRules.NameOf(null!));
    }

    /// <summary>A lock held by another user blocks until it expires; the holder is never blocked.</summary>
    [Fact]
    public void Locks_BlockOthersUntilTheyExpire()
    {
        var holder = Guid.NewGuid();
        var document = new DmsDocument { CheckedOutBy = holder, LockExpiresAt = Now.AddHours(1) };

        Assert.True(DmsLocks.HeldByOther(document, Viewer(), Now));
        Assert.False(DmsLocks.HeldByOther(document, Viewer(holder), Now));
        document.LockExpiresAt = Now.AddMinutes(-1);
        Assert.False(DmsLocks.HeldByOther(document, Viewer(), Now));
        document.LockExpiresAt = null;
        Assert.True(DmsLocks.HeldByOther(document, Viewer(), Now));
        document.CheckedOutBy = null;
        Assert.False(DmsLocks.HeldByOther(document, Viewer(), Now));
        Assert.Throws<ArgumentNullException>(() => DmsLocks.HeldByOther(null!, Viewer(), Now));
        Assert.Throws<ArgumentNullException>(() => DmsLocks.HeldByOther(document, null!, Now));
    }

    /// <summary>Releasing a lock clears every field of it.</summary>
    [Fact]
    public void Locks_AreReleasedCompletely()
    {
        var document = new DmsDocument { CheckedOutBy = Guid.NewGuid(), CheckedOutAt = Now, CheckoutNote = "note", LockExpiresAt = Now };

        DmsLocks.Release(document);

        Assert.Null(document.CheckedOutBy);
        Assert.Null(document.CheckedOutAt);
        Assert.Null(document.CheckoutNote);
        Assert.Null(document.LockExpiresAt);
        Assert.Throws<ArgumentNullException>(() => DmsLocks.Release(null!));
    }

    /// <summary>The capture corrections are written as a JSON object and nothing is written without a capture.</summary>
    [Fact]
    public void CaptureJson_WritesTheCorrections()
    {
        var json = DmsCaptureJson.Write(new DmsCaptureInput
        {
            Rotation = 90,
            DeskewAngle = 1.5m,
            AutoEnhance = true,
            Device = "Pixel",
            CapturedAt = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc),
            Corners = [new DmsCaptureCorner(1, 2)],
        });

        Assert.Null(DmsCaptureJson.Write(null));
        Assert.Contains("\"rotation\":90", json, StringComparison.Ordinal);
        Assert.Contains("\"deskew_angle\":1.5", json, StringComparison.Ordinal);
        Assert.Contains("\"corners\":[{\"x\":1,\"y\":2}]", json, StringComparison.Ordinal);
        Assert.Contains("2026-01-02T03:04:05", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"corners\"", DmsCaptureJson.Write(new DmsCaptureInput { Rotation = 0 }), StringComparison.Ordinal);
    }

    /// <summary>Query flags are true for 1 and true, whatever the case.</summary>
    [Fact]
    public void Flags_ReadTrueAndOne()
    {
        Assert.True(DmsFlags.IsTrue("1"));
        Assert.True(DmsFlags.IsTrue("TRUE"));
        Assert.False(DmsFlags.IsTrue("0"));
        Assert.False(DmsFlags.IsTrue("false"));
        Assert.False(DmsFlags.IsTrue(null));
    }

    /// <summary>A new document needs a title and a file of an accepted type and size.</summary>
    [Fact]
    public void Create_NeedsATitleAndAFile()
    {
        var validator = new CreateDocumentCommandValidator();
        var file = Text("a.pdf", "%PDF-1.4");

        Assert.True(validator.Validate(new CreateDocumentCommand("Title", file, null, null, null)).IsValid);
        Assert.Contains(validator.Validate(new CreateDocumentCommand(null, file, null, null, null)).Errors, e => string.Equals(e.PropertyName, "title", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CreateDocumentCommand(" ", file, null, null, null)).Errors, e => string.Equals(e.PropertyName, "title", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CreateDocumentCommand(new string('t', 256), file, null, null, null)).Errors, e => string.Equals(e.PropertyName, "title", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CreateDocumentCommand("T", file, new string('c', 501), null, null)).Errors, e => string.Equals(e.PropertyName, "comment", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CreateDocumentCommand("T", null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "file", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CreateDocumentCommand("T", Text("a.exe", "x"), null, null, null)).Errors, e => string.Equals(e.PropertyName, "file", StringComparison.Ordinal));
        var tooBig = new DmsUpload("a.pdf", new byte[(DmsFileRules.MaxKilobytes * 1024) + 1]);
        Assert.Contains(validator.Validate(new CreateDocumentCommand("T", tooBig, null, null, null)).Errors, e => e.ErrorMessage.Contains("kilobytes", StringComparison.Ordinal));
    }

    /// <summary>A capture needs a picture and sane device settings.</summary>
    [Fact]
    public void Capture_ChecksThePictureAndTheSettings()
    {
        var validator = new CaptureDocumentCommandValidator();
        var picture = Upload("a.png", 0x89, 0x50, 0x4E, 0x47);
        var corners = Enumerable.Range(0, 4).Select(i => new DmsCaptureCorner(i, i)).ToList();

        Assert.True(validator.Validate(new CaptureDocumentCommand(picture, null, null, null, null, null, null, null, null, null)).IsValid);
        Assert.True(validator.Validate(new CaptureDocumentCommand(picture, "T", "type", Guid.NewGuid(), true, true, [Guid.NewGuid()], "invoice", Guid.NewGuid(), new DmsCaptureInput { Rotation = 270, DeskewAngle = -45, Corners = corners, Device = "d" })).IsValid);
        Assert.Contains(validator.Validate(new CaptureDocumentCommand(null, null, null, null, null, null, null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "file", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureDocumentCommand(picture, null, null, Guid.Empty, null, null, null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "folder_id", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureDocumentCommand(picture, null, null, null, null, null, [null], null, null, null)).Errors, e => string.Equals(e.PropertyName, "tag_ids", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureDocumentCommand(picture, null, null, null, null, null, [Guid.Empty], null, null, null)).Errors, e => string.Equals(e.PropertyName, "tag_ids", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureDocumentCommand(picture, null, null, null, null, null, null, "invoice", null, null)).Errors, e => string.Equals(e.PropertyName, "linkable_id", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureDocumentCommand(picture, null, null, null, null, null, null, null, Guid.NewGuid(), null)).Errors, e => string.Equals(e.PropertyName, "linkable_type", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureDocumentCommand(picture, null, null, null, null, null, null, null, null, new DmsCaptureInput { Rotation = 1 })).Errors, e => string.Equals(e.PropertyName, "capture.rotation", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureDocumentCommand(picture, null, null, null, null, null, null, null, null, new DmsCaptureInput { DeskewAngle = 45.1m })).Errors, e => string.Equals(e.PropertyName, "capture.deskew_angle", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CaptureDocumentCommand(picture, null, null, null, null, null, null, null, null, new DmsCaptureInput { Corners = [new DmsCaptureCorner(1, 1)] })).Errors, e => string.Equals(e.PropertyName, "capture.corners", StringComparison.Ordinal));
        var failures = validator.Validate(new CaptureDocumentCommand(picture, null, null, null, null, null, null, null, null, new DmsCaptureInput { Corners = [new DmsCaptureCorner(null, -1), .. corners.Skip(1)] })).Errors;
        Assert.Contains(failures, e => string.Equals(e.PropertyName, "capture.corners.0.x", StringComparison.Ordinal));
        Assert.Contains(failures, e => string.Equals(e.PropertyName, "capture.corners.0.y", StringComparison.Ordinal));
    }

    /// <summary>An import needs an attachment; a folder, when sent, must be a real identifier.</summary>
    [Fact]
    public void Import_NeedsAnAttachment()
    {
        var validator = new ImportAttachmentCommandValidator();

        Assert.True(validator.Validate(new ImportAttachmentCommand(Guid.NewGuid(), null)).IsValid);
        Assert.Contains(validator.Validate(new ImportAttachmentCommand(null, null)).Errors, e => string.Equals(e.PropertyName, "attachment_id", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new ImportAttachmentCommand(Guid.Empty, null)).Errors, e => string.Equals(e.PropertyName, "attachment_id", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new ImportAttachmentCommand(Guid.NewGuid(), Guid.Empty)).Errors, e => string.Equals(e.PropertyName, "folder_id", StringComparison.Ordinal));
    }

    /// <summary>An update accepts only a non-blank title and a known status.</summary>
    [Fact]
    public void Update_ChecksTheSentFields()
    {
        var validator = new UpdateDocumentCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new UpdateDocumentCommand(id, default, default, default)).IsValid);
        Assert.True(validator.Validate(new UpdateDocumentCommand(id, new Optional<string?>("T"), new Optional<string?>("archived"), new Optional<bool?>(true))).IsValid);
        Assert.Contains(validator.Validate(new UpdateDocumentCommand(id, new Optional<string?>(null), default, default)).Errors, e => string.Equals(e.PropertyName, "title", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new UpdateDocumentCommand(id, new Optional<string?>(new string('t', 256)), default, default)).Errors, e => string.Equals(e.PropertyName, "title", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new UpdateDocumentCommand(id, default, new Optional<string?>(null), default)).Errors, e => string.Equals(e.PropertyName, "status", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new UpdateDocumentCommand(id, default, new Optional<string?>("deleted"), default)).Errors, e => string.Equals(e.PropertyName, "status", StringComparison.Ordinal));
    }

    /// <summary>An approval request needs a template; the note is limited.</summary>
    [Fact]
    public void RequestApproval_NeedsATemplate()
    {
        var validator = new RequestApprovalCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new RequestApprovalCommand(id, Guid.NewGuid(), "note")).IsValid);
        Assert.Contains(validator.Validate(new RequestApprovalCommand(id, null, null)).Errors, e => string.Equals(e.PropertyName, "template_id", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new RequestApprovalCommand(id, Guid.Empty, null)).Errors, e => string.Equals(e.PropertyName, "template_id", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new RequestApprovalCommand(id, Guid.NewGuid(), new string('n', 501))).Errors, e => string.Equals(e.PropertyName, "note", StringComparison.Ordinal));
    }

    /// <summary>A lock lasts between 5 minutes and a week.</summary>
    [Fact]
    public void CheckOut_LimitsTheLock()
    {
        var validator = new CheckOutDocumentCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new CheckOutDocumentCommand(id, null, null)).IsValid);
        Assert.True(validator.Validate(new CheckOutDocumentCommand(id, "n", 5)).IsValid);
        Assert.True(validator.Validate(new CheckOutDocumentCommand(id, "n", 10080)).IsValid);
        Assert.Contains(validator.Validate(new CheckOutDocumentCommand(id, null, 4)).Errors, e => string.Equals(e.PropertyName, "expires_in_minutes", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CheckOutDocumentCommand(id, null, 10081)).Errors, e => string.Equals(e.PropertyName, "expires_in_minutes", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CheckOutDocumentCommand(id, new string('n', 501), null)).Errors, e => string.Equals(e.PropertyName, "note", StringComparison.Ordinal));
    }

    /// <summary>A check-in may carry no file; a file must be of an accepted type.</summary>
    [Fact]
    public void CheckIn_ChecksTheFile()
    {
        var validator = new CheckInDocumentCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new CheckInDocumentCommand(id, null, null)).IsValid);
        Assert.True(validator.Validate(new CheckInDocumentCommand(id, Text("a.pdf", "%PDF"), "c")).IsValid);
        Assert.Contains(validator.Validate(new CheckInDocumentCommand(id, Text("a.exe", "x"), null)).Errors, e => string.Equals(e.PropertyName, "file", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new CheckInDocumentCommand(id, null, new string('c', 501))).Errors, e => string.Equals(e.PropertyName, "comment", StringComparison.Ordinal));
    }

    /// <summary>The list filters accept known statuses and flags, and a metadata value needs its key.</summary>
    [Fact]
    public void List_ChecksTheFilters()
    {
        var validator = new ListDocumentsQueryValidator();
        var grid = GridRequest.Default;

        Assert.True(validator.Validate(new ListDocumentsQuery(grid, "q", Guid.NewGuid(), "type", "active", "k", "v", "TRUE")).IsValid);
        Assert.True(validator.Validate(new ListDocumentsQuery(grid, null, null, null, null, "k", null, null)).IsValid);
        Assert.Contains(validator.Validate(new ListDocumentsQuery(grid, null, Guid.Empty, null, null, null, null, null)).Errors, e => string.Equals(e.PropertyName, "folder_id", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new ListDocumentsQuery(grid, null, null, null, "bogus", null, null, null)).Errors, e => string.Equals(e.PropertyName, "status", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new ListDocumentsQuery(grid, null, null, null, null, null, null, "maybe")).Errors, e => string.Equals(e.PropertyName, "checked_out", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new ListDocumentsQuery(grid, null, null, null, null, null, "v", null)).Errors, e => string.Equals(e.PropertyName, "metadata_key", StringComparison.Ordinal));
    }

    /// <summary>The upload rules guard their arguments.</summary>
    [Fact]
    public void UploadRules_GuardTheirArguments()
    {
        Assert.Throws<ArgumentNullException>(() => DmsUploadRules.Check<string>(null, required: false, null!, 1, null!));
        Assert.Throws<ArgumentNullException>(() => DmsUploadRules.MaxLength<string>("x", null!, 1, null!));
        Assert.Throws<ArgumentNullException>(() => DmsUploadRules.MaxLength<string>("x", "f", 1, null!));
    }

    /// <summary>A quota that has not been set is 5 GiB.</summary>
    [Fact]
    public void Quota_DefaultsToFiveGibibytes() => Assert.Equal(5_368_709_120L, DmsQuota.DefaultBytes);

    /// <summary>The errors carry stable codes.</summary>
    [Fact]
    public void Errors_CarryStableCodes()
    {
        Assert.Equal("dms_cannot_classify", DmsDocumentErrors.CannotClassify().Code);
        Assert.Equal("dms_audit_trail_forbidden", DmsDocumentErrors.AuditTrailForbidden().Code);
        Assert.Equal("dms_cannot_release_lock", DmsDocumentErrors.CannotReleaseLock().Code);
        Assert.Equal("dms_duplicate_document", DmsDocumentErrors.Duplicate().Code);
        Assert.Equal("dms_approval_already_pending", DmsDocumentErrors.ApprovalAlreadyPending().Code);
        Assert.Equal("dms_file_rejected", DmsDocumentErrors.FileRejected("file").Code);
        Assert.Equal("dms_quota_exceeded", DmsDocumentErrors.QuotaExceeded().Code);
        Assert.Equal("dms_folder_invalid", DmsDocumentErrors.FolderInvalid().Code);
        Assert.Equal("dms_attachment_not_found", DmsDocumentErrors.AttachmentNotFound().Code);
        Assert.Equal("dms_template_invalid", DmsDocumentErrors.TemplateInvalid().Code);
        Assert.Equal("dms_nothing_to_approve", DmsDocumentErrors.NothingToApprove().Code);
        Assert.Equal("dms_checked_out", DmsDocumentErrors.CheckedOutByOther().Code);
        Assert.Equal("dms_not_checked_out", DmsDocumentErrors.NotCheckedOut().Code);
        Assert.Equal("dms_legal_hold", DmsDocumentErrors.LegalHold().Code);
        Assert.Equal("dms_retention_active", DmsDocumentErrors.RetentionActive().Code);
    }

    private static DmsUpload Upload(string name, params byte[] content) => new(name, content);

    private static DmsUpload Text(string name, string content) => new(name, Encoding.UTF8.GetBytes(content));

    private static DmsViewer Viewer(Guid? id = null) => new(id ?? Guid.NewGuid(), "member", IsManager: false, CanSeeConfidential: false);
}
