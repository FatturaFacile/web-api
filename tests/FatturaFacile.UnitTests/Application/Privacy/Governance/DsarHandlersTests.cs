// <copyright file="DsarHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Privacy.Governance;

public sealed class DsarHandlersTests
{
    private readonly PrivacyGovernanceHarness _h = new();

    [Fact]
    public async Task Create_NumbersTheRequestAndSetsTheDeadline()
    {
        _ = _h.AddRequest("DSAR-2026-0001");
        _ = _h.AddRequest("DSAR-2025-0007");
        var handler = new CreateDsarRequestCommandHandler(_h.Requests, _h.Clock.Object, _h.UnitOfWork.Object, _h.Assembler);

        var dto = await handler.Handle(Create(), CancellationToken.None);

        Assert.Equal("DSAR-2026-0002", dto.RequestNumber);
        Assert.Equal(DsarStatuses.Open, dto.Status);
        Assert.Equal(PrivacyGovernanceHarness.Now.AddDays(30), dto.StatutoryDeadlineAt);
        Assert.Equal(("42", "note"), (dto.SubjectEntityId, dto.AuditNotes));
        Assert.Equal(30, dto.DaysRemaining);
        Assert.False(dto.IsOverdue);
        _h.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Create_WithAPastReceptionDate_IsOverdue()
    {
        var handler = new CreateDsarRequestCommandHandler(_h.Requests, _h.Clock.Object, _h.UnitOfWork.Object, _h.Assembler);

        var dto = await handler.Handle(Create(PrivacyGovernanceHarness.Now.AddDays(-40)), CancellationToken.None);

        Assert.True(dto.IsOverdue);
        Assert.Equal(-10, dto.DaysRemaining);
    }

    [Fact]
    public async Task List_FiltersByStatusAndOrdersByDeadline()
    {
        _ = _h.AddRequest("DSAR-2026-0001", receivedAt: PrivacyGovernanceHarness.Now);
        _ = _h.AddRequest("DSAR-2026-0002", receivedAt: PrivacyGovernanceHarness.Now.AddDays(-3));
        _h.AddRequest("DSAR-2026-0003").VerifyIdentity("m", PrivacyGovernanceHarness.Now);
        var handler = new ListDsarRequestsQueryHandler(_h.Requests, _h.Assembler, _h.Grid);

        var all = await handler.Handle(new ListDsarRequestsQuery(GridRequest.Default), CancellationToken.None);
        var verified = await handler.Handle(new ListDsarRequestsQuery(GridRequest.Default, DsarStatuses.IdentityVerified), CancellationToken.None);

        Assert.Equal("DSAR-2026-0002", all.Page!.Items[0].RequestNumber);
        Assert.Equal(3, all.Page.Items.Count);
        Assert.Equal(["DSAR-2026-0003"], verified.Page!.Items.Select(i => i.RequestNumber));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsTheRequest_OrFails()
    {
        var dsar = _h.AddRequest();
        var handler = new GetDsarRequestQueryHandler(_h.Requests, _h.Assembler);

        var dto = await handler.Handle(new GetDsarRequestQuery(dsar.Id), CancellationToken.None);

        Assert.Equal(dsar.Id, dto.Id);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetDsarRequestQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task VerifyIdentity_RecordsTheCheck_AndRefusesASecondOne()
    {
        var dsar = _h.AddRequest();
        var handler = new VerifyDsarIdentityCommandHandler(_h.Requests, _h.Clock.Object, _h.UnitOfWork.Object, _h.Assembler);

        var dto = await handler.Handle(new VerifyDsarIdentityCommand(dsar.Id, "id card"), CancellationToken.None);

        Assert.Equal((DsarStatuses.IdentityVerified, "id card", PrivacyGovernanceHarness.Now), (dto.Status, dto.IdentityVerificationMethod, dto.IdentityVerifiedAt));
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new VerifyDsarIdentityCommand(dsar.Id, "again"), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new VerifyDsarIdentityCommand(Guid.NewGuid(), "x"), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Extend_MovesTheDeadlineOnce()
    {
        var dsar = _h.AddRequest();
        var handler = new ExtendDsarRequestCommandHandler(_h.Requests, _h.UnitOfWork.Object, _h.Assembler);

        var dto = await handler.Handle(new ExtendDsarRequestCommand(dsar.Id, 20, "complex"), CancellationToken.None);

        Assert.True(dto.DeadlineExtended);
        Assert.Equal(PrivacyGovernanceHarness.Now.AddDays(50), dto.StatutoryDeadlineAt);
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new ExtendDsarRequestCommand(dsar.Id, 5, "again"), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ExtendDsarRequestCommand(Guid.NewGuid(), 5, "x"), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task GeneratePackage_BuildsAndStoresTheArchive()
    {
        var dsar = Verified();
        byte[]? stored = null;
        _ = _h.SubjectData.Setup(s => s.ExportAsync(DsarSubjectTypes.CustomerContact, "42", It.IsAny<CancellationToken>())).ReturnsAsync(
            new DsarSubjectExport(new Dictionary<string, IReadOnlyList<IReadOnlyDictionary<string, object?>>>(StringComparer.Ordinal)
            {
                ["contacts"] = [new Dictionary<string, object?>(StringComparer.Ordinal) { ["email"] = "jane@example.test" }],
            }));
        _ = _h.Store.Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
            .Callback<string, byte[], CancellationToken>((_, content, _) => stored = content)
            .Returns(Task.CompletedTask);

        var dto = await Package().Handle(new GenerateDsarPackageCommand(dsar.Id), CancellationToken.None);

        Assert.Equal(DsarRequest.PackageReady, dto.PackageStatus);
        Assert.Equal($"privacy/dsar/global/{dsar.RequestNumber}.zip", dto.ExportArtifactPath);
        await using var archive = new ZipArchive(new MemoryStream(stored!));
        Assert.Equal(["dsar_export_DSAR-2026-0001.json", "manifest.sig"], archive.Entries.Select(e => e.FullName));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Package().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task GeneratePackage_RequiresAVerifiedIdentityAndAnExistingRequest()
    {
        var unverified = _h.AddRequest("DSAR-2026-0009");

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Package().Handle(new GenerateDsarPackageCommand(unverified.Id), CancellationToken.None));

        Assert.Equal("dsar_identity_not_verified", error.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Package().Handle(new GenerateDsarPackageCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Download_ReturnsTheStoredPackage_OrConflictsWhileItIsNotReady()
    {
        var ready = _h.AddRequest("DSAR-2026-0001");
        ready.SetPackage(DsarRequest.PackageReady, "a/b.zip");
        var pending = _h.AddRequest("DSAR-2026-0002");
        pending.SetPackage(DsarRequest.PackageProcessing, "missing.zip");
        _ = _h.Store.Setup(s => s.ReadAsync("a/b.zip", It.IsAny<CancellationToken>())).ReturnsAsync([1, 2, 3]);
        _ = _h.Store.Setup(s => s.ReadAsync("missing.zip", It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        var handler = new DownloadDsarPackageQueryHandler(_h.Requests, _h.Store.Object);

        var file = await handler.Handle(new DownloadDsarPackageQuery(ready.Id), CancellationToken.None);
        var notReady = await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(new DownloadDsarPackageQuery(pending.Id), CancellationToken.None));
        var none = _h.AddRequest("DSAR-2026-0003");
        var noPackage = await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(new DownloadDsarPackageQuery(none.Id), CancellationToken.None));

        Assert.Equal(new byte[] { 1, 2, 3 }, file.Content);
        Assert.Equal("dsar_package_DSAR-2026-0001.zip", file.FileName);
        Assert.Equal("dsar_package_not_ready", notReady.Code);
        Assert.Equal("dsar_package_not_ready", noPackage.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DownloadDsarPackageQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Erase_WithoutProtectedRecords_CompletesTheRequest()
    {
        var dsar = Verified();
        _ = _h.SubjectData.Setup(s => s.InspectFiscalLockAsync(DsarSubjectTypes.CustomerContact, "42", It.IsAny<CancellationToken>())).ReturnsAsync(FiscalLockReport.None);
        _ = _h.SubjectData.Setup(s => s.EraseAsync(DsarSubjectTypes.CustomerContact, "42", false, It.IsAny<CancellationToken>())).ReturnsAsync([new ErasedTable("contacts", 1)]);

        var result = await Erase().Handle(new ExecuteDsarErasureCommand(dsar.Id, DryRun: false), CancellationToken.None);

        Assert.False(result.DryRun);
        Assert.Equal(DsarStatuses.Completed, result.Status);
        Assert.Equal("contacts", Assert.Single(result.ToAnonymize).Table);
        Assert.Null(result.RefusalLegalJustification);
        Assert.Equal(DsarStatuses.Completed, dsar.Status);
        _h.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Erase_WithProtectedRecords_KeepsThemAndRefusesPartially()
    {
        var dsar = Verified();
        var report = new FiscalLockReport([new FiscalLockRecord("invoices", "MOD_026_INVOICES", 3, new DateOnly(2036, 12, 31))]);
        _ = _h.SubjectData.Setup(s => s.InspectFiscalLockAsync(DsarSubjectTypes.CustomerContact, "42", It.IsAny<CancellationToken>())).ReturnsAsync(report);
        _ = _h.SubjectData.Setup(s => s.EraseAsync(DsarSubjectTypes.CustomerContact, "42", true, It.IsAny<CancellationToken>())).ReturnsAsync([new ErasedTable("contacts", 1)]);

        var result = await Erase().Handle(new ExecuteDsarErasureCommand(dsar.Id, DryRun: false), CancellationToken.None);

        Assert.Equal(DsarStatuses.PartiallyRefusedFiscalRetention, result.Status);
        Assert.Contains("Art. 32(2)(a) nLPD", result.RefusalLegalJustification, StringComparison.Ordinal);
        Assert.Contains("2036-12-31", result.RefusalLegalJustification, StringComparison.Ordinal);
        Assert.Equal("invoices", Assert.Single(result.Protected).Table);
        Assert.Equal(DsarStatuses.PartiallyRefusedFiscalRetention, dsar.Status);
        Assert.Equal(result.RefusalLegalJustification, dsar.RefusalLegalJustification);
    }

    [Fact]
    public async Task Erase_DryRun_ChangesNothing()
    {
        var dsar = Verified();
        _ = _h.SubjectData.Setup(s => s.InspectFiscalLockAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(FiscalLockReport.None);
        _ = _h.SubjectData.Setup(s => s.PreviewErasureAsync(DsarSubjectTypes.CustomerContact, "42", false, It.IsAny<CancellationToken>())).ReturnsAsync([new ErasedTable("contacts", 1)]);

        var result = await Erase().Handle(new ExecuteDsarErasureCommand(dsar.Id, DryRun: true), CancellationToken.None);

        Assert.True(result.DryRun);
        Assert.Equal(DsarStatuses.Completed, result.Status);
        Assert.Equal(DsarStatuses.IdentityVerified, dsar.Status);
        _h.SubjectData.Verify(s => s.EraseAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Never);
        _h.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Erase_WithoutATenant_UsesBothJustifications()
    {
        var dsar = Verified();
        var report = new FiscalLockReport([new FiscalLockRecord("invoices", "MOD_026_INVOICES", 1, new DateOnly(2036, 12, 31))]);
        _ = _h.SubjectData.Setup(s => s.InspectFiscalLockAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(report);
        _ = _h.SubjectData.Setup(s => s.PreviewErasureAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var tenantProvider = new Mock<FatturaFacile.Application.Abstractions.ITenantProvider>();
        var handler = new ExecuteDsarErasureCommandHandler(_h.Requests, _h.Tenants, tenantProvider.Object, _h.SubjectData.Object, _h.Clock.Object, _h.UnitOfWork.Object);

        var result = await handler.Handle(new ExecuteDsarErasureCommand(dsar.Id, DryRun: true), CancellationToken.None);

        Assert.Contains("Art. 17(3)(b) GDPR", result.RefusalLegalJustification, StringComparison.Ordinal);
        Assert.Contains("Art. 958f CO", result.RefusalLegalJustification, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Erase_RefusesWhatCannotBeExecuted()
    {
        var notErasure = Verified(DsarRequestTypes.AccessPortability);
        var unverified = _h.AddRequest("DSAR-2026-0002");
        var closed = Verified();
        closed.CompleteErasure(partiallyRefused: false, PrivacyGovernanceHarness.Now, null);
        var unlinked = Verified(entity: null);

        var codes = new List<string>();
        foreach (var request in new[] { notErasure, unverified, closed, unlinked })
        {
            var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Erase().Handle(new ExecuteDsarErasureCommand(request.Id, DryRun: false), CancellationToken.None));
            codes.Add(error.Code);
        }

        Assert.Equal(["dsar_not_erasure", "dsar_identity_not_verified", "dsar_closed", "dsar_subject_not_linked"], codes);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Erase().Handle(new ExecuteDsarErasureCommand(Guid.NewGuid(), DryRun: false), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Erase().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void RefusalJustifications_FollowTheCountry()
    {
        var report = new FiscalLockReport([new FiscalLockRecord("invoices", "m", 1, new DateOnly(2030, 12, 31))]);

        Assert.StartsWith("Erasure partially refused under Art. 32(2)(a) nLPD", ErasureRefusalJustifications.For("ch", report), StringComparison.Ordinal);
        Assert.StartsWith("Erasure partially refused under Art. 17(3)(b) GDPR", ErasureRefusalJustifications.For("IT", report), StringComparison.Ordinal);
        Assert.Contains("Art. 32(2)(a) nLPD", ErasureRefusalJustifications.For(null, report), StringComparison.Ordinal);
        Assert.Contains("the statutory period", ErasureRefusalJustifications.For("CH", FiscalLockReport.None), StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => ErasureRefusalJustifications.For("CH", null!));
    }

    [Fact]
    public void FiscalLockReport_SumsTheProtectedRows()
    {
        var report = new FiscalLockReport([new FiscalLockRecord("a", "m", 2, new DateOnly(2030, 1, 1)), new FiscalLockRecord("b", "m", 3, new DateOnly(2032, 1, 1))]);

        Assert.True(report.IsLocked);
        Assert.Equal(5, report.ProtectedRowCount);
        Assert.Equal(new DateOnly(2032, 1, 1), report.RetentionEndsAt);
        Assert.False(FiscalLockReport.None.IsLocked);
        Assert.Null(FiscalLockReport.None.RetentionEndsAt);
        Assert.Empty(DsarSubjectExport.Empty.Tables);
    }

    [Fact]
    public void PackageBuilder_RefusesNullArguments()
    {
        var builder = new DsarPackageBuilder();

        Assert.Throws<ArgumentNullException>(() => builder.Build(null!, DsarSubjectExport.Empty, DateTime.UtcNow));
        Assert.Throws<ArgumentNullException>(() => builder.Build(_h.AddRequest(), null!, DateTime.UtcNow));
        Assert.Throws<ArgumentNullException>(() => _h.Assembler.Assemble(null!));
    }

    private static CreateDsarRequestCommand Create(DateTime? receivedAt = null) =>
        new(DsarSubjectTypes.CustomerContact, "42", "jane@example.test", "Jane Doe", DsarRequestTypes.Erasure, receivedAt, "note");

    private DsarRequest Verified(string type = DsarRequestTypes.Erasure, string? entity = "42")
    {
        var dsar = _h.AddRequest(requestType: type);
        dsar.LinkSubject(entity);
        dsar.VerifyIdentity("id card", PrivacyGovernanceHarness.Now);
        return dsar;
    }

    private ExecuteDsarErasureCommandHandler Erase() =>
        new(_h.Requests, _h.Tenants, _h.TenantProvider.Object, _h.SubjectData.Object, _h.Clock.Object, _h.UnitOfWork.Object);

    private GenerateDsarPackageCommandHandler Package() =>
        new(_h.Requests, _h.SubjectData.Object, new DsarPackageBuilder(), _h.Store.Object, _h.Clock.Object, _h.UnitOfWork.Object, _h.Assembler);
}
