// <copyright file="SaveAccountingTemplateCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveAccountingTemplateCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_CreatesATemplateWithTheLaravelDefaults()
    {
        var dto = await CreateHandler().Handle(CreateCommand("NEW_ONE"), CancellationToken.None);

        var template = Assert.Single(_harness.AccountingTemplates.Added);
        Assert.Equal(("NEW_ONE", "general", "standard", "statutory"), (template.Code, template.Category, template.JournalType, template.LedgerType));
        Assert.True(template.IsActive);
        Assert.False(template.IsSystem);
        Assert.Equal(("NEW_ONE", "Name NEW_ONE"), (dto.Code, dto.Name));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatesATemplateWithEveryFieldGiven()
    {
        var command = CreateCommand("FULL");
        var full = new SaveAccountingTemplateCommand("en")
        {
            Code = new Optional<string?>("FULL"),
            Category = new Optional<string?>("payroll"),
            JournalType = new Optional<string?>("adjusting"),
            LedgerType = new Optional<string?>("tax"),
            Names = command.Names,
            Descriptions = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "About" }),
            Parameters = command.Parameters,
            Lines = command.Lines,
            IsActive = new Optional<bool?>(false),
        };

        var dto = await CreateHandler().Handle(full, CancellationToken.None);

        Assert.Equal(("payroll", "adjusting", "tax", false), (dto.Category, dto.JournalType, dto.LedgerType, dto.IsActive));
        Assert.Equal("About", dto.Description);
    }

    [Fact]
    public async Task Handle_ChangesOnlyTheFieldsThatAreSent()
    {
        var template = _harness.AddTemplate("OWN", _harness.Tenant.Id);
        var command = new SaveAccountingTemplateCommand("en", template.Id)
        {
            Category = new Optional<string?>("payroll"),
            IsActive = new Optional<bool?>(false),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("OWN", "payroll", false), (dto.Code, dto.Category, dto.IsActive));
        Assert.Equal(3, template.Lines.Count);
        Assert.Equal("Name OWN", template.Names["en"]);
        Assert.Empty(_harness.AccountingTemplates.Added);
    }

    [Fact]
    public async Task Handle_ReplacesTheCodeTheNamesTheParametersAndTheLines()
    {
        var template = _harness.AddTemplate("OWN", _harness.Tenant.Id);
        var command = CreateCommand("RENAMED") with { Id = template.Id };

        _ = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal("RENAMED", template.Code);
        Assert.Equal(2, template.Lines.Count);
        Assert.Equal(["amount", "expense", "payable"], template.Parameters.Select(p => p.Key));
    }

    [Fact]
    public async Task Handle_ClearsTheDescriptionsAndIgnoresNullClassifiers()
    {
        var template = _harness.AddTemplate("OWN", _harness.Tenant.Id);
        var command = new SaveAccountingTemplateCommand("en", template.Id)
        {
            Descriptions = new Optional<IReadOnlyDictionary<string, string?>?>(value: null),
            Category = new Optional<string?>(value: null),
            IsActive = new Optional<bool?>(value: null),
            Names = new Optional<IReadOnlyDictionary<string, string?>?>(value: null),
            Parameters = new Optional<IReadOnlyList<AccountingTemplateParameterInput>?>(value: null),
            Lines = new Optional<IReadOnlyList<AccountingTemplateLineInput>?>(value: null),
        };

        _ = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Null(template.Descriptions);
        Assert.Equal("expense", template.Category);
        Assert.True(template.IsActive);
        Assert.Equal("Name OWN", template.Names["en"]);
        Assert.Equal(3, template.Lines.Count);
    }

    [Fact]
    public async Task Handle_TurnsMissingInputPartsIntoBlanksTheDomainRefuses()
    {
        var command = CreateCommand("BAD") with
        {
            Parameters = new Optional<IReadOnlyList<AccountingTemplateParameterInput>?>([new AccountingTemplateParameterInput(null, null)]),
        };

        await Assert.ThrowsAsync<ArgumentException>(() => CreateHandler().Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RefusesAGlobalOrSystemTemplate()
    {
        var global = _harness.AddTemplate("GLOBAL", tenantId: null);
        var system = _harness.AddTemplate("SYSTEM", _harness.Tenant.Id, system: true);

        var first = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler().Handle(new SaveAccountingTemplateCommand("en", global.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateHandler().Handle(new SaveAccountingTemplateCommand("en", system.Id), CancellationToken.None));

        Assert.Equal(AccountingTemplateErrors.SystemReadonly, first.Code);
    }

    [Fact]
    public Task Handle_RejectsAnUnknownTemplate() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SaveAccountingTemplateCommand("en", Guid.NewGuid()), CancellationToken.None));

    private static SaveAccountingTemplateCommand CreateCommand(string code) => new("en")
    {
        Code = new Optional<string?>(code),
        Names = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = "Nome " + code, ["de"] = "Name " + code, ["fr"] = "Nom " + code, ["en"] = "Name " + code }),
        Parameters = new Optional<IReadOnlyList<AccountingTemplateParameterInput>?>([new("amount", "amount"), new("expense", "account"), new("payable", "account")]),
        Lines = new Optional<IReadOnlyList<AccountingTemplateLineInput>?>([new("$expense", "debit", "amount", null), new("$payable", "credit", "amount", "Payable")]),
    };

    private SaveAccountingTemplateCommandHandler CreateHandler() => new(_harness.AccountingTemplates, _harness.UnitOfWork.Object);
}
