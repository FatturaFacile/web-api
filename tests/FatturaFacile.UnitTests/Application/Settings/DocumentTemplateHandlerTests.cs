// <copyright file="DocumentTemplateHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Settings.DocumentTemplates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Settings;

public sealed class DocumentTemplateHandlerTests
{
    private static readonly string PngBase64 = Convert.ToBase64String([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00]);
    private readonly InMemoryRepository<DocumentTemplate> _templates = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public async Task Save_CreatesTheTemplateWithTheSuppliedFields()
    {
        var command = new SaveDocumentTemplateCommand("invoice")
        {
            LogoBase64 = Set<string?>(PngBase64),
            PrimaryColor = Set<string?>("#112233"),
            SecondaryColor = Set<string?>("#445566"),
            FooterText = Set<string?>("<p>Thanks</p>"),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_templates.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("invoice", dto.DocumentType);
        Assert.Equal("#112233", dto.PrimaryColor);
        Assert.Equal("#445566", dto.SecondaryColor);
        Assert.Equal("Thanks", dto.FooterText);
        Assert.StartsWith("data:image/png;base64,", dto.LogoDataUri, StringComparison.Ordinal);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_WithoutFields_CreatesAnEmptyTemplate()
    {
        var dto = await SaveHandler().Handle(new SaveDocumentTemplateCommand(DocumentTemplateTypes.Default), CancellationToken.None);

        Assert.Single(_templates.Added);
        Assert.Null(dto.PrimaryColor);
        Assert.Null(dto.LogoDataUri);
    }

    [Fact]
    public async Task Save_ExistingTemplate_ChangesOnlyTheSuppliedFields()
    {
        var existing = new DocumentTemplate("quote");
        existing.ChangePrimaryColor("#111111");
        existing.ChangeSecondaryColor("#222222");
        existing.ChangeFooterText("Keep");
        existing.ChangeLogo(PngBase64);
        _templates.Items.Add(existing);

        var dto = await SaveHandler().Handle(
            new SaveDocumentTemplateCommand("quote") { PrimaryColor = Set<string?>("#333333"), LogoBase64 = Set<string?>(null) },
            CancellationToken.None);

        Assert.Empty(_templates.Added);
        Assert.Equal(existing.Id, dto.Id);
        Assert.Equal("#333333", dto.PrimaryColor);
        Assert.Equal("#222222", dto.SecondaryColor);
        Assert.Equal("Keep", dto.FooterText);
        Assert.Null(dto.LogoDataUri);
    }

    [Fact]
    public async Task Save_ExplicitNulls_ClearTheFields()
    {
        var existing = new DocumentTemplate("order");
        existing.ChangeSecondaryColor("#222222");
        existing.ChangeFooterText("Gone");
        _templates.Items.Add(existing);

        var dto = await SaveHandler().Handle(
            new SaveDocumentTemplateCommand("order") { SecondaryColor = Set<string?>(null), FooterText = Set<string?>(null) },
            CancellationToken.None);

        Assert.Null(dto.SecondaryColor);
        Assert.Null(dto.FooterText);
    }

    [Fact]
    public async Task Delete_RemovesTheTemplateOfTheTypeAndIsIdempotent()
    {
        var invoice = new DocumentTemplate("invoice");
        var quote = new DocumentTemplate("quote");
        _templates.Items.Add(invoice);
        _templates.Items.Add(quote);
        var handler = new DeleteDocumentTemplateCommandHandler(_templates, new FakeQueryExecutor(), _unitOfWork.Object);

        var first = await handler.Handle(new DeleteDocumentTemplateCommand("invoice"), CancellationToken.None);
        var second = await handler.Handle(new DeleteDocumentTemplateCommand("invoice"), CancellationToken.None);

        Assert.True(first);
        Assert.True(second);
        Assert.Equal([quote], _templates.Items);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task List_ReturnsTheTemplatesOrderedByType()
    {
        _templates.Items.Add(new DocumentTemplate("quote"));
        _templates.Items.Add(new DocumentTemplate("default"));
        _templates.Items.Add(new DocumentTemplate("invoice"));
        var handler = new ListDocumentTemplatesQueryHandler(_templates, new FakeQueryExecutor(), TestMapper.Create());

        var result = await handler.Handle(new ListDocumentTemplatesQuery(), CancellationToken.None);

        Assert.Equal(["default", "invoice", "quote"], result.Select(t => t.DocumentType));
    }

    [Fact]
    public async Task Handlers_RejectNullRequests()
    {
        var mapper = TestMapper.Create();
        var executor = new FakeQueryExecutor();

        await Assert.ThrowsAsync<ArgumentNullException>(() => SaveHandler().Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DeleteDocumentTemplateCommandHandler(_templates, executor, _unitOfWork.Object).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListDocumentTemplatesQueryHandler(_templates, executor, mapper).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Validator_AcceptsAnEmptyAndAFullPayload()
    {
        var validator = new SaveDocumentTemplateCommandValidator();

        Assert.True(validator.Validate(new SaveDocumentTemplateCommand("default")).IsValid);
        Assert.True(validator.Validate(new SaveDocumentTemplateCommand("service_report")
        {
            LogoBase64 = Set<string?>(PngBase64),
            PrimaryColor = Set<string?>("#ABCDEF"),
            SecondaryColor = Set<string?>(null),
            FooterText = Set<string?>(new string('f', 500)),
        }).IsValid);
    }

    [Fact]
    public void Validator_RejectsEveryInvalidField()
    {
        var command = new SaveDocumentTemplateCommand("receipt")
        {
            LogoBase64 = Set<string?>("PHN2Zz48L3N2Zz4="),
            PrimaryColor = Set<string?>("red"),
            SecondaryColor = Set<string?>("#12"),
            FooterText = Set<string?>(new string('f', 501)),
        };

        var fields = new SaveDocumentTemplateCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

        Assert.Equal(["footer_text", "logo_base64", "primary_color", "secondary_color", "type"], fields);
    }

    [Fact]
    public void Validator_OversizedLogo_IsReportedOnceAsTooLong()
    {
        var command = new SaveDocumentTemplateCommand("invoice") { LogoBase64 = Set<string?>(new string('A', DocumentLogo.MaxBase64Length + 4)) };

        var errors = new SaveDocumentTemplateCommandValidator().Validate(command).Errors;

        Assert.Single(errors);
        Assert.Equal("logo_base64", errors[0].PropertyName);
    }

    [Fact]
    public void Mapping_ExposesTheStoredAttributes()
    {
        var template = new DocumentTemplate("delivery_note");
        template.ChangePrimaryColor("#010203");

        var dto = TestMapper.Create().Map<DocumentTemplateDto>(template);

        Assert.Equal("delivery_note", dto.DocumentType);
        Assert.Equal("#010203", dto.PrimaryColor);
        Assert.Equal(template.Id, dto.Id);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private SaveDocumentTemplateCommandHandler SaveHandler() =>
        new(_templates, new FakeQueryExecutor(), _unitOfWork.Object, TestMapper.Create());
}
