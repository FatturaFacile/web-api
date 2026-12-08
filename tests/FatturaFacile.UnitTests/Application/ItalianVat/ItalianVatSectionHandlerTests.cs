// <copyright file="ItalianVatSectionHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatSectionHandlerTests
{
    private readonly ItalianVatHarness _harness = new();

    private CreateItalianVatSectionCommandHandler Create => new(_harness.Provider, _harness.Sections, _harness.Store, _harness.UnitOfWork.Object, _harness.Mapper);

    private UpdateItalianVatSectionCommandHandler Update => new(_harness.Provider, _harness.Sections, _harness.UnitOfWork.Object, _harness.Mapper);

    [Fact]
    public async Task List_MapsTheSectionals()
    {
        var rows = await new ListItalianVatSectionsQueryHandler(_harness.Provider, _harness.Mapper).Handle(new ListItalianVatSectionsQuery("third_party_goods"), CancellationToken.None);

        var row = Assert.Single(rows);
        Assert.Equal(("third_party_goods", "MCT", "Goods on account of third parties", null, true), (row.RegisterType, row.Code, row.Name, row.DocumentKind, row.IsActive));
    }

    [Fact]
    public async Task Create_StoresTheCodeUpperCaseAfterTheDefaults()
    {
        var command = new CreateItalianVatSectionCommand { RegisterType = "sales", Code = "exp", Name = "Export", DocumentKind = "ordinary" };

        var created = await Create.Handle(command, CancellationToken.None);

        Assert.Equal(("EXP", true), (created.Code, created.IsActive));
        Assert.Equal(10, _harness.Sections.Items.Count);
    }

    [Fact]
    public async Task Create_RefusesATakenCode()
    {
        var command = new CreateItalianVatSectionCommand { RegisterType = "sales", Code = "ven", Name = "Export", IsActive = false };

        var refusal = await Assert.ThrowsAsync<RequestValidationException>(() => Create.Handle(command, CancellationToken.None));

        Assert.Equal("code", Assert.Single(refusal.Errors).Key);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSentFields()
    {
        var section = _harness.AddSection();

        var renamed = await Update.Handle(new UpdateItalianVatSectionCommand(section.Id) { Name = new Optional<string?>("New") }, CancellationToken.None);
        var closed = await Update.Handle(new UpdateItalianVatSectionCommand(section.Id) { IsActive = new Optional<bool?>(value: false) }, CancellationToken.None);

        Assert.Equal(("New", true), (renamed.Name, renamed.IsActive));
        Assert.Equal(("New", false), (closed.Name, closed.IsActive));
    }

    [Fact]
    public async Task Update_RefusesAnUnknownSectional() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Update.Handle(new UpdateItalianVatSectionCommand(Guid.CreateVersion7()), CancellationToken.None));

    [Fact]
    public void CreateValidator_ChecksEveryField()
    {
        var validator = new CreateItalianVatSectionCommandValidator();

        var empty = validator.Validate(new CreateItalianVatSectionCommand());
        var wrong = validator.Validate(new CreateItalianVatSectionCommand { RegisterType = "x", Code = "a b", Name = new string('n', 121), DocumentKind = "x" });
        var longCode = validator.Validate(new CreateItalianVatSectionCommand { RegisterType = "sales", Code = new string('A', 21), Name = "n" });
        var valid = validator.Validate(new CreateItalianVatSectionCommand { RegisterType = "sales", Code = "A-1", Name = "n" });

        Assert.Equal(["register_type", "code", "name"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["register_type", "code", "name", "document_kind"], wrong.Errors.Select(e => e.PropertyName));
        Assert.Equal("code", Assert.Single(longCode.Errors).PropertyName);
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void UpdateValidator_RefusesSentNulls()
    {
        var validator = new UpdateItalianVatSectionCommandValidator();

        var nulls = validator.Validate(new UpdateItalianVatSectionCommand(Guid.Empty) { Name = new Optional<string?>(value: null), IsActive = new Optional<bool?>(value: null) });
        var nothing = validator.Validate(new UpdateItalianVatSectionCommand(Guid.Empty));

        Assert.Equal(["name", "is_active"], nulls.Errors.Select(e => e.PropertyName));
        Assert.True(nothing.IsValid);
    }
}
