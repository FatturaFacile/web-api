// <copyright file="ContractSignatureActionHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Signatures;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ContractAuthoring;

public sealed class ContractSignatureActionHandlerTests
{
    private static readonly Guid User = Guid.NewGuid();
    private static readonly DateOnly Today = new(2027, 6, 1);
    private static readonly DateTime Now = new(2027, 6, 1, 10, 30, 0, DateTimeKind.Unspecified);
    private readonly InMemoryRepository<ContractSignatureRequest> _requests = new();
    private readonly InMemoryRepository<ContractSigner> _signers = new();
    private readonly InMemoryRepository<ContractSignatureEvent> _events = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public ContractSignatureActionHandlerTests()
    {
        _ = _user.SetupGet(u => u.UserId).Returns(User);
        _ = _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Today);
        _ = _calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Now);
    }

    [Fact]
    public async Task Send_IssuesATokenForEverySigner_StoresOnlyTheirHash_AndRecordsTheSending()
    {
        var request = AddRequest(out var ada, out var bob);

        var result = await SendHandler().Handle(new SendContractSignatureRequestCommand(request.Id), CancellationToken.None);

        Assert.Equal(("sent", "internal-" + request.Id.ToString("D"), (DateTime?)Now), (result.Request.Status, result.Request.ProviderReference, result.Request.SentAt));
        Assert.Equal(2, result.SigningTokens.Count);
        var adaToken = result.SigningTokens[ada.Id.ToString("D")];
        Assert.Equal(ContractSigningTokens.TokenLength, adaToken.Length);
        Assert.Equal((ContractSigner.NotifiedStatus, ContractSigningTokens.Hash(adaToken)), (ada.Status, ada.TokenHash));
        Assert.NotEqual(adaToken, ada.TokenHash);
        Assert.NotEqual(adaToken, result.SigningTokens[bob.Id.ToString("D")]);
        var entry = Assert.Single(_events.Added);
        Assert.Equal(("sent", (Guid?)User, /*lang=json,strict*/ "{\"provider\":\"internal\"}"), (entry.Event, entry.ActorId, entry.Metadata));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Send_RefusesARequestThatIsNotADraft_OrOneWithAnUnknownProvider_OrAMissingOne()
    {
        var sent = AddRequest(out _, out _);
        sent.MarkSent("ref", Now);
        var foreign = AddRequest(out _, out _, provider: "docusign");

        var notDraft = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SendHandler().Handle(new SendContractSignatureRequestCommand(sent.Id), CancellationToken.None));
        var unknownProvider = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SendHandler().Handle(new SendContractSignatureRequestCommand(foreign.Id), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => SendHandler().Handle(new SendContractSignatureRequestCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => SendHandler().Handle(null!, CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.SignatureOnlyDraftSendCode, notDraft.Code);
        Assert.Equal(ContractAuthoringErrors.SignatureProviderUnknownCode, unknownProvider.Code);
        Assert.Equal(ContractAuthoringErrors.SignatureRequestNotFoundCode, missing.Code);
        Assert.Empty(_events.Added);
    }

    [Fact]
    public async Task Sign_InOrder_CompletesTheRequestWithTheLastSignature()
    {
        var request = AddRequest(out var ada, out var bob);
        var tokens = (await SendHandler().Handle(new SendContractSignatureRequestCommand(request.Id), CancellationToken.None)).SigningTokens;
        _events.Added.Clear();

        var first = await SignHandler().Handle(new SignContractSignatureRequestCommand(request.Id, tokens[ada.Id.ToString("D")], "203.0.113.9"), CancellationToken.None);
        var second = await SignHandler().Handle(new SignContractSignatureRequestCommand(request.Id, tokens[bob.Id.ToString("D")], null), CancellationToken.None);

        Assert.Equal("sent", first.Status);
        Assert.Equal("signed", first.Signers[0].Status);
        Assert.Equal(Now, first.Signers[0].SignedAt);
        Assert.Equal(ContractSigningTokens.SignatureHash(request.DocumentHash, ada.Id, Now), first.Signers[0].SignatureHash);
        Assert.Equal(("completed", (DateTime?)Now), (second.Status, second.CompletedAt));
        Assert.Equal(new[] { "signed", "signed", "completed" }, _events.Added.Select(e => e.Event).ToArray());
        Assert.Equal("{\"ip\":\"203.0.113.9\",\"document_hash\":\"" + request.DocumentHash + "\"}", _events.Added[0].Metadata);
        Assert.Equal("{\"ip\":null,\"document_hash\":\"" + request.DocumentHash + "\"}", _events.Added[1].Metadata);
    }

    [Fact]
    public async Task Sign_InSequentialOrder_RefusesASignerWhoseTurnHasNotCome()
    {
        var request = AddRequest(out var ada, out var bob);
        var tokens = (await SendHandler().Handle(new SendContractSignatureRequestCommand(request.Id), CancellationToken.None)).SigningTokens;

        var early = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SignHandler().Handle(new SignContractSignatureRequestCommand(request.Id, tokens[bob.Id.ToString("D")], null), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.SignatureSignInOrderCode, early.Code);
        Assert.Equal(ContractSigner.NotifiedStatus, bob.Status);
        Assert.Equal(ContractSigner.NotifiedStatus, ada.Status);
    }

    [Fact]
    public async Task Sign_InParallelOrder_AcceptsAnySigner_AndRefusesASignerWhoSignedAlready()
    {
        var request = AddRequest(out var ada, out var bob, ContractSignatureOrderModes.Parallel);
        var tokens = (await SendHandler().Handle(new SendContractSignatureRequestCommand(request.Id), CancellationToken.None)).SigningTokens;

        var viaBob = await SignHandler().Handle(new SignContractSignatureRequestCommand(request.Id, tokens[bob.Id.ToString("D")], null), CancellationToken.None);
        var again = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SignHandler().Handle(new SignContractSignatureRequestCommand(request.Id, tokens[bob.Id.ToString("D")], null), CancellationToken.None));

        Assert.Equal("sent", viaBob.Status);
        Assert.Equal(new[] { "notified", "signed" }, viaBob.Signers.Select(s => s.Status).ToArray());
        Assert.Equal(ContractAuthoringErrors.SignatureAlreadySignedCode, again.Code);
        Assert.Equal(ContractSigner.NotifiedStatus, ada.Status);
    }

    [Fact]
    public async Task Sign_RefusesAWrongToken_AnUnsentRequest_AndAMissingOne()
    {
        var draft = AddRequest(out _, out _);
        var sent = AddRequest(out _, out _);
        _ = await SendHandler().Handle(new SendContractSignatureRequestCommand(sent.Id), CancellationToken.None);

        var notOpen = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SignHandler().Handle(new SignContractSignatureRequestCommand(draft.Id, "token", null), CancellationToken.None));
        var wrong = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SignHandler().Handle(new SignContractSignatureRequestCommand(sent.Id, "token", null), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => SignHandler().Handle(new SignContractSignatureRequestCommand(Guid.NewGuid(), "token", null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => SignHandler().Handle(null!, CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.SignatureNotOpenCode, notOpen.Code);
        Assert.Equal(ContractAuthoringErrors.SignatureTokenInvalidCode, wrong.Code);
        Assert.Equal(ContractAuthoringErrors.SignatureRequestNotFoundCode, missing.Code);
    }

    [Fact]
    public async Task Sign_AndDecline_StoreARequestPastItsExpiryDayAsExpired_AndRefuse()
    {
        var request = AddRequest(out var ada, out _, expiresOn: Today.AddDays(-1));
        var tokens = (await SendHandler().Handle(new SendContractSignatureRequestCommand(request.Id), CancellationToken.None)).SigningTokens;
        _events.Added.Clear();
        _unitOfWork.Invocations.Clear();

        var expired = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SignHandler().Handle(new SignContractSignatureRequestCommand(request.Id, tokens[ada.Id.ToString("D")], null), CancellationToken.None));
        var afterwards = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => DeclineHandler().Handle(new DeclineContractSignatureRequestCommand(request.Id, tokens[ada.Id.ToString("D")], "late"), CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.SignatureExpiredCode, expired.Code);
        Assert.Equal(ContractAuthoringErrors.SignatureNotOpenCode, afterwards.Code);
        Assert.Equal(ContractSignatureStatuses.Expired, request.Status);
        Assert.Equal(new[] { "expired" }, _events.Added.Select(e => e.Event).ToArray());
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Decline_EndsTheRequest_AndKeepsTheReason()
    {
        var request = AddRequest(out var ada, out _);
        var tokens = (await SendHandler().Handle(new SendContractSignatureRequestCommand(request.Id), CancellationToken.None)).SigningTokens;
        _events.Added.Clear();

        var declined = await DeclineHandler().Handle(new DeclineContractSignatureRequestCommand(request.Id, tokens[ada.Id.ToString("D")], "Terms are not acceptable"), CancellationToken.None);

        Assert.Equal("declined", declined.Status);
        Assert.Equal(("declined", "Terms are not acceptable"), (declined.Signers[0].Status, declined.Signers[0].DeclineReason));
        var entry = Assert.Single(_events.Added);
        Assert.Equal(("declined", (Guid?)ada.Id, /*lang=json,strict*/ "{\"reason\":\"Terms are not acceptable\"}"), (entry.Event, entry.SignerId, entry.Metadata));
    }

    [Fact]
    public async Task Decline_RefusesAWrongToken_ASignerWhoSigned_AnUnsentRequest_AndAMissingOne()
    {
        var draft = AddRequest(out _, out _);
        var request = AddRequest(out var ada, out _, ContractSignatureOrderModes.Parallel);
        var tokens = (await SendHandler().Handle(new SendContractSignatureRequestCommand(request.Id), CancellationToken.None)).SigningTokens;
        _ = await SignHandler().Handle(new SignContractSignatureRequestCommand(request.Id, tokens[ada.Id.ToString("D")], null), CancellationToken.None);

        var notOpen = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => DeclineHandler().Handle(new DeclineContractSignatureRequestCommand(draft.Id, "t", "r"), CancellationToken.None));
        var wrong = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => DeclineHandler().Handle(new DeclineContractSignatureRequestCommand(request.Id, "t", "r"), CancellationToken.None));
        var signed = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => DeclineHandler().Handle(new DeclineContractSignatureRequestCommand(request.Id, tokens[ada.Id.ToString("D")], "r"), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => DeclineHandler().Handle(new DeclineContractSignatureRequestCommand(Guid.NewGuid(), "t", "r"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => DeclineHandler().Handle(null!, CancellationToken.None));

        Assert.Equal(ContractAuthoringErrors.SignatureNotOpenCode, notOpen.Code);
        Assert.Equal(ContractAuthoringErrors.SignatureTokenInvalidCode, wrong.Code);
        Assert.Equal(ContractAuthoringErrors.SignatureAlreadySignedCode, signed.Code);
        Assert.Equal(ContractAuthoringErrors.SignatureRequestNotFoundCode, missing.Code);
    }

    [Fact]
    public async Task Cancel_ClosesADraftOrASentRequest_ButNotAClosedOne()
    {
        var draft = AddRequest(out _, out _);
        var sent = AddRequest(out _, out _);
        _ = await SendHandler().Handle(new SendContractSignatureRequestCommand(sent.Id), CancellationToken.None);
        var done = AddRequest(out _, out _);
        done.MarkSent("ref", Now);
        done.Complete(Now);
        _events.Added.Clear();

        var first = await CancelHandler().Handle(new CancelContractSignatureRequestCommand(draft.Id), CancellationToken.None);
        var second = await CancelHandler().Handle(new CancelContractSignatureRequestCommand(sent.Id), CancellationToken.None);
        var closed = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CancelHandler().Handle(new CancelContractSignatureRequestCommand(done.Id), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => CancelHandler().Handle(new CancelContractSignatureRequestCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => CancelHandler().Handle(null!, CancellationToken.None));

        Assert.Equal(("cancelled", "cancelled"), (first.Status, second.Status));
        Assert.Equal(new[] { "cancelled", "cancelled" }, _events.Added.Select(e => e.Event).ToArray());
        Assert.Equal(ContractAuthoringErrors.SignatureOnlyOpenCancelCode, closed.Code);
        Assert.Equal(ContractAuthoringErrors.SignatureRequestNotFoundCode, missing.Code);
    }

    [Fact]
    public void Tokens_AreRandom_HashedAsSha256_AndComparedByHash()
    {
        var token = ContractSigningTokens.NewToken();
        var hash = ContractSigningTokens.Hash(token);

        Assert.Equal(ContractSigningTokens.TokenLength, token.Length);
        Assert.NotEqual(token, ContractSigningTokens.NewToken());
        Assert.Equal(64, hash.Length);
        Assert.Equal(hash, ContractSigningTokens.Hash(token));
        Assert.True(ContractSigningTokens.Matches(token, hash));
        Assert.False(ContractSigningTokens.Matches("other", hash));
        Assert.False(ContractSigningTokens.Matches(token, null));
        _ = Assert.Throws<ArgumentNullException>(() => ContractSigningTokens.Hash(null!));
        Assert.Equal(64, ContractSigningTokens.SignatureHash("abc", Guid.NewGuid(), Now).Length);
    }

    [Fact]
    public void TheValidators_RequireAToken_AndAReasonOfALimitedSize()
    {
        var sign = new SignContractSignatureRequestCommandValidator();
        var decline = new DeclineContractSignatureRequestCommandValidator();

        Assert.False(sign.Validate(new SignContractSignatureRequestCommand(Guid.NewGuid(), null, null)).IsValid);
        Assert.False(sign.Validate(new SignContractSignatureRequestCommand(Guid.NewGuid(), new string('t', 201), null)).IsValid);
        Assert.True(sign.Validate(new SignContractSignatureRequestCommand(Guid.NewGuid(), new string('t', 200), null)).IsValid);
        Assert.False(decline.Validate(new DeclineContractSignatureRequestCommand(Guid.NewGuid(), "t", null)).IsValid);
        Assert.False(decline.Validate(new DeclineContractSignatureRequestCommand(Guid.NewGuid(), null, "r")).IsValid);
        Assert.False(decline.Validate(new DeclineContractSignatureRequestCommand(Guid.NewGuid(), "t", new string('r', 501))).IsValid);
        Assert.True(decline.Validate(new DeclineContractSignatureRequestCommand(Guid.NewGuid(), "t", new string('r', 500))).IsValid);
    }

    [Fact]
    public async Task TheWorkflow_OrdersSigners_AndGuardsItsArguments()
    {
        var request = AddRequest(out var ada, out var bob);
        var workflow = Workflow();

        var people = await workflow.SignersAsync(request, CancellationToken.None);

        Assert.Equal([ada.Id, bob.Id], [.. people.Select(s => s.Id)]);
        _ = Assert.Throws<ArgumentNullException>(() => Discard(workflow.SignersAsync(null!, CancellationToken.None)));
        _ = Assert.Throws<ArgumentNullException>(() => Discard(workflow.ExpireIfDueAsync(null!, CancellationToken.None)));
        _ = Assert.Throws<ArgumentNullException>(() => Discard(workflow.RecordAsync(null!, null, "sent", null, CancellationToken.None)));
        _ = Assert.Throws<ArgumentNullException>(() => ContractSignatureWorkflow.SignerOf(null!, "t"));
        _ = Assert.Throws<ArgumentNullException>(() => ContractSignatureWorkflow.SignerOf(people, null!));
    }

    [Fact]
    public async Task AnEmptyAuditDetail_IsStoredAsNothing()
    {
        var request = AddRequest(out _, out _);

        await Workflow().RecordAsync(request, null, "created", new Dictionary<string, string?>(), CancellationToken.None);

        Assert.Null(Assert.Single(_events.Added).Metadata);
    }

    private static void Discard(Task task) => GC.KeepAlive(task);

    private ContractSignatureWorkflow Workflow() =>
        new(_requests, _signers, _events, _user.Object, _calendar.Object, _unitOfWork.Object);

    private SendContractSignatureRequestCommandHandler SendHandler() => new(Workflow(), _requests, _signers, _unitOfWork.Object);

    private SignContractSignatureRequestCommandHandler SignHandler() => new(Workflow(), _requests, _signers, _unitOfWork.Object);

    private DeclineContractSignatureRequestCommandHandler DeclineHandler() => new(Workflow(), _requests, _signers, _unitOfWork.Object);

    private CancelContractSignatureRequestCommandHandler CancelHandler() => new(Workflow(), _requests, _unitOfWork.Object);

    private ContractSignatureRequest AddRequest(out ContractSigner ada, out ContractSigner bob, string order = ContractSignatureOrderModes.Sequential, string provider = "internal", DateOnly? expiresOn = null)
    {
        var request = new ContractSignatureRequest(ContractKinds.Supplier, Guid.NewGuid(), Guid.NewGuid(), provider, order, new string('d', 64), expiresOn);
        _requests.Items.Add(request);
        ada = new ContractSigner(request.Id, "Ada", "ada@example.test", 1);
        bob = new ContractSigner(request.Id, "Bob", "bob@example.test", 2);
        _signers.Items.Add(bob);
        _signers.Items.Add(ada);
        return request;
    }
}
