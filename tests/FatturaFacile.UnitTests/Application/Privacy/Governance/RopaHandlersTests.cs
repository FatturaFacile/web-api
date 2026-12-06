// <copyright file="RopaHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Privacy.Governance;

public sealed class RopaHandlersTests
{
    private readonly PrivacyGovernanceHarness _h = new();

    [Fact]
    public async Task Save_Update_AppliesTheGivenFieldsAndClearsWithNull()
    {
        var record = _h.AddRopa(crossBorder: true);
        record.SetDataSubjectCategories(["Old"]);

        var dto = await Save().Handle(
            new SaveRopaRecordCommand
            {
                Id = record.Id,
                ActivityCode = Opt.S("ROPA-2"),
                ActivityName = Opt.S("Renamed"),
                Purpose = Opt.S("New purpose"),
                LegalBasis = Opt.S(RopaLegalBases.Consent),
                RetentionPeriodMonths = Opt.I(12),
                DataSubjectCategories = new Optional<IReadOnlyList<string>?>(value: null),
                PersonalDataCategories = Opt.L("A"),
                RecipientCategories = new Optional<IReadOnlyList<string>?>(value: null),
                TechnicalOrganizationalMeasures = new Optional<IReadOnlyList<string>?>(value: null),
                CrossBorderTransfers = new Optional<IReadOnlyList<RopaCrossBorderTransferInput>?>(value: null),
                RetentionLegalReference = Opt.S(null),
                IsActive = Opt.B(value: true),
            },
            CancellationToken.None);

        Assert.Equal(("ROPA-2", "Renamed", "New purpose", RopaLegalBases.Consent, 12), (dto.ActivityCode, dto.ActivityName, dto.Purpose, dto.LegalBasis, dto.RetentionPeriodMonths));
        Assert.Empty(dto.DataSubjectCategories);
        Assert.Empty(dto.CrossBorderTransfers);
        Assert.Equal(["A"], dto.PersonalDataCategories);
        Assert.Null(dto.RetentionLegalReference);
        Assert.False(record.HasCrossBorderTransfers);
    }

    [Fact]
    public async Task Save_Update_WithoutFields_ChangesNothing()
    {
        var record = _h.AddRopa();

        var dto = await Save().Handle(new SaveRopaRecordCommand { Id = record.Id }, CancellationToken.None);

        Assert.Equal(("ROPA-001", 120, true), (dto.ActivityCode, dto.RetentionPeriodMonths, dto.IsActive));
    }

    [Fact]
    public async Task Save_UnknownActivityOrNullRequest_Fails()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Save().Handle(new SaveRopaRecordCommand { Id = Guid.NewGuid() }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Save().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesTheActivity_OrFails()
    {
        var record = _h.AddRopa();
        var handler = new DeleteRopaRecordCommandHandler(_h.Ropa, _h.UnitOfWork.Object);

        var result = await handler.Handle(new DeleteRopaRecordCommand(record.Id), CancellationToken.None);

        Assert.Equal(Unit.Value, result);
        Assert.Empty(_h.Ropa.Items);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteRopaRecordCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_FiltersByBasisCrossBorderAndActivity()
    {
        _ = _h.AddRopa("ROPA-B");
        var withTransfer = _h.AddRopa("ROPA-A", crossBorder: true);
        withTransfer.ChangeLegalBasis(RopaLegalBases.Consent);
        withTransfer.SetActive(active: false);
        var handler = new ListRopaRecordsQueryHandler(_h.Ropa, _h.Grid, _h.Mapper);

        var all = await handler.Handle(new ListRopaRecordsQuery(GridRequest.Default), CancellationToken.None);
        var consent = await handler.Handle(new ListRopaRecordsQuery(GridRequest.Default, LegalBasis: RopaLegalBases.Consent), CancellationToken.None);
        var crossBorder = await handler.Handle(new ListRopaRecordsQuery(GridRequest.Default, CrossBorder: "true"), CancellationToken.None);
        var domestic = await handler.Handle(new ListRopaRecordsQuery(GridRequest.Default, CrossBorder: "0"), CancellationToken.None);
        var inactive = await handler.Handle(new ListRopaRecordsQuery(GridRequest.Default, IsActive: "false"), CancellationToken.None);
        var active = await handler.Handle(new ListRopaRecordsQuery(GridRequest.Default, IsActive: "1"), CancellationToken.None);

        Assert.Equal(["ROPA-A", "ROPA-B"], all.Page!.Items.Select(r => r.ActivityCode));
        Assert.Equal(["ROPA-A"], consent.Page!.Items.Select(r => r.ActivityCode));
        Assert.Equal(["ROPA-A"], crossBorder.Page!.Items.Select(r => r.ActivityCode));
        Assert.Equal(["ROPA-B"], domestic.Page!.Items.Select(r => r.ActivityCode));
        Assert.Equal(["ROPA-A"], inactive.Page!.Items.Select(r => r.ActivityCode));
        Assert.Equal(["ROPA-B"], active.Page!.Items.Select(r => r.ActivityCode));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Seed_CreatesTheMissingTemplatesAndSkipsTheExistingOnes()
    {
        var catalogue = new DefaultRopaCatalogue();
        var first = catalogue.Document.Templates[0];
        _h.Ropa.Items.Add(new RopaRecord(first.ActivityCode, "Mine", "Mine", RopaLegalBases.Contract, 1));
        var firstRule = catalogue.Document.RetentionRules[0];
        _h.Rules.Items.Add(new DataRetentionRule(firstRule.ModuleCode, "x", 1, RetentionExpiryActions.HardDelete, false, null));
        var handler = new SeedDefaultRopaTemplatesCommandHandler(_h.Ropa, _h.Rules, catalogue, _h.UnitOfWork.Object);

        var result = await handler.Handle(new SeedDefaultRopaTemplatesCommand(), CancellationToken.None);
        var again = await handler.Handle(new SeedDefaultRopaTemplatesCommand(), CancellationToken.None);

        Assert.Equal(new RopaSeedResultDto(4, 1, 4, 1), result);
        Assert.Equal(new RopaSeedResultDto(0, 5, 0, 5), again);
        Assert.Equal(5, _h.Ropa.Items.Count);
        Assert.Contains(_h.Ropa.Items, r => r.HasCrossBorderTransfers);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Catalogue_LoadsTheEmbeddedTemplates()
    {
        var document = new DefaultRopaCatalogue().Document;

        Assert.Equal(5, document.Templates.Count);
        Assert.Equal(5, document.RetentionRules.Count);
        Assert.Equal("ROPA-001", document.Templates[0].ActivityCode);
        Assert.Contains(document.RetentionRules, r => r.IsStatutoryLocked);
        Assert.Equal(RopaLegalBases.LegalObligation, document.Templates[0].LegalBasis);
    }

    [Fact]
    public async Task Export_RendersTheRegisterThroughTheExporter()
    {
        _ = _h.AddRopa("ROPA-B");
        _ = _h.AddRopa("ROPA-A");
        IReadOnlyList<RopaRecordDto>? received = null;
        _ = _h.Exporter.Setup(e => e.ExportAsync("pdf", It.IsAny<IReadOnlyList<RopaRecordDto>>(), "Acme Legal SA", It.IsAny<CancellationToken>()))
            .Callback<string, IReadOnlyList<RopaRecordDto>, string, CancellationToken>((_, records, _, _) => received = records)
            .ReturnsAsync(new RopaExportFile([1], "application/pdf", "ropa.pdf"));
        _ = _h.Exporter.Setup(e => e.ExportAsync("xlsx", It.IsAny<IReadOnlyList<RopaRecordDto>>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RopaExportFile([2], "application/vnd.ms-excel", "ropa.xlsx"));
        var handler = new ExportRopaRegistryQueryHandler(_h.Ropa, _h.Tenants, _h.TenantProvider.Object, _h.Exporter.Object, _h.Mapper);

        var byDefault = await handler.Handle(new ExportRopaRegistryQuery(Format: null), CancellationToken.None);
        var xlsx = await handler.Handle(new ExportRopaRegistryQuery("xlsx"), CancellationToken.None);

        Assert.Equal("ropa.pdf", byDefault.FileName);
        Assert.Equal("ropa.xlsx", xlsx.FileName);
        Assert.Equal(["ROPA-A", "ROPA-B"], received!.Select(r => r.ActivityCode));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Export_WithoutATenant_UsesAnEmptyCompanyName()
    {
        _ = _h.Exporter.Setup(e => e.ExportAsync("pdf", It.IsAny<IReadOnlyList<RopaRecordDto>>(), string.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RopaExportFile([1], "application/pdf", "ropa.pdf"));
        var tenantProvider = new Mock<FatturaFacile.Application.Abstractions.ITenantProvider>();
        var handler = new ExportRopaRegistryQueryHandler(_h.Ropa, _h.Tenants, tenantProvider.Object, _h.Exporter.Object, _h.Mapper);

        var file = await handler.Handle(new ExportRopaRegistryQuery("pdf"), CancellationToken.None);

        Assert.Equal("ropa.pdf", file.FileName);
    }

    [Fact]
    public async Task SaveValidator_ChecksRequiredFieldsAndUniqueness()
    {
        _ = _h.AddRopa("ROPA-TAKEN");
        var validator = new SaveRopaRecordCommandValidator(_h.Ropa);

        Assert.True((await validator.ValidateAsync(Valid())).IsValid);
        Assert.Equal(["activity_code", "activity_name", "legal_basis", "purpose", "retention_period_months"], Fields(await validator.ValidateAsync(new SaveRopaRecordCommand())));
        Assert.Equal(["activity_code"], Fields(await validator.ValidateAsync(Valid() with { ActivityCode = Opt.S("ROPA-TAKEN") })));
        Assert.True((await validator.ValidateAsync(new SaveRopaRecordCommand { Id = _h.Ropa.Items[0].Id, ActivityCode = Opt.S("ROPA-TAKEN") })).IsValid);
        Assert.Equal(["activity_code"], Fields(await validator.ValidateAsync(new SaveRopaRecordCommand { Id = Guid.NewGuid(), ActivityCode = Opt.S("ROPA-TAKEN") })));
        Assert.True((await validator.ValidateAsync(new SaveRopaRecordCommand { Id = Guid.NewGuid() })).IsValid);
        Assert.Equal(["activity_name"], Fields(await validator.ValidateAsync(new SaveRopaRecordCommand { Id = Guid.NewGuid(), ActivityName = Opt.S(null) })));
    }

    [Fact]
    public async Task SaveValidator_RefusesInvalidValues()
    {
        var validator = new SaveRopaRecordCommandValidator(_h.Ropa);

        var result = await validator.ValidateAsync(Valid() with
        {
            ActivityCode = Opt.S(new string('c', 41)),
            ActivityName = Opt.S(new string('n', 256)),
            Purpose = Opt.S(new string('p', 5001)),
            LegalBasis = Opt.S("whim"),
            RetentionPeriodMonths = Opt.I(1201),
            RetentionLegalReference = Opt.S(new string('r', 501)),
            DataSubjectCategories = Opt.L(new string('a', 121)),
            PersonalDataCategories = Opt.L(new string('a', 121)),
            RecipientCategories = Opt.L(new string('a', 121)),
            TechnicalOrganizationalMeasures = Opt.L(new string('a', 256)),
        });

        Assert.Equal(["activity_code", "activity_name", "data_subject_categories", "legal_basis", "personal_data_categories", "purpose", "recipient_categories", "retention_legal_reference", "retention_period_months", "technical_organizational_measures"], Fields(result));
        Assert.Equal(["retention_period_months"], Fields(await validator.ValidateAsync(Valid() with { RetentionPeriodMonths = Opt.I(-1) })));
    }

    [Fact]
    public async Task SaveValidator_ChecksTheTransfers()
    {
        var validator = new SaveRopaRecordCommandValidator(_h.Ropa);

        var result = await validator.ValidateAsync(Valid() with
        {
            CrossBorderTransfers = new Optional<IReadOnlyList<RopaCrossBorderTransferInput>?>(
            [
                new RopaCrossBorderTransferInput(null, null, null),
                new RopaCrossBorderTransferInput(new string('c', 9), AdequacyDecision: false, new string('s', 256)),
                new RopaCrossBorderTransferInput("CH", AdequacyDecision: true, "Adequacy"),
            ]),
        });

        Assert.Equal(
            ["cross_border_transfers.0.adequacy_decision", "cross_border_transfers.0.country_code", "cross_border_transfers.0.safeguard_mechanism", "cross_border_transfers.1.country_code", "cross_border_transfers.1.safeguard_mechanism"],
            Fields(result));
        Assert.True((await validator.ValidateAsync(Valid() with { CrossBorderTransfers = new Optional<IReadOnlyList<RopaCrossBorderTransferInput>?>(value: null) })).IsValid);
    }

    [Fact]
    public void ListAndExportValidators_CheckTheirFilters()
    {
        var list = new ListRopaRecordsQueryValidator();
        var export = new ExportRopaRegistryQueryValidator();

        Assert.True(list.Validate(new ListRopaRecordsQuery(GridRequest.Default, RopaLegalBases.Consent, "true", "0")).IsValid);
        Assert.Equal(["cross_border", "is_active", "legal_basis"], Fields(list.Validate(new ListRopaRecordsQuery(GridRequest.Default, "whim", "maybe", "perhaps"))));
        Assert.True(export.Validate(new ExportRopaRegistryQuery(Format: null)).IsValid);
        Assert.True(export.Validate(new ExportRopaRegistryQuery("xlsx")).IsValid);
        Assert.True(export.Validate(new ExportRopaRegistryQuery("pdf")).IsValid);
        Assert.Equal(["format"], Fields(export.Validate(new ExportRopaRegistryQuery("docx"))));
    }

    [Fact]
    public async Task Save_Create_StoresTheActivityWithItsCollections()
    {
        var dto = await Save().Handle(
            Valid() with
            {
                DataSubjectCategories = Opt.L("Employees"),
                PersonalDataCategories = Opt.L("Identity"),
                RecipientCategories = Opt.L("Bank"),
                TechnicalOrganizationalMeasures = Opt.L("TLS"),
                CrossBorderTransfers = new Optional<IReadOnlyList<RopaCrossBorderTransferInput>?>([new RopaCrossBorderTransferInput("CH", AdequacyDecision: true, "Adequacy")]),
                RetentionLegalReference = Opt.S("Art. 958f"),
                IsActive = Opt.B(value: false),
            },
            CancellationToken.None);

        Assert.Equal(("ROPA-9", "Payroll", RopaLegalBases.LegalObligation, 60), (dto.ActivityCode, dto.ActivityName, dto.LegalBasis, dto.RetentionPeriodMonths));
        Assert.Equal(["Employees"], dto.DataSubjectCategories);
        Assert.Equal(new RopaCrossBorderTransfer("CH", true, "Adequacy"), Assert.Single(dto.CrossBorderTransfers));
        Assert.Equal(("Art. 958f", false), (dto.RetentionLegalReference, dto.IsActive));
        Assert.Single(_h.Ropa.Added);
    }

    private static SaveRopaRecordCommand Valid() => new()
    {
        ActivityCode = Opt.S("ROPA-9"),
        ActivityName = Opt.S("Payroll"),
        Purpose = Opt.S("Pay people"),
        LegalBasis = Opt.S(RopaLegalBases.LegalObligation),
        RetentionPeriodMonths = Opt.I(60),
    };

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private SaveRopaRecordCommandHandler Save() => new(_h.Ropa, _h.UnitOfWork.Object, _h.Mapper);
}
