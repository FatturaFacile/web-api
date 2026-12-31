// <copyright file="ModuleFileStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Infrastructure.Analytics;
using FatturaFacile.Infrastructure.Associations;
using FatturaFacile.Infrastructure.BillsPortfolio;
using FatturaFacile.Infrastructure.BulkOperations;
using FatturaFacile.Infrastructure.Childcare;
using FatturaFacile.Infrastructure.Customs;
using FatturaFacile.Infrastructure.DataExport;
using FatturaFacile.Infrastructure.ElectronicSignature;
using FatturaFacile.Infrastructure.HumanResources;
using FatturaFacile.Infrastructure.Mobile;
using FatturaFacile.Infrastructure.OpenApiInvoice;
using FatturaFacile.Infrastructure.Plm;
using FatturaFacile.Infrastructure.ProjectManagement;
using FatturaFacile.Infrastructure.Quality;
using FatturaFacile.Infrastructure.RmaEngine;
using FatturaFacile.Infrastructure.StatutoryFinancials;
using FatturaFacile.Infrastructure.TransferPricing;
using FatturaFacile.Infrastructure.Treasury;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Storage;

/// <summary>The module stores that keep files in a directory: what they keep, what they refuse and where they keep it.</summary>
public sealed class ModuleFileStoreTests
{
    private static readonly byte[] Content = [1, 2, 3];

    public static TheoryData<string> Stores =>
    [
        "analytics", "associations", "bills-portfolio", "bulk-operations", "childcare", "customs", "data-exports", "electronic-signature",
        "hr-documents", "openapi-invoice", "payslips", "plm-documents", "project-expense-receipts", "quality-evidence", "rma-photos",
        "statutory-financials", "transfer-pricing", "treasury",
    ];

    [Theory]
    [MemberData(nameof(Stores))]
    public async Task Store_KeepsFilesInsideItsDirectory(string name)
    {
        var directory = Path.Combine(Path.GetTempPath(), "ff-store-" + Guid.NewGuid().ToString("N"));
        var store = Create(name, directory);
        try
        {
            Assert.Null(await store.Read("tenant/missing.bin"));
            await store.Save("tenant/file.bin", Content);

            Assert.Equal(Content, await store.Read("tenant/file.bin"));
            Assert.Equal(Content, await File.ReadAllBytesAsync(Path.Combine(directory, "tenant", "file.bin")));
            _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.Save("../outside.bin", Content));
            _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.Read("../outside.bin"));
            _ = await Assert.ThrowsAsync<ArgumentException>(() => store.Read(" "));
            if (store.Delete is { } delete)
            {
                await delete("tenant/file.bin");
                await delete("tenant/file.bin");

                Assert.Null(await store.Read("tenant/file.bin"));
            }
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Stores))]
    public async Task Store_WithoutADirectoryKeepsFilesBesideTheApplication(string name)
    {
        var store = Create(name, directory: null);
        var file = Guid.NewGuid().ToString("N") + ".bin";
        var full = Path.Combine(AppContext.BaseDirectory, "App_Data", name, file);
        try
        {
            await store.Save(file, Content);

            Assert.Equal(Content, await store.Read(file));
            Assert.True(File.Exists(full));
        }
        finally
        {
            File.Delete(full);
        }
    }

    private static Store Create(string name, string? directory)
    {
        var none = CancellationToken.None;
        switch (name)
        {
            case "analytics":
                var report = new FileSystemReportFileStore(Options.Create(new ReportStorageOptions { Directory = directory }));
                return new(p => report.ReadAsync(p, none), (p, c) => report.SaveAsync(p, c, none));
            case "associations":
                var association = new FileSystemAssociationFileStore(Options.Create(new AssociationStorageOptions { Directory = directory }));
                return new(p => association.ReadAsync(p, none), (p, c) => association.SaveAsync(p, c, none));
            case "bills-portfolio":
                var scan = new FileSystemPortfolioScanStore(Options.Create(new PortfolioScanStorageOptions { Directory = directory }));
                return new(p => scan.ReadAsync(p, none), (p, c) => scan.SaveAsync(p, c, none), p => scan.DeleteAsync(p, none));
            case "bulk-operations":
                var bulk = new FileSystemBulkFileStore(Options.Create(new BulkStorageOptions { Directory = directory }));
                return new(p => bulk.ReadAsync(p, none), (p, c) => bulk.SaveAsync(p, c, none));
            case "childcare":
                var childcare = new FileSystemChildcareFileStore(Options.Create(new ChildcareStorageOptions { Directory = directory }));
                return new(p => childcare.ReadAsync(p, none), (p, c) => childcare.SaveAsync(p, c, none));
            case "customs":
                var customs = new FileSystemCustomsFileStore(Options.Create(new CustomsStorageOptions { Directory = directory }));
                return new(p => customs.ReadAsync(p, none), (p, c) => customs.SaveAsync(p, c, none));
            case "data-exports":
                var export = new FileSystemDataExportFileStore(Options.Create(new DataExportStorageOptions { Directory = directory }));
                return new(p => export.ReadAsync(p, none), (p, c) => export.SaveAsync(p, c, none), p => export.DeleteAsync(p, none));
            case "electronic-signature":
                var signature = new FileSystemSignatureFileStore(Options.Create(new SignatureStorageOptions { Directory = directory }));
                return new(p => signature.ReadAsync(p, none), (p, c) => signature.SaveAsync(p, c, none), signature.DeleteAsync);
            case "hr-documents":
                var hr = new FileSystemHrDocumentFileStore(Options.Create(new HrDocumentStorageOptions { Directory = directory }));
                return new(p => hr.ReadAsync(p, none), (p, c) => hr.SaveAsync(p, c, none), hr.DeleteAsync);
            case "openapi-invoice":
                var attachment = new FileSystemOaiAttachmentStore(Options.Create(new OpenApiInvoiceOptions { AttachmentDirectory = directory }));
                return new(async p => (await attachment.ReadAsync(p, none))?.ToArray(), (p, c) => attachment.SaveAsync(p, c, none));
            case "payslips":
                var payslip = new FileSystemPayslipFileStore(Options.Create(new MobileOptions { PayslipDirectory = directory }));
                return new(p => payslip.ReadAsync(p, none), (p, c) => payslip.SaveAsync(p, c, none));
            case "plm-documents":
                var plm = new FileSystemPlmDocumentStore(Options.Create(new PlmDocumentStorageOptions { Directory = directory }));
                return new(p => plm.ReadAsync(p, none), (p, c) => plm.SaveAsync(p, c, none));
            case "project-expense-receipts":
                var receipt = new FileSystemExpenseReceiptStore(Options.Create(new ExpenseReceiptStorageOptions { Directory = directory }));
                return new(p => receipt.ReadAsync(p, none), (p, c) => receipt.SaveAsync(p, c, none), receipt.DeleteAsync);
            case "quality-evidence":
                var quality = new FileSystemQualityEvidenceStore(Options.Create(new QualityEvidenceStorageOptions { Directory = directory }));
                return new(p => quality.ReadAsync(p, none), (p, c) => quality.SaveAsync(p, c, none));
            case "rma-photos":
                var photo = new FileSystemRmaPhotoStore(Options.Create(new RmaPhotoStorageOptions { Directory = directory }));
                return new(p => photo.ReadAsync(p, none), (p, c) => photo.SaveAsync(p, c, none));
            case "statutory-financials":
                var statutory = new FileSystemStatutoryFileStore(Options.Create(new StatutoryStorageOptions { Directory = directory }));
                return new(p => statutory.ReadAsync(p, none), (p, c) => statutory.SaveAsync(p, c, none));
            case "transfer-pricing":
                var transfer = new FileSystemTransferPricingFileStore(Options.Create(new TransferPricingStorageOptions { Directory = directory }));
                return new(p => transfer.ReadAsync(p, none), (p, c) => transfer.SaveAsync(p, c, none));
            default:
                var treasury = new FileSystemTreasuryFileStore(Options.Create(new TreasuryStorageOptions { Directory = directory }));
                return new(p => treasury.ReadAsync(p, none), (p, c) => treasury.SaveAsync(p, c, none));
        }
    }

    private sealed record Store(Func<string, Task<byte[]?>> Read, Func<string, byte[], Task> Save, Func<string, Task>? Delete = null);
}
