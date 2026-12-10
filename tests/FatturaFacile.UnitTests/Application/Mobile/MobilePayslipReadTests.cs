// <copyright file="MobilePayslipReadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable SA1202, SA1204 // Tests read top-down after the shared helpers.

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Payslips;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobilePayslipReadTests
{
    private static readonly byte[] Pdf = [.. "%PDF-1.7 test"u8];

    private readonly MobileHarness _h = new();

    private ListPayslipsQueryHandler Lister() => new(_h.Documents, _h.CurrentUser.Object);

    private PayslipReadReceipts Receipts() => new(_h.Documents, _h.Resolver, _h.CurrentDevice.Object, _h.CurrentUser.Object, _h.Clock.Object);

    private PayslipDocument AddDocument(Guid? userId = null, int year = 2026, int? month = 3, string type = PayslipDocumentTypes.Payslip, bool published = true, string title = "Payslip")
    {
        var document = new PayslipDocument
        {
            UserId = userId ?? _h.UserId,
            DocumentType = type,
            PeriodYear = year,
            PeriodMonth = month,
            Title = title,
            FilePath = "files/" + Guid.NewGuid().ToString("N") + ".pdf",
            PublishedAt = published ? MobileHarness.Now.AddDays(-1) : null,
        };
        document.AssignTenant(_h.TenantId);
        _h.Documents.Items.Add(document);
        return document;
    }

    [Fact]
    public async Task List_ShowsOnlyThePublishedDocumentsOfTheUser_NewestPeriodFirst()
    {
        var march = AddDocument(month: 3, title: "March");
        var annual = AddDocument(month: null, type: PayslipDocumentTypes.Cu, title: "CU 2026");
        var december = AddDocument(year: 2025, month: 12, title: "December");
        var january = AddDocument(month: 1, title: "January");
        _ = AddDocument(userId: Guid.NewGuid(), title: "Someone else");
        _ = AddDocument(published: false, title: "Draft");

        var page = await Lister().Handle(new ListPayslipsQuery(null, null), default);

        Assert.Equal([march.Id, january.Id, annual.Id, december.Id], [.. page.Items.Select(d => d.Id)]);
        Assert.Equal(4, page.Total);
    }

    [Fact]
    public async Task List_FiltersByTypeAndYear_AndPages()
    {
        _ = AddDocument(month: 1);
        _ = AddDocument(month: 2);
        _ = AddDocument(month: 3);
        var cu = AddDocument(month: null, type: PayslipDocumentTypes.Cu);
        var old = AddDocument(year: 2025, month: 12);

        var byType = await Lister().Handle(new ListPayslipsQuery(PayslipDocumentTypes.Cu, null), default);
        var byYear = await Lister().Handle(new ListPayslipsQuery(null, 2025), default);
        var second = await Lister().Handle(new ListPayslipsQuery(null, 2026, Page: 2, PerPage: 3), default);

        Assert.Equal([cu.Id], [.. byType.Items.Select(d => d.Id)]);
        Assert.Equal([old.Id], [.. byYear.Items.Select(d => d.Id)]);
        Assert.Single(second.Items);
        Assert.Equal(4, second.Total);
    }

    [Fact]
    public async Task List_RequiresASignedInUserAndARequest()
    {
        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Lister().Handle(new ListPayslipsQuery(null, null), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Lister().Handle(null!, default));
    }

    [Fact]
    public void ListValidator_ChecksTheFiltersAndThePaging()
    {
        var validator = new ListPayslipsQueryValidator();

        Assert.True(validator.Validate(new ListPayslipsQuery("cu", 2026, 2, 200)).IsValid);
        Assert.True(validator.Validate(new ListPayslipsQuery(null, null)).IsValid);
        var invalid = validator.Validate(new ListPayslipsQuery("bonus", 1999, 0, 201));
        Assert.Equal(["Page", "Type", "Year", "per_page"], [.. invalid.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)]);
    }

    [Fact]
    public async Task Download_ServesTheFileAndRecordsTheFirstReadWithTheDeviceAndTheAddress()
    {
        var document = AddDocument(title: "June");
        _ = _h.AddDevice(deviceId: "dev-1");
        _h.UseSession(null, "dev-1");
        _h.Files.Setup(f => f.ReadAsync(document.FilePath, It.IsAny<CancellationToken>())).ReturnsAsync(Pdf);
        var handler = new DownloadPayslipCommandHandler(Receipts(), _h.Files.Object, _h.UnitOfWork.Object);

        var file = await handler.Handle(new DownloadPayslipCommand(document.Id), default);

        Assert.Equal(Pdf, file.Content.ToArray());
        Assert.Equal("June.pdf", file.FileName);
        Assert.Equal(MobileHarness.Now, document.ReadAt);
        Assert.Equal("203.0.113.9", document.ReadIp);
        Assert.Equal("dev-1", document.ReadDeviceId);
        Assert.Equal(1, _h.Saves);
    }

    [Fact]
    public async Task Download_KeepsTheFirstReadReceipt()
    {
        var document = AddDocument();
        _h.Files.Setup(f => f.ReadAsync(document.FilePath, It.IsAny<CancellationToken>())).ReturnsAsync(Pdf);
        var handler = new DownloadPayslipCommandHandler(Receipts(), _h.Files.Object, _h.UnitOfWork.Object);

        _ = await handler.Handle(new DownloadPayslipCommand(document.Id), default);
        _h.Clock.SetupGet(c => c.UtcNow).Returns(MobileHarness.Now.AddDays(2));
        _ = await handler.Handle(new DownloadPayslipCommand(document.Id), default);

        Assert.Equal(MobileHarness.Now, document.ReadAt);
        Assert.Null(document.ReadDeviceId);
        Assert.Single(_h.Documents.Updated);
    }

    [Fact]
    public async Task Download_ReportsAMissingFile_WithoutRecordingARead()
    {
        var document = AddDocument();
        _h.Files.Setup(f => f.ReadAsync(document.FilePath, It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        var handler = new DownloadPayslipCommandHandler(Receipts(), _h.Files.Object, _h.UnitOfWork.Object);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DownloadPayslipCommand(document.Id), default));

        Assert.Equal(DownloadPayslipCommandHandler.DocumentMissingCode, error.Code);
        Assert.Null(document.ReadAt);
        Assert.Equal(0, _h.Saves);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Download_AndReadReceipt_RefuseTheDocumentsOfOthersAndTheUnpublishedOnes()
    {
        var other = AddDocument(userId: Guid.NewGuid());
        var draft = AddDocument(published: false);
        var download = new DownloadPayslipCommandHandler(Receipts(), _h.Files.Object, _h.UnitOfWork.Object);
        var receipt = new RecordReadReceiptCommandHandler(Receipts(), _h.UnitOfWork.Object);

        foreach (var id in new[] { other.Id, draft.Id, Guid.NewGuid() })
        {
            _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => download.Handle(new DownloadPayslipCommand(id), default));
            _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => receipt.Handle(new RecordReadReceiptCommand(id), default));
        }

        Assert.Equal(0, _h.Saves);
    }

    [Fact]
    public async Task ReadReceipt_RecordsTheFirstOpeningOnly()
    {
        var document = AddDocument();
        var handler = new RecordReadReceiptCommandHandler(Receipts(), _h.UnitOfWork.Object);

        var first = await handler.Handle(new RecordReadReceiptCommand(document.Id), default);
        _h.Clock.SetupGet(c => c.UtcNow).Returns(MobileHarness.Now.AddHours(5));
        var second = await handler.Handle(new RecordReadReceiptCommand(document.Id), default);

        Assert.Equal(document.Id, first.Id);
        Assert.Equal(MobileHarness.Now, first.ReadAt);
        Assert.Equal(first, second);
        Assert.Equal(2, _h.Saves);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Receipts_RequireASignedInUser_AndRejectNulls()
    {
        _h.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Receipts().RequireOwnAsync(Guid.NewGuid(), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Receipts().MarkReadAsync(null!, default));
    }
}
