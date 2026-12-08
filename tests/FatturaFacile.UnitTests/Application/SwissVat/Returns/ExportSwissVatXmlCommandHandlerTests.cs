// <copyright file="ExportSwissVatXmlCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class ExportSwissVatXmlCommandHandlerTests
{
    private readonly SwissVatHarness _world = new();

    [Fact]
    public async Task Handle_StoresAValidExportWithItsChecksum()
    {
        _world.Configure(SwissVatConfigValues.Defaults with { UidMwst = SwissVatHarness.ValidUid });
        var swissReturn = await _world.CalculateAsync();

        var dto = await Handler().Handle(new ExportSwissVatXmlCommand(swissReturn.Id), CancellationToken.None);

        var stored = Assert.Single(_world.Exports.Items);
        Assert.Equal(("suissetax-ech0217-2026-Q1.xml", "2026-Q1", "eCH-0217-v2.0", true, true), (dto.FileName, dto.PeriodLabel, dto.SchemaVersion, dto.XsdValid, dto.QuadraturaPassed));
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(stored.XmlPayload))), dto.Sha256Checksum);
        Assert.Equal(0, dto.ValidationErrors.GetArrayLength());
        Assert.Contains("Muster SA", stored.XmlPayload, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_KeepsARefusedAttemptInTheHistory()
    {
        var swissReturn = await _world.CalculateAsync();

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new ExportSwissVatXmlCommand(swissReturn.Id), CancellationToken.None));

        Assert.Equal(SwissVatRefusals.ExportValidationFailed, error.Code);
        Assert.Equal(1, error.Parameters!["count"]);
        var stored = Assert.Single(_world.Exports.Items);
        Assert.True(stored.XsdValid);
        Assert.Contains("UID-MWST", stored.ValidationErrorsJson, StringComparison.Ordinal);
        _world.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesMissingAndDraftReturns()
    {
        var draft = new SwissVatReturn(2026, "quarterly", 1, "2026-Q1", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        _world.Returns.Items.Add(draft);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ExportSwissVatXmlCommand(Guid.NewGuid()), CancellationToken.None));
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new ExportSwissVatXmlCommand(draft.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
        Assert.Equal(SwissVatRefusals.ReturnNotCalculated, error.Code);
        Assert.Empty(_world.Exports.Items);
    }

    private ExportSwissVatXmlCommandHandler Handler() =>
        new(_world.Returns, _world.Exports, _world.Preparer, _world.Clock.Object, _world.UnitOfWork.Object);
}
