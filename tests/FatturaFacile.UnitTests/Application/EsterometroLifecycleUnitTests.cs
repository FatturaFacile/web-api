// <copyright file="EsterometroLifecycleUnitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Esterometro;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using Moq;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the life of a self-invoice: the statuses of each operation, the validators and the file download.</summary>
public sealed class EsterometroLifecycleUnitTests
{
    /// <summary>A self-invoice is edited or validated until it is handed to SDI, and again after a rejection or a failure.</summary>
    /// <param name="status">The status.</param>
    /// <param name="expected">Whether the status allows it.</param>
    [Theory]
    [InlineData(SelfInvoiceStatuses.Draft, true)]
    [InlineData(SelfInvoiceStatuses.Validated, true)]
    [InlineData(SelfInvoiceStatuses.RejectedNs, true)]
    [InlineData(SelfInvoiceStatuses.FailedTransmission, true)]
    [InlineData(SelfInvoiceStatuses.PendingSend, false)]
    [InlineData(SelfInvoiceStatuses.SentToSdi, false)]
    [InlineData(SelfInvoiceStatuses.DeliveredRc, false)]
    [InlineData(SelfInvoiceStatuses.Cancelled, false)]
    public void CanEdit_FollowsTheStatus(string status, bool expected) =>
        Assert.Equal(expected, SelfInvoiceStateRules.CanEdit(status));

    /// <summary>The VAT registers are posted for every status but a draft and a cancelled self-invoice.</summary>
    /// <param name="status">The status.</param>
    /// <param name="expected">Whether the status allows it.</param>
    [Theory]
    [InlineData(SelfInvoiceStatuses.Draft, false)]
    [InlineData(SelfInvoiceStatuses.Cancelled, false)]
    [InlineData(SelfInvoiceStatuses.Validated, true)]
    [InlineData(SelfInvoiceStatuses.SentToSdi, true)]
    [InlineData(SelfInvoiceStatuses.RejectedNs, true)]
    public void CanReconcile_FollowsTheStatus(string status, bool expected) =>
        Assert.Equal(expected, SelfInvoiceStateRules.CanReconcile(status));

    /// <summary>A receipt is recorded only once the file was handed to SDI.</summary>
    /// <param name="status">The status.</param>
    /// <param name="expected">Whether the status allows it.</param>
    [Theory]
    [InlineData(SelfInvoiceStatuses.Draft, false)]
    [InlineData(SelfInvoiceStatuses.Validated, false)]
    [InlineData(SelfInvoiceStatuses.FailedTransmission, false)]
    [InlineData(SelfInvoiceStatuses.Cancelled, false)]
    [InlineData(SelfInvoiceStatuses.PendingSend, true)]
    [InlineData(SelfInvoiceStatuses.SentToSdi, true)]
    [InlineData(SelfInvoiceStatuses.DeliveredRc, true)]
    [InlineData(SelfInvoiceStatuses.RejectedNs, true)]
    public void CanReceiveNotification_FollowsTheStatus(string status, bool expected) =>
        Assert.Equal(expected, SelfInvoiceStateRules.CanReceiveNotification(status));

    /// <summary>The file is downloaded under the name SDI gave it, or under the number of the document before that.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task XmlQuery_NamesTheFile()
    {
        var named = new SelfInvoice { DocumentNumber = "AF-2026-00001", XmlContent = "<a/>", SdiFilename = "IT123_00001.xml" };
        var unnamed = new SelfInvoice { DocumentNumber = "AF-2026-00002", XmlContent = "<b/>", SdiFilename = " " };

        var first = await Handler(named).Handle(new GetSelfInvoiceXmlQuery(named.Id), CancellationToken.None);
        var second = await Handler(unnamed).Handle(new GetSelfInvoiceXmlQuery(unnamed.Id), CancellationToken.None);

        Assert.Equal("IT123_00001.xml", first.FileName);
        Assert.Equal("<a/>", Encoding.UTF8.GetString(first.Content.Span));
        Assert.Equal("AF-2026-00002.xml", second.FileName);
    }

    /// <summary>A self-invoice without a file, or one that does not exist, has nothing to download.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task XmlQuery_WithoutAFile_IsNotFound()
    {
        var empty = new SelfInvoice { XmlContent = string.Empty };
        var repository = new Mock<IRepository<SelfInvoice>>();
        _ = repository.Setup(r => r.GetByIdAsync(empty.Id, It.IsAny<CancellationToken>())).ReturnsAsync(empty);
        var handler = new GetSelfInvoiceXmlQueryHandler(new SelfInvoiceFinder(repository.Object));

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetSelfInvoiceXmlQuery(empty.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetSelfInvoiceXmlQuery(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    /// <summary>The receipt codes of SDI are the only ones accepted, and the lengths are limited.</summary>
    [Fact]
    public void NotificationValidator_ChecksTheCodeAndTheLengths()
    {
        var validator = new RecordSdiNotificationCommandValidator();

        Assert.True(validator.Validate(new RecordSdiNotificationCommand { NotificationType = "RC" }).IsValid);
        Assert.False(validator.Validate(new RecordSdiNotificationCommand()).IsValid);
        Assert.False(validator.Validate(new RecordSdiNotificationCommand { NotificationType = "XX" }).IsValid);
        Assert.All(SelfInvoiceStateRules.ReceiptCodes, code => Assert.True(validator.Validate(new RecordSdiNotificationCommand { NotificationType = code }).IsValid));
        Assert.Equal(
            3,
            validator.Validate(new RecordSdiNotificationCommand { NotificationType = "NS", SdiIdentificativo = new string('1', 65), ErrorCode = new string('E', 31), ErrorDescription = new string('d', 2001) }).Errors.Count);
    }

    /// <summary>The fields of an update that are sent are checked and the others are ignored.</summary>
    [Fact]
    public void UpdateValidator_ChecksTheFieldsThatWereSent()
    {
        var validator = new UpdateSelfInvoiceCommandValidator();

        Assert.True(validator.Validate(new UpdateSelfInvoiceCommand()).IsValid);
        Assert.True(validator.Validate(new UpdateSelfInvoiceCommand { DocumentType = new Optional<string?>("TD19"), RecipientCode = new Optional<string?>("ABCDEFG"), SupplierCountryCode = new Optional<string?>("DE") }).IsValid);
        Assert.False(validator.Validate(new UpdateSelfInvoiceCommand { DocumentType = new Optional<string?>("TD99") }).IsValid);
        Assert.False(validator.Validate(new UpdateSelfInvoiceCommand { SupplierName = new Optional<string?>(value: null) }).IsValid);
        Assert.False(validator.Validate(new UpdateSelfInvoiceCommand { RecipientCode = new Optional<string?>("short") }).IsValid);
        Assert.False(validator.Validate(new UpdateSelfInvoiceCommand { SupplierCountryCode = new Optional<string?>(value: null) }).IsValid);
        Assert.False(validator.Validate(new UpdateSelfInvoiceCommand { Notes = new Optional<string?>(new string('n', 2001)) }).IsValid);
    }

    /// <summary>The settings are checked field by field, and an empty command is valid.</summary>
    [Fact]
    public void SettingsValidator_ChecksTheFieldsThatWereSent()
    {
        var validator = new SaveSelfInvoiceSettingsCommandValidator();

        Assert.True(validator.Validate(new SaveSelfInvoiceSettingsCommand()).IsValid);
        Assert.True(validator.Validate(new SaveSelfInvoiceSettingsCommand { NumberingPadding = new Optional<int?>(3), DefaultRecipientCode = new Optional<string?>("ABCDEFG"), SignatureFormat = new Optional<string?>("xades"), AutoGenerateMode = new Optional<string?>("auto_validate") }).IsValid);
        Assert.False(validator.Validate(new SaveSelfInvoiceSettingsCommand { NumberingPadding = new Optional<int?>(9) }).IsValid);
        Assert.False(validator.Validate(new SaveSelfInvoiceSettingsCommand { NumberingPadding = new Optional<int?>(2) }).IsValid);
        Assert.False(validator.Validate(new SaveSelfInvoiceSettingsCommand { NumberingPadding = new Optional<int?>(value: null) }).IsValid);
        Assert.False(validator.Validate(new SaveSelfInvoiceSettingsCommand { DefaultRecipientCode = new Optional<string?>("ABC") }).IsValid);
        Assert.False(validator.Validate(new SaveSelfInvoiceSettingsCommand { DefaultRecipientCode = new Optional<string?>(string.Empty) }).IsValid);
        Assert.False(validator.Validate(new SaveSelfInvoiceSettingsCommand { SignatureFormat = new Optional<string?>("pgp") }).IsValid);
        Assert.False(validator.Validate(new SaveSelfInvoiceSettingsCommand { AutoGenerateMode = new Optional<string?>("never") }).IsValid);
        Assert.False(validator.Validate(new SaveSelfInvoiceSettingsCommand { UseTenantSdiCode = new Optional<bool?>(value: null) }).IsValid);
        Assert.False(validator.Validate(new SaveSelfInvoiceSettingsCommand { SalesVatSectionCode = new Optional<string?>(new string('s', 21)) }).IsValid);
    }

    private static GetSelfInvoiceXmlQueryHandler Handler(SelfInvoice invoice)
    {
        var repository = new Mock<IRepository<SelfInvoice>>();
        _ = repository.Setup(r => r.GetByIdAsync(invoice.Id, It.IsAny<CancellationToken>())).ReturnsAsync(invoice);
        return new GetSelfInvoiceXmlQueryHandler(new SelfInvoiceFinder(repository.Object));
    }
}
