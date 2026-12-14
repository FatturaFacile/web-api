// <copyright file="ContractVersionHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Versions;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ContractAuthoring;

public sealed class ContractVersionHandlerTests
{
    private static readonly Guid User = Guid.NewGuid();
    private readonly InMemoryRepository<ContractClause> _clauses = new();
    private readonly InMemoryRepository<ContractClauseVersion> _clauseVersions = new();
    private readonly InMemoryRepository<ContractClauseFallback> _fallbacks = new();
    private readonly InMemoryRepository<ContractTemplate> _templates = new();
    private readonly InMemoryRepository<ContractTemplateClause> _templateClauses = new();
    private readonly InMemoryRepository<ContractDocumentVersion> _versions = new();
    private readonly InMemoryRepository<ContractNegotiationRound> _rounds = new();
    private readonly InMemoryRepository<SupplierContract> _supplierContracts = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IServiceContractLookup> _serviceContracts = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public ContractVersionHandlerTests()
    {
        _ = _user.SetupGet(u => u.UserId).Returns(User);
    }

    [Fact]
    public async Task Create_NumbersTheVersions_AndHashesTheText()
    {
        var contract = AddSupplierContract();
        var handler = CreateHandler();

        var first = await handler.Handle(new CreateContractVersionCommand(ContractKinds.Supplier, contract.Id, "Line", null, "draft note"), CancellationToken.None);
        var second = await handler.Handle(new CreateContractVersionCommand(ContractKinds.Supplier, contract.Id, "Other", ContractDocumentVersion.CounterpartySource, null), CancellationToken.None);

        Assert.Equal((1, "edit", "draft note", (Guid?)User), (first.VersionNo, first.Source, first.Notes, first.AuthorId));
        Assert.Equal((64, ContractDocumentVersion.CounterpartySource, 2), (first.BodyHash.Length, second.Source, second.VersionNo));
        Assert.Equal(ContractVersionBook.HashOf("Line"), first.BodyHash);
        Assert.NotEqual(first.BodyHash, second.BodyHash);
        Assert.Equal(2, _versions.Added.Count);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Create_JoinsTheOpenRound()
    {
        var contract = AddSupplierContract();
        var open = new ContractNegotiationRound(ContractKinds.Supplier, contract.Id, 1, null, null);
        var closed = new ContractNegotiationRound(ContractKinds.Supplier, contract.Id, 2, null, null);
        closed.Close(ContractRoundOutcomes.Agreed, null, DateTime.UtcNow);
        _rounds.Items.Add(closed);
        _rounds.Items.Add(open);

        var version = await CreateHandler().Handle(new CreateContractVersionCommand(ContractKinds.Supplier, contract.Id, "Text", null, null), CancellationToken.None);

        Assert.Equal((Guid?)open.Id, version.RoundId);
    }

    [Fact]
    public async Task Create_WithoutAnOpenRound_HasNoRound()
    {
        var contract = AddSupplierContract();

        var version = await CreateHandler().Handle(new CreateContractVersionCommand(ContractKinds.Supplier, contract.Id, "Text", null, null), CancellationToken.None);

        Assert.Null(version.RoundId);
    }

    [Fact]
    public async Task Create_NeedsAnExistingContract()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new CreateContractVersionCommand(ContractKinds.Customer, Guid.NewGuid(), "Text", null, null), CancellationToken.None));

        Assert.Equal("clm_contract_not_found", error.Code);
        Assert.Empty(_versions.Added);
    }

    [Fact]
    public void TheVersionValidator_LimitsTheTextTheSourceAndTheNotes()
    {
        var validator = new CreateContractVersionCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new CreateContractVersionCommand("supplier", id, "Text", null, null)).IsValid);
        Assert.True(validator.Validate(new CreateContractVersionCommand("supplier", id, "Text", "edit", new string('n', 500))).IsValid);
        Assert.True(validator.Validate(new CreateContractVersionCommand("supplier", id, "Text", "counterparty", null)).IsValid);
        Assert.False(validator.Validate(new CreateContractVersionCommand("supplier", id, null, null, null)).IsValid);
        Assert.False(validator.Validate(new CreateContractVersionCommand("supplier", id, new string('t', 500001), null, null)).IsValid);
        Assert.False(validator.Validate(new CreateContractVersionCommand("supplier", id, "Text", "template", null)).IsValid);
        Assert.False(validator.Validate(new CreateContractVersionCommand("supplier", id, "Text", null, new string('n', 501))).IsValid);
    }

    [Fact]
    public async Task FromTemplate_AssemblesTheApprovedClausesInOrder_WithTheVariables()
    {
        var contract = AddSupplierContract();
        var template = AddTemplate(/*lang=json,strict*/ """[{"key":"party","required":true},{"key":"city","default":"Lugano"}]""");
        AddEntry(template, AddClause("B", "Second", "Signed in {{ city }}."), 2, optional: false);
        AddEntry(template, AddClause("A", "First", "Between {{party}} and us."), 1, optional: false);

        var version = await FromTemplateHandler().Handle(
            new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, template.Id, Variables(("party", "ACME")), null, null),
            CancellationToken.None);

        Assert.Equal("First\nBetween ACME and us.\n\nSecond\nSigned in Lugano.", version.Body);
        Assert.Equal(("template", (Guid?)template.Id), (version.Source, version.TemplateId));
        Assert.Equal(/*lang=json,strict*/ """{"party":"ACME"}""", _versions.Added.Single().Variables);
    }

    [Fact]
    public async Task FromTemplate_KeepsAnOptionalClauseOnlyWhenAskedFor()
    {
        var contract = AddSupplierContract();
        var template = AddTemplate(null);
        AddEntry(template, AddClause("A", "Always", "Body A"), 1, optional: false);
        var optional = AddEntry(template, AddClause("B", "Maybe", "Body B"), 2, optional: true);

        var without = await FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, template.Id, null, null, null), CancellationToken.None);
        var with = await FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, template.Id, null, [optional.Id], null), CancellationToken.None);

        Assert.Equal("Always\nBody A", without.Body);
        Assert.Equal("Always\nBody A\n\nMaybe\nBody B", with.Body);
    }

    [Fact]
    public async Task FromTemplate_UsesTheChosenFallbackWording()
    {
        var contract = AddSupplierContract();
        var template = AddTemplate(null);
        var clause = AddClause("A", "Liability", "Strict wording");
        _ = AddEntry(template, clause, 1, optional: false);
        _fallbacks.Items.Add(new ContractClauseFallback(clause.Id, 2, "Soft", "Softer wording", requiresApproval: false));

        var version = await FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, template.Id, null, null, new Dictionary<Guid, int> { [clause.Id] = 2 }), CancellationToken.None);
        var missing = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, template.Id, null, null, new Dictionary<Guid, int> { [clause.Id] = 3 }), CancellationToken.None));

        Assert.Equal("Liability\nSofter wording", version.Body);
        Assert.Equal(ContractAuthoringErrors.NoFallbackRankCode, missing.Code);
    }

    [Fact]
    public async Task FromTemplate_RefusesATemplateThatCannotBeAssembled()
    {
        var contract = AddSupplierContract();
        var inactive = AddTemplate(null, ContractTemplateStatuses.Draft);
        var customerOnly = AddTemplate(null, ContractTemplateStatuses.Active, ContractKinds.Customer);
        var unapproved = AddTemplate(null);
        _ = AddEntry(unapproved, AddClause("U", "Draft clause", "Body", ContractClauseStatuses.Draft), 1, optional: false);
        var orphan = AddTemplate(null);
        _templateClauses.Items.Add(new ContractTemplateClause(orphan.Id, Guid.NewGuid(), 1, isOptional: false));

        Assert.Equal(ContractAuthoringErrors.TemplateInactiveCode, (await Fails(inactive)).Code);
        Assert.Equal(ContractAuthoringErrors.TemplateWrongKindCode, (await Fails(customerOnly)).Code);
        Assert.Equal(ContractAuthoringErrors.TemplateClauseNotApprovedCode, (await Fails(unapproved)).Code);
        Assert.Equal(ContractAuthoringErrors.TemplateClauseNotApprovedCode, (await Fails(orphan)).Code);
        Assert.Empty(_versions.Added);

        async Task<BusinessRuleViolationException> Fails(ContractTemplate template) =>
            await Assert.ThrowsAsync<BusinessRuleViolationException>(() => FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, template.Id, null, null, null), CancellationToken.None));
    }

    [Fact]
    public async Task FromTemplate_RejectsMissingVariablesAndLeftoverPlaceholders()
    {
        var contract = AddSupplierContract();
        var needs = AddTemplate(/*lang=json,strict*/ """[{"key":"party","required":true},{"key":"optional","required":false},{"key":"ignored"},"junk",{"label":"no key"},{"key":5}]""");
        AddEntry(needs, AddClause("A", "Parties", "Between {{party}}."), 1, optional: false);
        var leftover = AddTemplate("[]");
        AddEntry(leftover, AddClause("B", "Extra", "Hello {{ who }} and {{who}}."), 1, optional: false);

        var missing = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, needs.Id, Variables(("party", string.Empty)), null, null), CancellationToken.None));
        var undeclared = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, leftover.Id, null, null, null), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.TemplateMissingVariablesCode, missing.Code);
        Assert.Equal("party", missing.Parameters["names"]);
        Assert.Equal(ContractAuthoringErrors.TemplateUndeclaredPlaceholdersCode, undeclared.Code);
        Assert.Equal("who", undeclared.Parameters["names"]);
    }

    [Fact]
    public async Task FromTemplate_ConvertsNumbersAndBooleansToText_AndIgnoresNonObjectVariables()
    {
        var contract = AddSupplierContract();
        var template = AddTemplate(/*lang=json,strict*/ """{"not":"a list"}""");
        AddEntry(template, AddClause("A", "Plain", "No placeholder."), 1, optional: false);
        const string Declared = /*lang=json,strict*/ """[{"key":"amount","default":12.5},{"key":"flag","default":true},{"key":"count"},{"key":"yes"},{"key":"no"},{"key":"nothing"},{"key":"off","default":false},{"key":"obj","default":{"a":1}}]""";
        var typed = AddTemplate(Declared);
        AddEntry(typed, AddClause("T", "Typed", "{{amount}}|{{flag}}|{{count}}|{{yes}}"), 1, optional: false);
        var empty = AddTemplate(Declared);
        AddEntry(empty, AddClause("E", "Empty", "{{no}}|{{nothing}}|{{off}}|{{obj}}"), 1, optional: false);

        var plain = await FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, template.Id, null, null, null), CancellationToken.None);
        var converted = await FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, typed.Id, Variables(("count", 3), ("yes", true)), null, null), CancellationToken.None);
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => FromTemplateHandler().Handle(
            new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, empty.Id, Variables(("no", false), ("nothing", null)), null, null),
            CancellationToken.None));

        Assert.Equal("Plain\nNo placeholder.", plain.Body);
        Assert.Equal("Typed\n12.5|1|3|1", converted.Body);
        Assert.Equal(ContractAuthoringErrors.TemplateUndeclaredPlaceholdersCode, error.Code);
        Assert.Equal("no, nothing, off, obj", error.Parameters["names"]);
    }

    [Fact]
    public async Task FromTemplate_NeedsTheContractAndTheTemplate()
    {
        var contract = AddSupplierContract();

        var noContract = await Assert.ThrowsAsync<EntityNotFoundException>(() => FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, Guid.NewGuid(), Guid.NewGuid(), null, null, null), CancellationToken.None));
        var noTemplate = await Assert.ThrowsAsync<EntityNotFoundException>(() => FromTemplateHandler().Handle(new CreateContractVersionFromTemplateCommand(ContractKinds.Supplier, contract.Id, Guid.NewGuid(), null, null, null), CancellationToken.None));

        Assert.Equal("clm_contract_not_found", noContract.Code);
        Assert.Equal(ContractAuthoringErrors.TemplateNotFoundCode, noTemplate.Code);
    }

    [Fact]
    public async Task TheTemplateValidator_ChecksTheTemplateTheVariablesAndTheRanks()
    {
        var template = AddTemplate(null);
        var validator = new CreateContractVersionFromTemplateCommandValidator(_templates);
        var id = Guid.NewGuid();

        Assert.True((await validator.ValidateAsync(new CreateContractVersionFromTemplateCommand("supplier", id, template.Id, null, null, null))).IsValid);
        Assert.True((await validator.ValidateAsync(new CreateContractVersionFromTemplateCommand("supplier", id, template.Id, Variables(("a", "b"), ("n", 1), ("t", true), ("z", null)), null, new Dictionary<Guid, int> { [Guid.NewGuid()] = 50 }))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreateContractVersionFromTemplateCommand("supplier", id, null, null, null, null))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreateContractVersionFromTemplateCommand("supplier", id, Guid.NewGuid(), null, null, null))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreateContractVersionFromTemplateCommand("supplier", id, template.Id, new Dictionary<string, JsonElement> { ["a"] = JsonSerializer.SerializeToElement(new[] { 1 }) }, null, null))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreateContractVersionFromTemplateCommand("supplier", id, template.Id, null, null, new Dictionary<Guid, int> { [Guid.NewGuid()] = 0 }))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreateContractVersionFromTemplateCommand("supplier", id, template.Id, null, null, new Dictionary<Guid, int> { [Guid.NewGuid()] = 51 }))).IsValid);
    }

    [Fact]
    public async Task Compare_ReturnsTheLineDifferenceOfTwoVersions()
    {
        var contract = AddSupplierContract();
        AddVersion(contract.Id, 1, "a\nb");
        AddVersion(contract.Id, 2, "a\nc\nd");

        var diff = await CompareHandler().Handle(new CompareContractVersionsQuery(ContractKinds.Supplier, contract.Id, 1, 2), CancellationToken.None);

        Assert.Equal((1, 2, 2, 1), (diff.From, diff.To, diff.Added, diff.Removed));
        Assert.Equal(["equal:a", "removed:b", "added:c", "added:d"], diff.Lines.Select(l => l.Type + ":" + l.Text));
    }

    [Fact]
    public async Task Compare_NeedsTheContractAndBothVersions()
    {
        var contract = AddSupplierContract();
        AddVersion(contract.Id, 1, "a");
        var other = AddSupplierContract("OTHER");
        AddVersion(other.Id, 2, "b");

        var noContract = await Assert.ThrowsAsync<EntityNotFoundException>(() => CompareHandler().Handle(new CompareContractVersionsQuery(ContractKinds.Supplier, Guid.NewGuid(), 1, 2), CancellationToken.None));
        var noNewer = await Assert.ThrowsAsync<EntityNotFoundException>(() => CompareHandler().Handle(new CompareContractVersionsQuery(ContractKinds.Supplier, contract.Id, 1, 2), CancellationToken.None));
        var noOlder = await Assert.ThrowsAsync<EntityNotFoundException>(() => CompareHandler().Handle(new CompareContractVersionsQuery(ContractKinds.Supplier, contract.Id, 9, 1), CancellationToken.None));

        Assert.Equal("clm_contract_not_found", noContract.Code);
        Assert.Equal(ContractAuthoringErrors.VersionNotFoundCode, noNewer.Code);
        Assert.Equal(ContractAuthoringErrors.VersionNotFoundCode, noOlder.Code);
    }

    [Fact]
    public void TheCompareValidator_NeedsBothNumbersFromOne()
    {
        var validator = new CompareContractVersionsQueryValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new CompareContractVersionsQuery("supplier", id, 1, 2)).IsValid);
        Assert.False(validator.Validate(new CompareContractVersionsQuery("supplier", id, null, 2)).IsValid);
        Assert.False(validator.Validate(new CompareContractVersionsQuery("supplier", id, 1, null)).IsValid);
        Assert.False(validator.Validate(new CompareContractVersionsQuery("supplier", id, 0, 2)).IsValid);
        Assert.False(validator.Validate(new CompareContractVersionsQuery("supplier", id, 1, -3)).IsValid);
    }

    [Fact]
    public async Task Get_ReturnsTheVersionWithItsBody_OrNotFound()
    {
        var contract = AddSupplierContract();
        var version = AddVersion(contract.Id, 1, "Full text");
        var handler = new GetContractVersionQueryHandler(_versions);

        var found = await handler.Handle(new GetContractVersionQuery(version.Id), CancellationToken.None);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetContractVersionQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(("Full text", 1, null), (found.Body, found.VersionNo, found.OpenComments));
        Assert.Equal(ContractAuthoringErrors.VersionNotFoundCode, missing.Code);
    }

    private static Dictionary<string, JsonElement> Variables(params (string Key, object? Value)[] values) =>
        values.ToDictionary(v => v.Key, v => JsonSerializer.SerializeToElement(v.Value), StringComparer.Ordinal);

    private ContractAuthoringCatalogue Catalogue() =>
        new(_clauses, _clauseVersions, _fallbacks, _supplierContracts, _serviceContracts.Object);

    private ContractVersionBook Book() => new(Catalogue(), _versions, _rounds, _user.Object);

    private CreateContractVersionCommandHandler CreateHandler() => new(Book(), _unitOfWork.Object);

    private CreateContractVersionFromTemplateCommandHandler FromTemplateHandler() =>
        new(Catalogue(), _templates, new ContractTemplateAssembler(_templateClauses, _clauses, _clauseVersions, _fallbacks), Book(), _unitOfWork.Object);

    private CompareContractVersionsQueryHandler CompareHandler() => new(Catalogue(), _versions);

    private SupplierContract AddSupplierContract(string number = "C-1")
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var contract = new SupplierContract(Guid.NewGuid(), number, "Master agreement", SupplierContractTypes.Framework, today, today.AddDays(100));
        _supplierContracts.Items.Add(contract);
        return contract;
    }

    private ContractTemplate AddTemplate(string? variables, string status = ContractTemplateStatuses.Active, string? kind = null)
    {
        var template = new ContractTemplate("Template", kind, status, variables);
        _templates.Items.Add(template);
        return template;
    }

    private ContractClause AddClause(string code, string title, string body, string status = ContractClauseStatuses.Approved)
    {
        var clause = new ContractClause(code, title, null);
        clause.AdvanceTo(1);
        clause.MoveTo(status);
        _clauses.Items.Add(clause);
        _clauseVersions.Items.Add(new ContractClauseVersion(clause.Id, 1, body, null));
        return clause;
    }

    private ContractTemplateClause AddEntry(ContractTemplate template, ContractClause clause, int position, bool optional)
    {
        var entry = new ContractTemplateClause(template.Id, clause.Id, position, optional);
        _templateClauses.Items.Add(entry);
        return entry;
    }

    private ContractDocumentVersion AddVersion(Guid contractId, int number, string body)
    {
        var version = new ContractDocumentVersion(ContractKinds.Supplier, contractId, number, body, ContractDocumentVersion.EditSource, ContractVersionBook.HashOf(body));
        _versions.Items.Add(version);
        return version;
    }
}
