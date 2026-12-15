// <copyright file="ContractTemplateHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Templates;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ContractAuthoring;

public sealed class ContractTemplateHandlerTests
{
    private readonly InMemoryRepository<ContractTemplate> _templates = new();
    private readonly InMemoryRepository<ContractTemplateClause> _entries = new();
    private readonly InMemoryRepository<ContractClause> _clauses = new();
    private readonly InMemoryRepository<ContractClauseVersion> _versions = new();
    private readonly InMemoryRepository<ContractClauseFallback> _fallbacks = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public async Task Save_CreatesATemplate_WithItsVariablesAndClausesInOrder()
    {
        var parties = AddClause("PARTIES", approved: true);
        var courts = AddClause("COURTS", approved: true);
        var command = new SaveContractTemplateCommand(null)
        {
            Name = new Optional<string?>("Supply"),
            ContractKind = new Optional<string?>(ContractKinds.Supplier),
            Status = new Optional<string?>(ContractTemplateStatuses.Active),
            Variables = new Optional<IReadOnlyList<ContractTemplateVariableInput>?>([new("buyer", "Buyer", true, null), new("city", null, null, "Zurich")]),
            Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>([new(parties.Id, null), new(courts.Id, true)]),
        };

        var created = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("Supply", ContractKinds.Supplier, "active"), (created.Name, created.ContractKind, created.Status));
        Assert.Equal(new[] { "buyer:True", "city:False" }, created.Variables.Select(v => $"{v.Key}:{v.Required}").ToArray());
        Assert.Equal((null, "Zurich"), (created.Variables[1].Label, created.Variables[1].Default));
        Assert.Equal(new[] { "PARTIES:1:False", "COURTS:2:True" }, created.Clauses.Select(c => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{c.Code}:{c.Position}:{c.IsOptional}")).ToArray());
        Assert.Single(_templates.Added);
        Assert.Equal(2, _entries.Added.Count);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_CreatesADraft_WhenNoStateIsGiven_AndKeepsNoVariables()
    {
        var clause = AddClause("DRAFT");
        var command = new SaveContractTemplateCommand(null)
        {
            Name = new Optional<string?>("Quiet"),
            Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>([new(clause.Id, false)]),
        };

        var created = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("draft", null), (created.Status, created.ContractKind));
        Assert.Empty(created.Variables);
        Assert.Null(_templates.Items.Single().Variables);
    }

    [Fact]
    public async Task Save_RefusesUnknownClauses_WithAFieldErrorForEach()
    {
        var known = AddClause("KNOWN", approved: true);
        var command = new SaveContractTemplateCommand(null)
        {
            Name = new Optional<string?>("N"),
            Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>([new(Guid.NewGuid(), null), new(known.Id, null), new(Guid.NewGuid(), null)]),
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => SaveHandler().Handle(command, CancellationToken.None));

        Assert.Equal(new[] { "clauses.0.clause_id", "clauses.2.clause_id" }, error.Errors.Keys.Order(StringComparer.Ordinal).ToArray());
        Assert.Empty(_templates.Added);
    }

    [Fact]
    public async Task Save_RefusesAnActiveTemplate_ThatHoldsClausesThatAreNotApproved()
    {
        var approved = AddClause("OK", approved: true);
        var draftB = AddClause("B-DRAFT");
        var draftA = AddClause("A-DRAFT");
        var command = new SaveContractTemplateCommand(null)
        {
            Name = new Optional<string?>("N"),
            Status = new Optional<string?>(ContractTemplateStatuses.Active),
            Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>([new(approved.Id, null), new(draftB.Id, null), new(draftA.Id, null)]),
        };

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SaveHandler().Handle(command, CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.TemplateUnapprovedClausesCode, error.Code);
        Assert.Equal("A-DRAFT, B-DRAFT", error.Parameters["codes"]);
    }

    [Fact]
    public async Task Save_ChangesOnlyTheFieldsThatAreSent_AndReplacesTheClauses()
    {
        var first = AddClause("FIRST", approved: true);
        var second = AddClause("SECOND", approved: true);
        var template = AddTemplate("Original", ContractKinds.Customer, first);

        var renamed = await SaveHandler().Handle(new SaveContractTemplateCommand(template.Id) { Name = new Optional<string?>("Renamed") }, CancellationToken.None);
        var swapped = await SaveHandler().Handle(
            new SaveContractTemplateCommand(template.Id)
            {
                Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>([new(second.Id, null), new(first.Id, true)]),
                ContractKind = new Optional<string?>(value: null),
                Variables = new Optional<IReadOnlyList<ContractTemplateVariableInput>?>([]),
            },
            CancellationToken.None);

        Assert.Equal(("Renamed", ContractKinds.Customer, 1), (renamed.Name, renamed.ContractKind, renamed.Clauses.Count));
        Assert.Equal(new[] { "SECOND", "FIRST" }, swapped.Clauses.Select(c => c.Code).ToArray());
        Assert.Equal((null, "[]"), (swapped.ContractKind, _templates.Items.Single().Variables));
        Assert.Equal(2, _entries.Items.Count);
        Assert.Equal(2, _templates.Updated.Count);
    }

    [Fact]
    public async Task Save_ActivatingATemplate_ChecksTheClausesItAlreadyHolds()
    {
        var draft = AddClause("DRAFT");
        var template = AddTemplate("Pending", null, draft);
        var empty = new ContractTemplate("Empty", null, ContractTemplateStatuses.Draft, null);
        _templates.Items.Add(empty);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SaveHandler().Handle(new SaveContractTemplateCommand(template.Id) { Status = new Optional<string?>(ContractTemplateStatuses.Active) }, CancellationToken.None));
        var emptyActive = await SaveHandler().Handle(new SaveContractTemplateCommand(empty.Id) { Status = new Optional<string?>(ContractTemplateStatuses.Active) }, CancellationToken.None);

        Assert.Equal(ContractAuthoringErrors.TemplateUnapprovedClausesCode, error.Code);
        Assert.Equal("active", emptyActive.Status);
    }

    [Fact]
    public async Task Save_NeedsTheTemplate_WhenChangingOne()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(new SaveContractTemplateCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.TemplateNotFoundCode, error.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => SaveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ShowsATemplate_WithItsClauses_OrNotFound()
    {
        var clause = AddClause("SHOWN", approved: true);
        var template = AddTemplate("Shown", null, clause);

        var shown = await new GetContractTemplateQueryHandler(Book()).Handle(new GetContractTemplateQuery(template.Id), CancellationToken.None);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetContractTemplateQueryHandler(Book()).Handle(new GetContractTemplateQuery(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new GetContractTemplateQueryHandler(Book()).Handle(null!, CancellationToken.None));

        Assert.Equal(("SHOWN", "SHOWN"), (shown.Clauses.Single().Code, shown.Clauses.Single().Title));
        Assert.Equal(ContractAuthoringErrors.TemplateNotFoundCode, missing.Code);
    }

    [Fact]
    public async Task Get_ShowsAClauseThatIsGone_WithoutItsCodeAndTitle()
    {
        var template = new ContractTemplate("Orphan", null, ContractTemplateStatuses.Draft, null);
        _templates.Items.Add(template);
        _entries.Items.Add(new ContractTemplateClause(template.Id, Guid.NewGuid(), 1, isOptional: false));

        var shown = await new GetContractTemplateQueryHandler(Book()).Handle(new GetContractTemplateQuery(template.Id), CancellationToken.None);

        Assert.Equal((null, null), (shown.Clauses.Single().Code, shown.Clauses.Single().Title));
    }

    [Fact]
    public async Task Delete_RemovesTheTemplate_OrFailsWhenItIsMissing()
    {
        var template = AddTemplate("Doomed", null);
        var handler = new DeleteContractTemplateCommandHandler(Book(), _templates, _unitOfWork.Object);

        _ = await handler.Handle(new DeleteContractTemplateCommand(template.Id), CancellationToken.None);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteContractTemplateCommand(template.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.Empty(_templates.Items);
        Assert.Equal(ContractAuthoringErrors.TemplateNotFoundCode, missing.Code);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task List_ThroughTheGrid_PresentsTemplatesWithTheirClauses()
    {
        var clause = AddClause("LISTED", approved: true);
        var template = AddTemplate("Listed", null, clause);
        var grid = new Mock<IGridQuery>();
        _ = grid.Setup(g => g.ExecuteAsync(
                It.IsAny<IQueryable<ContractTemplate>>(),
                ContractTemplateGridColumns.Map,
                It.IsAny<GridRequest>(),
                It.IsAny<Func<IQueryable<ContractTemplate>, IQueryable<ContractTemplate>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(GridResult.FromPage(new GridPagedResult<ContractTemplate>([template], 1, 1, 25)));
        var handler = new ListContractTemplatesQueryHandler(_templates, Book(), grid.Object);

        var result = await handler.Handle(new ListContractTemplatesQuery(GridRequest.Default, new ContractTemplateFilter("draft", ContractKinds.Supplier)), CancellationToken.None);
        _ = await handler.Handle(new ListContractTemplatesQuery(GridRequest.Default, new ContractTemplateFilter(null, null)), CancellationToken.None);

        var row = Assert.Single(result.Page!.Items);
        Assert.Equal(("Listed", "LISTED"), (row.Name, row.Clauses.Single().Code));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_ThroughTheGrid_CanAnswerTheDistinctValuesOfAColumn()
    {
        var grid = new Mock<IGridQuery>();
        _ = grid.Setup(g => g.ExecuteAsync(
                It.IsAny<IQueryable<ContractTemplate>>(),
                ContractTemplateGridColumns.Map,
                It.IsAny<GridRequest>(),
                It.IsAny<Func<IQueryable<ContractTemplate>, IQueryable<ContractTemplate>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(GridResult.FromValues<ContractTemplate>(new GridValuesResult("status", [], Truncated: false)));

        var result = await new ListContractTemplatesQueryHandler(_templates, Book(), grid.Object).Handle(
            new ListContractTemplatesQuery(GridRequest.Default, new ContractTemplateFilter(null, null)),
            CancellationToken.None);

        Assert.Equal("status", result.Values!.Column);
        Assert.Null(result.Page);
    }

    [Fact]
    public async Task Preview_AssemblesTheText_WithoutStoringIt()
    {
        var clause = AddClause("PREVIEW", approved: true, body: "Hello {{name}}.");
        var template = AddTemplate("Preview", null, clause);
        template.Revise(null, changeKind: false, null, ContractTemplateStatuses.Active, changeVariables: true, /*lang=json,strict*/ "[{\"key\":\"name\",\"required\":true}]");
        var variables = new Dictionary<string, JsonElement> { ["name"] = JsonSerializer.SerializeToElement("Ada") };

        var preview = await PreviewHandler().Handle(new PreviewContractTemplateQuery(template.Id, variables, null, null), CancellationToken.None);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => PreviewHandler().Handle(new PreviewContractTemplateQuery(Guid.NewGuid(), null, null, null), CancellationToken.None));
        var noValue = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => PreviewHandler().Handle(new PreviewContractTemplateQuery(template.Id, null, null, null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => PreviewHandler().Handle(null!, CancellationToken.None));

        Assert.Equal("PREVIEW\nHello Ada.", preview.Body);
        Assert.Equal(ContractAuthoringErrors.TemplateNotFoundCode, missing.Code);
        Assert.Equal(ContractAuthoringErrors.TemplateMissingVariablesCode, noValue.Code);
        Assert.Empty(_templates.Updated);
    }

    [Fact]
    public async Task Preview_ReadsNumbersAndFlagsAsText()
    {
        var clause = AddClause("PLAIN", approved: true, body: "{{n}}|{{on}}|{{off}}|{{nil}}.");
        var template = AddTemplate("Plain", null, clause);
        template.Revise(null, changeKind: false, null, ContractTemplateStatuses.Active, changeVariables: true, /*lang=json,strict*/ "[{\"key\":\"n\"},{\"key\":\"on\"},{\"key\":\"off\"},{\"key\":\"nil\",\"default\":\"-\"}]");
        var variables = new Dictionary<string, JsonElement>
        {
            ["n"] = JsonSerializer.SerializeToElement(12),
            ["on"] = JsonSerializer.SerializeToElement(true),
            ["off"] = JsonSerializer.SerializeToElement(false),
            ["nil"] = JsonSerializer.SerializeToElement<string?>(null),
            ["ignored"] = JsonSerializer.SerializeToElement(new[] { 1 }),
        };

        var preview = await PreviewHandler().Handle(new PreviewContractTemplateQuery(template.Id, variables, null, null), CancellationToken.None);

        Assert.Equal("PLAIN\n12|1||-.", preview.Body);
    }

    [Fact]
    public void TheBook_WritesAndReadsVariables_AndToleratesOddStoredValues()
    {
        var json = ContractTemplateBook.EncodeVariables([new("a", "A", true, "x"), new("b", null, null, null)]);

        Assert.Equal(/*lang=json,strict*/ "[{\"key\":\"a\",\"label\":\"A\",\"required\":true,\"default\":\"x\"},{\"key\":\"b\",\"label\":null,\"required\":false,\"default\":null}]", json);
        Assert.Null(ContractTemplateBook.EncodeVariables(null));
        Assert.Equal(new[] { "a", "b" }, ContractTemplateBook.DecodeVariables(json).Select(v => v.Key).ToArray());
        Assert.Empty(ContractTemplateBook.DecodeVariables(null));
        Assert.Empty(ContractTemplateBook.DecodeVariables("  "));
        Assert.Empty(ContractTemplateBook.DecodeVariables(/*lang=json,strict*/ "{\"key\":\"a\"}"));
        var odd = ContractTemplateBook.DecodeVariables(/*lang=json,strict*/ "[1,{\"label\":\"no key\"},{\"key\":\"n\",\"label\":5,\"required\":\"yes\",\"default\":true},{\"key\":\"o\",\"label\":{},\"default\":[1]},{\"key\":\"z\",\"label\":false,\"default\":null}]");
        Assert.Equal(new[] { "n", "o", "z" }, odd.Select(v => v.Key).ToArray());
        Assert.Equal(("5", false, "1"), (odd[0].Label, odd[0].Required, odd[0].Default));
        Assert.Equal((null, null), (odd[1].Label, odd[1].Default));
        Assert.Equal((null, null), (odd[2].Label, odd[2].Default));
    }

    [Fact]
    public async Task TheBook_GuardsItsArguments()
    {
        var book = Book();

        _ = Assert.Throws<ArgumentNullException>(() => Discard(book.PresentAsync(null!, CancellationToken.None)));
        _ = Assert.Throws<ArgumentNullException>(() => Discard(book.ReplaceClausesAsync(null!, [], CancellationToken.None)));
        _ = Assert.Throws<ArgumentNullException>(() => Discard(book.ReplaceClausesAsync(new ContractTemplate("T", null, ContractTemplateStatuses.Draft, null), null!, CancellationToken.None)));
        var none = await book.PresentAsync([], CancellationToken.None);
        Assert.Empty(none);
    }

    [Fact]
    public void TheSaveValidator_RequiresTheNameAndClausesOnCreation()
    {
        var validator = new SaveContractTemplateCommandValidator();

        var empty = validator.Validate(new SaveContractTemplateCommand(null));
        var valid = validator.Validate(Valid());

        Assert.Equal(new[] { "clauses", "name" }, Fields(empty));
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void TheSaveValidator_ChecksTheFieldsThatAreSentOnAChange()
    {
        var validator = new SaveContractTemplateCommandValidator();

        var nothing = validator.Validate(new SaveContractTemplateCommand(Guid.NewGuid()));
        var blank = validator.Validate(new SaveContractTemplateCommand(Guid.NewGuid())
        {
            Name = new Optional<string?>(value: null),
            Status = new Optional<string?>(value: null),
            Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>(value: null),
        });

        Assert.True(nothing.IsValid);
        Assert.Equal(new[] { "clauses", "name", "status" }, Fields(blank));
    }

    [Fact]
    public void TheSaveValidator_ChecksTheKindTheStateAndTheLimits()
    {
        var validator = new SaveContractTemplateCommandValidator();
        var tooMany = Enumerable.Range(0, 201).Select(_ => new ContractTemplateClauseInput(Guid.NewGuid(), null)).ToList();

        var wrong = validator.Validate(Valid());
        var bad = validator.Validate(new SaveContractTemplateCommand(null)
        {
            Name = new Optional<string?>(new string('n', 256)),
            ContractKind = new Optional<string?>("partner"),
            Status = new Optional<string?>("published"),
            Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>(tooMany),
        });
        var none = validator.Validate(new SaveContractTemplateCommand(null) { Name = new Optional<string?>("N"), Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>([]) });
        var noClauseId = validator.Validate(new SaveContractTemplateCommand(null) { Name = new Optional<string?>("N"), Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>([new(null, null)]) });

        Assert.True(wrong.IsValid);
        Assert.Equal(new[] { "clauses", "contract_kind", "name", "status" }, Fields(bad));
        Assert.Equal(new[] { "clauses" }, Fields(none));
        Assert.Equal(new[] { "clauses.0.clause_id" }, Fields(noClauseId));
    }

    [Fact]
    public void TheSaveValidator_ChecksTheVariables()
    {
        var validator = new SaveContractTemplateCommandValidator();
        var many = Enumerable.Range(0, 101).Select(index => new ContractTemplateVariableInput("k" + index.ToString(System.Globalization.CultureInfo.InvariantCulture), null, null, null)).ToList();

        var result = validator.Validate(WithVariables(
            Valid(),
            new ContractTemplateVariableInput(null, null, null, null),
            new ContractTemplateVariableInput(new string('k', 61), new string('l', 121), null, new string('d', 501)),
            new ContractTemplateVariableInput("bad key", null, null, null),
            new ContractTemplateVariableInput("ok", null, null, null),
            new ContractTemplateVariableInput("ok", null, null, null)));
        var tooMany = validator.Validate(WithVariables(Valid(), [.. many]));
        var fine = validator.Validate(WithVariables(Valid(), new ContractTemplateVariableInput("a.b-c_1", "Label", true, "Default")));

        Assert.Equal(new[] { "variables.0.key", "variables.1.default", "variables.1.key", "variables.1.label", "variables.2.key", "variables.4.key" }, Fields(result));
        Assert.Equal(new[] { "variables" }, Fields(tooMany));
        Assert.True(fine.IsValid);
    }

    [Fact]
    public void ThePreviewValidator_RequiresPlainValuesAndRanksInRange()
    {
        var validator = new PreviewContractTemplateQueryValidator();
        var nested = new Dictionary<string, JsonElement> { ["a"] = JsonSerializer.SerializeToElement(new[] { 1 }) };
        var plain = new Dictionary<string, JsonElement> { ["a"] = JsonSerializer.SerializeToElement("x") };

        Assert.True(validator.Validate(new PreviewContractTemplateQuery(Guid.NewGuid(), null, null, null)).IsValid);
        Assert.True(validator.Validate(new PreviewContractTemplateQuery(Guid.NewGuid(), plain, null, new Dictionary<Guid, int> { [Guid.NewGuid()] = 50 })).IsValid);
        Assert.False(validator.Validate(new PreviewContractTemplateQuery(Guid.NewGuid(), nested, null, null)).IsValid);
        Assert.False(validator.Validate(new PreviewContractTemplateQuery(Guid.NewGuid(), null, null, new Dictionary<Guid, int> { [Guid.NewGuid()] = 0 })).IsValid);
        Assert.False(validator.Validate(new PreviewContractTemplateQuery(Guid.NewGuid(), null, null, new Dictionary<Guid, int> { [Guid.NewGuid()] = 51 })).IsValid);
    }

    private static SaveContractTemplateCommand Valid() => new(null)
    {
        Name = new Optional<string?>("Template"),
        Clauses = new Optional<IReadOnlyList<ContractTemplateClauseInput>?>([new(Guid.NewGuid(), null)]),
    };

    private static SaveContractTemplateCommand WithVariables(SaveContractTemplateCommand command, params ContractTemplateVariableInput[] variables) =>
        command with { Variables = new Optional<IReadOnlyList<ContractTemplateVariableInput>?>(variables) };

    private static string[] Fields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static void Discard(Task task) => GC.KeepAlive(task);

    private ContractTemplateBook Book() => new(_templates, _entries, _clauses);

    private SaveContractTemplateCommandHandler SaveHandler() => new(Book(), _templates, _entries, _clauses, _unitOfWork.Object);

    private PreviewContractTemplateQueryHandler PreviewHandler() =>
        new(Book(), new ContractTemplateAssembler(_entries, _clauses, _versions, _fallbacks));

    private ContractClause AddClause(string code, bool approved = false, string body = "Text")
    {
        var clause = new ContractClause(code, code, null);
        clause.AdvanceTo(1);
        if (approved)
        {
            clause.MoveTo(ContractClauseStatuses.Approved);
        }

        _clauses.Items.Add(clause);
        _versions.Items.Add(new ContractClauseVersion(clause.Id, 1, body, null));
        return clause;
    }

    private ContractTemplate AddTemplate(string name, string? kind, params ContractClause[] clauses)
    {
        var template = new ContractTemplate(name, kind, ContractTemplateStatuses.Draft, null);
        _templates.Items.Add(template);
        var position = 1;
        foreach (var clause in clauses)
        {
            _entries.Items.Add(new ContractTemplateClause(template.Id, clause.Id, position++, isOptional: false));
        }

        return template;
    }
}
