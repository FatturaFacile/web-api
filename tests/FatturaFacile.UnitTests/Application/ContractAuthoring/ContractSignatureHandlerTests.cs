// <copyright file="ContractSignatureHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Signatures;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ContractAuthoring;

public sealed class ContractSignatureHandlerTests
{
    private static readonly Guid User = Guid.NewGuid();
    private static readonly DateOnly Today = new(2027, 6, 1);
    private readonly InMemoryRepository<ContractDocumentVersion> _versions = new();
    private readonly InMemoryRepository<ContractSignatureRequest> _requests = new();
    private readonly InMemoryRepository<ContractSigner> _signers = new();
    private readonly InMemoryRepository<ContractSignatureEvent> _events = new();
    private readonly InMemoryRepository<SupplierContract> _supplierContracts = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly Mock<IServiceContractLookup> _serviceContracts = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public ContractSignatureHandlerTests()
    {
        _ = _user.SetupGet(u => u.UserId).Returns(User);
        _ = _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Today);
    }

    [Fact]
    public async Task Create_PreparesADraftWithTheSignersInOrder_AndRecordsTheCreation()
    {
        var contract = AddSupplierContract();
        var version = AddVersion(contract.Id);

        var created = await CreateHandler().Handle(Command(contract.Id, version.Id, signers: [new("Ada", "ada@example.test"), new("Bob", "bob@example.test")]), CancellationToken.None);

        Assert.Equal(("draft", "internal", "sequential", version.BodyHash), (created.Status, created.Provider, created.OrderMode, created.DocumentHash));
        Assert.Equal("Ada:1,Bob:2", string.Join(',', created.Signers.Select(s => string.Create(CultureInfo.InvariantCulture, $"{s.Name}:{s.Position}"))));
        Assert.All(created.Signers, s => Assert.Equal("pending", s.Status));
        Assert.Null(created.Events);
        var entry = Assert.Single(_events.Added);
        Assert.Equal((created.Id, "created", (Guid?)User, null), (entry.RequestId, entry.Event, entry.ActorId, entry.Metadata));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_KeepsTheGivenOrderAndExpiry()
    {
        var contract = AddSupplierContract();
        var version = AddVersion(contract.Id);
        var expires = Today.AddDays(10);

        var created = await CreateHandler().Handle(Command(contract.Id, version.Id, orderMode: "parallel", expiresOn: expires), CancellationToken.None);

        Assert.Equal(("parallel", (DateOnly?)expires), (created.OrderMode, created.ExpiresOn));
    }

    [Fact]
    public async Task Create_RefusesAVersionOfAnotherContract()
    {
        var contract = AddSupplierContract();
        var other = AddSupplierContract("OTHER");
        var version = AddVersion(other.Id);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CreateHandler().Handle(Command(contract.Id, version.Id), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.SignatureVersionMismatchCode, error.Code);
        Assert.Empty(_requests.Added);
    }

    [Fact]
    public async Task Create_RefusesAVersionWithARunningRequest_ButNotAClosedOne()
    {
        var contract = AddSupplierContract();
        var version = AddVersion(contract.Id);
        var handler = CreateHandler();
        _ = await handler.Handle(Command(contract.Id, version.Id), CancellationToken.None);

        var pending = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(Command(contract.Id, version.Id), CancellationToken.None));
        SetStatus(_requests.Items.Single(), ContractSignatureStatuses.Sent);
        var sent = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(Command(contract.Id, version.Id), CancellationToken.None));
        SetStatus(_requests.Items.Single(), ContractSignatureStatuses.Cancelled);
        var again = await handler.Handle(Command(contract.Id, version.Id), CancellationToken.None);

        Assert.Equal(ContractAuthoringErrors.SignaturePendingExistsCode, pending.Code);
        Assert.Equal(ContractAuthoringErrors.SignaturePendingExistsCode, sent.Code);
        Assert.Equal("draft", again.Status);
    }

    [Fact]
    public async Task Create_RefusesAnUnknownProvider()
    {
        var contract = AddSupplierContract();
        var version = AddVersion(contract.Id);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CreateHandler().Handle(Command(contract.Id, version.Id, provider: "docusign"), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.SignatureProviderUnknownCode, error.Code);
    }

    [Fact]
    public async Task Create_NeedsTheContractAndTheVersion()
    {
        var contract = AddSupplierContract();

        var noContract = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(Command(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None));
        var noVersion = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(Command(contract.Id, Guid.NewGuid()), CancellationToken.None));

        Assert.Equal("clm_contract_not_found", noContract.Code);
        Assert.Equal(ContractAuthoringErrors.VersionNotFoundCode, noVersion.Code);
    }

    [Fact]
    public async Task TheValidator_ChecksTheVersionTheOrderTheExpiryAndTheSigners()
    {
        var contract = AddSupplierContract();
        var version = AddVersion(contract.Id);
        var validator = new CreateContractSignatureRequestCommandValidator(_versions, _calendar.Object);
        var good = Command(contract.Id, version.Id);

        Assert.True((await validator.ValidateAsync(good)).IsValid);
        Assert.True((await validator.ValidateAsync(good with { Provider = "internal", OrderMode = "parallel", ExpiresOn = Today.AddDays(1) })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { DocumentVersionId = null })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { DocumentVersionId = Guid.NewGuid() })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Provider = new string('p', 41) })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { OrderMode = "random" })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { ExpiresOn = Today })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Signers = null })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Signers = [] })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Signers = [.. Enumerable.Range(0, 21).Select(i => new ContractSignerInput(string.Create(CultureInfo.InvariantCulture, $"S{i}"), string.Create(CultureInfo.InvariantCulture, $"s{i}@example.test")))] })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Signers = [new(null, "a@example.test")] })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Signers = [new("A", "not-an-email")] })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Signers = [new("A", null)] })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Signers = [new("A", "a@example.test"), new("B", "A@EXAMPLE.test")] })).IsValid);
    }

    [Fact]
    public async Task List_ReturnsTheRequestsOfTheContractWithTheirSigners_LatestFirst()
    {
        var contract = AddSupplierContract();
        var other = AddSupplierContract("OTHER");
        var version = AddVersion(contract.Id);
        var first = AddRequest(contract.Id, version, "Ada");
        var second = AddRequest(contract.Id, version, "Bob");
        _ = AddRequest(other.Id, AddVersion(other.Id), "Eve");

        var requests = await new ListContractSignatureRequestsQueryHandler(Catalogue(), _requests, _signers).Handle(new ListContractSignatureRequestsQuery(ContractKinds.Supplier, contract.Id), CancellationToken.None);

        Assert.Equal(2, requests.Count);
        Assert.All(requests, r => Assert.Single(r.Signers));
        Assert.All(requests, r => Assert.Null(r.Events));
        Assert.Equal(new[] { first.Id, second.Id }.Order(), requests.Select(r => r.Id).Order());
    }

    [Fact]
    public async Task List_OfAnUnknownContract_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => new ListContractSignatureRequestsQueryHandler(Catalogue(), _requests, _signers).Handle(new ListContractSignatureRequestsQuery(ContractKinds.Supplier, Guid.NewGuid()), CancellationToken.None));

        Assert.Equal("clm_contract_not_found", error.Code);
    }

    [Fact]
    public async Task Get_ReturnsTheRequestWithItsSignersAndTheAuditTrail()
    {
        var contract = AddSupplierContract();
        var request = AddRequest(contract.Id, AddVersion(contract.Id), "Ada");
        _events.Items.Add(new ContractSignatureEvent(request.Id, null, "created", User, null));
        _events.Items.Add(new ContractSignatureEvent(request.Id, null, "sent", null, /*lang=json,strict*/ """{"provider":"internal"}"""));
        _events.Items.Add(new ContractSignatureEvent(Guid.NewGuid(), null, "created", null, null));

        var found = await new GetContractSignatureRequestQueryHandler(_requests, _signers, _events).Handle(new GetContractSignatureRequestQuery(request.Id), CancellationToken.None);

        Assert.Single(found.Signers);
        Assert.Equal(2, found.Events!.Count);
        var sent = found.Events.Single(e => string.Equals(e.Event, "sent", StringComparison.Ordinal));
        Assert.Equal("internal", sent.Metadata!.Value.GetProperty("provider").GetString());
        Assert.Null(found.Events.Single(e => string.Equals(e.Event, "created", StringComparison.Ordinal)).Metadata);
    }

    [Fact]
    public async Task Get_AnUnknownRequest_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetContractSignatureRequestQueryHandler(_requests, _signers, _events).Handle(new GetContractSignatureRequestQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.SignatureRequestNotFoundCode, error.Code);
    }

    [Fact]
    public async Task Providers_ListTheBuiltInOne()
    {
        var names = await new ListContractSignatureProvidersQueryHandler().Handle(new ListContractSignatureProvidersQuery(), CancellationToken.None);

        Assert.Equal(["internal"], names);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new ListContractSignatureProvidersQueryHandler().Handle(null!, CancellationToken.None));
    }

    private static CreateContractSignatureRequestCommand Command(Guid contractId, Guid versionId, string? provider = null, string? orderMode = null, DateOnly? expiresOn = null, List<ContractSignerInput>? signers = null) =>
        new(ContractKinds.Supplier, contractId, versionId, provider, orderMode, expiresOn, signers ?? [new("Ada", "ada@example.test")]);

    private static void SetStatus(ContractSignatureRequest request, string status) =>
        typeof(ContractSignatureRequest).GetField("<Status>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(request, status);

    private ContractAuthoringCatalogue Catalogue() =>
        new(new InMemoryRepository<ContractClause>(), new InMemoryRepository<ContractClauseVersion>(), new InMemoryRepository<ContractClauseFallback>(), _supplierContracts, _serviceContracts.Object);

    private CreateContractSignatureRequestCommandHandler CreateHandler() =>
        new(Catalogue(), _versions, _requests, _signers, _events, _user.Object, _unitOfWork.Object);

    private SupplierContract AddSupplierContract(string number = "C-1")
    {
        var contract = new SupplierContract(Guid.NewGuid(), number, "Master agreement", SupplierContractTypes.Framework, Today, Today.AddDays(100));
        _supplierContracts.Items.Add(contract);
        return contract;
    }

    private ContractDocumentVersion AddVersion(Guid contractId)
    {
        var version = new ContractDocumentVersion(ContractKinds.Supplier, contractId, 1, "Body", ContractDocumentVersion.EditSource, new string('d', 64));
        _versions.Items.Add(version);
        return version;
    }

    private ContractSignatureRequest AddRequest(Guid contractId, ContractDocumentVersion version, string signer)
    {
        var request = new ContractSignatureRequest(ContractKinds.Supplier, contractId, version.Id, "internal", ContractSignatureOrderModes.Sequential, version.BodyHash, null);
        _requests.Items.Add(request);
        _signers.Items.Add(new ContractSigner(request.Id, signer, signer.ToLowerInvariant() + "@example.test", 1));
        return request;
    }

}
