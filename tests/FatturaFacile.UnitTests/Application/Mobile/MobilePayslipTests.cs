// <copyright file="MobilePayslipTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable SA1202, SA1204 // Tests read top-down after the shared helpers.

using FatturaFacile.Application.Mobile.Payslips;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobilePayslipTests
{
    private static readonly byte[] Pdf = [.. "%PDF-1.7 test"u8];

    private readonly MobileHarness _h = new();

    private PublishPayslipCommandHandler Handler() =>
        new(_h.Documents, _h.Memberships, _h.Users.Object, _h.Files.Object, _h.Push, _h.Translator.Object, _h.TenantProvider.Object, _h.Clock.Object, _h.UnitOfWork.Object);

    private static PublishPayslipCommand Publish(Guid user, string title = "Payslip June 2026", string type = PayslipDocumentTypes.Payslip) =>
        new(user, type, 2026, 6, title, "CH", Pdf.Length, Pdf);

    [Fact]
    public async Task Publish_StoresThePdfPublishesTheDocumentAndNotifiesTheEmployeeInTheirLanguage()
    {
        var employee = _h.AddUser("Eva Employee", locale: "de-CH");
        _ = _h.AddDevice(userId: employee.Id, configure: d => d.PushToken = "tok");
        string? savedPath = null;
        _h.Files.Setup(f => f.SaveAsync(It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()))
            .Callback((string path, ReadOnlyMemory<byte> _, CancellationToken _) => savedPath = path)
            .Returns(Task.CompletedTask);

        var dto = await Handler().Handle(Publish(employee.Id), default);

        var document = Assert.Single(_h.Documents.Added);
        Assert.Equal(document.Id, dto.Id);
        Assert.Equal(employee.Id, document.UserId);
        Assert.Equal(PayslipDocumentTypes.Payslip, dto.DocumentType);
        Assert.Equal(2026, dto.PeriodYear);
        Assert.Equal(6, dto.PeriodMonth);
        Assert.Equal("CH", dto.Country);
        Assert.Equal(MobileHarness.Now, dto.PublishedAt);
        Assert.Null(dto.ReadAt);
        Assert.Equal(savedPath, document.FilePath);
        Assert.EndsWith(".pdf", document.FilePath, StringComparison.Ordinal);
        Assert.Contains(_h.TenantId.ToString("N"), document.FilePath, StringComparison.Ordinal);
        Assert.Contains(employee.Id.ToString("N"), document.FilePath, StringComparison.Ordinal);
        Assert.Equal(1, _h.Saves);
        var (_, token, message) = Assert.Single(_h.Pushes);
        Assert.Equal("tok", token);
        Assert.Equal(PublishPayslipCommandHandler.PushTitleKey + "@de-CH", message.Title);
        Assert.Equal("Payslip June 2026", message.Body);
        Assert.Equal("document_published", message.Data["type"]);
        Assert.Equal(document.Id.ToString(), message.Data["document_id"]);
        Assert.Equal("payslip", message.Data["document_type"]);
    }

    [Fact]
    public async Task Publish_FallsBackToEnglishForAnUnsupportedLocaleAndForAMissingTranslation()
    {
        var odd = _h.AddUser("Otto Odd", locale: "xx");
        _ = _h.AddDevice(userId: odd.Id, configure: d => d.PushToken = "tok");

        _ = await Handler().Handle(Publish(odd.Id), default);
        Assert.Equal(PublishPayslipCommandHandler.PushTitleKey + "@en", _h.Pushes[0].Message.Title);

        _h.Translator.Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
        _ = await Handler().Handle(Publish(odd.Id), default);
        Assert.Equal("New document available", _h.Pushes[1].Message.Title);
    }

    [Fact]
    public async Task Publish_StillPublishesWhenTheEmployeeCannotBeReachedByPush()
    {
        var employee = _h.AddUser("Eva Employee");

        _ = await Handler().Handle(Publish(employee.Id, type: PayslipDocumentTypes.Cu), default);

        Assert.Single(_h.Documents.Added);
        Assert.Empty(_h.Pushes);
    }

    [Fact]
    public async Task Publish_RefusesAnEmployeeWhoIsNotAMemberOfTheCompany()
    {
        var stranger = Guid.NewGuid();
        _h.Memberships.Items.Add(new FatturaFacile.Domain.Platform.TenantMembership(Guid.NewGuid(), stranger));

        var error = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Handler().Handle(Publish(stranger), default));

        Assert.Equal("user_id", error.Field);
        Assert.Equal(PublishPayslipCommandHandler.UnknownUserCode, error.Code);
        Assert.Empty(_h.Documents.Added);
        _h.Files.Verify(f => f.SaveAsync(It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, default));
    }

    [Fact]
    public void Dto_HidesThePathOfTheFile()
    {
        var document = new PayslipDocument { UserId = Guid.NewGuid(), Title = "T", FilePath = "secret/path.pdf", ReadIp = "1.2.3.4", ReadDeviceId = "d" };

        var dto = PayslipDocumentDto.From(document);

        Assert.Equal("d", dto.ReadDeviceId);
        Assert.DoesNotContain("secret", System.Text.Json.JsonSerializer.Serialize(dto), StringComparison.Ordinal);
        Assert.DoesNotContain("1.2.3.4", System.Text.Json.JsonSerializer.Serialize(dto), StringComparison.Ordinal);
        _ = Assert.Throws<ArgumentNullException>(() => PayslipDocumentDto.From(null!));
    }
}
