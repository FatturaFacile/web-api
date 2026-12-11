// <copyright file="ContractSigningEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.UnitTests.Domain.ContractAuthoring;

public sealed class ContractSigningEntitiesTests
{
    private static readonly DateTime Moment = new(2027, 6, 1, 9, 0, 0, DateTimeKind.Unspecified);

    [Fact]
    public void ARequest_IsSent_ThenCompleted()
    {
        var request = NewRequest();

        request.MarkSent(" ref-1 ", Moment);
        request.Complete(Moment.AddHours(1));

        Assert.Equal((ContractSignatureStatuses.Completed, "ref-1", (DateTime?)Moment, (DateTime?)Moment.AddHours(1), false), (request.Status, request.ProviderReference, request.SentAt, request.CompletedAt, request.IsOpen));
    }

    [Fact]
    public void ARequest_CanBeDeclinedOrExpired_OnlyWhileSent()
    {
        var declined = NewRequest();
        var expired = NewRequest();
        declined.MarkSent("r", Moment);
        expired.MarkSent("r", Moment);

        declined.Decline();
        expired.Expire();

        Assert.Equal(ContractSignatureStatuses.Declined, declined.Status);
        Assert.Equal(ContractSignatureStatuses.Expired, expired.Status);
        _ = Assert.Throws<InvalidOperationException>(() => NewRequest().Decline());
        _ = Assert.Throws<InvalidOperationException>(() => NewRequest().Expire());
        _ = Assert.Throws<InvalidOperationException>(() => NewRequest().Complete(Moment));
    }

    [Fact]
    public void ARequest_IsSentOnlyFromADraft_AndCancelledOnlyWhileOpen()
    {
        var draft = NewRequest();
        var sent = NewRequest();
        sent.MarkSent("r", Moment);

        Assert.True(draft.IsOpen);
        draft.Cancel();
        sent.Cancel();

        Assert.Equal((ContractSignatureStatuses.Cancelled, ContractSignatureStatuses.Cancelled), (draft.Status, sent.Status));
        _ = Assert.Throws<InvalidOperationException>(sent.Cancel);
        _ = Assert.Throws<InvalidOperationException>(() => sent.MarkSent("r", Moment));
        _ = Assert.Throws<ArgumentException>(() => NewRequest().MarkSent(" ", Moment));
    }

    [Fact]
    public void ASigner_IsNotified_ThenSigns_OrDeclines()
    {
        var signer = new ContractSigner(Guid.NewGuid(), "Ada", "ada@example.test", 1);
        var other = new ContractSigner(Guid.NewGuid(), "Bob", "bob@example.test", 2);

        signer.Notify(new string('a', 64));
        signer.Sign(Moment, new string('b', 64));
        other.Notify(null);
        other.Decline(" Not acceptable ");

        Assert.Equal((ContractSigner.SignedStatus, new string('a', 64), (DateTime?)Moment, new string('b', 64)), (signer.Status, signer.TokenHash, signer.SignedAt, signer.SignatureHash));
        Assert.Equal((ContractSigner.DeclinedStatus, "Not acceptable", null), (other.Status, other.DeclineReason, other.TokenHash));
    }

    [Fact]
    public void ASignerWhoSigned_CannotSignOrDeclineAgain()
    {
        var signer = new ContractSigner(Guid.NewGuid(), "Ada", "ada@example.test", 1);
        signer.Sign(Moment, new string('b', 64));

        _ = Assert.Throws<InvalidOperationException>(() => signer.Sign(Moment, new string('c', 64)));
        _ = Assert.Throws<InvalidOperationException>(() => signer.Decline("no"));
        _ = Assert.Throws<ArgumentException>(() => new ContractSigner(Guid.NewGuid(), "Bob", "bob@example.test", 2).Decline(" "));
        _ = Assert.Throws<ArgumentException>(() => new ContractSigner(Guid.NewGuid(), "Bob", "bob@example.test", 2).Sign(Moment, " "));
    }

    [Fact]
    public void TheAuditEvents_HaveStableNames()
    {
        Assert.Equal(
            new[] { "created", "sent", "signed", "completed", "declined", "cancelled", "expired" },
            new[] { ContractSignatureEvent.CreatedEvent, ContractSignatureEvent.SentEvent, ContractSignatureEvent.SignedEvent, ContractSignatureEvent.CompletedEvent, ContractSignatureEvent.DeclinedEvent, ContractSignatureEvent.CancelledEvent, ContractSignatureEvent.ExpiredEvent });
    }

    [Fact]
    public void ATemplate_IsRevised_ByTheFieldsThatAreGiven()
    {
        var template = new ContractTemplate("NDA", ContractKinds.Supplier, ContractTemplateStatuses.Draft, "[]");

        template.Revise("  Master NDA ", changeKind: false, contractKind: null, status: null, changeVariables: false, variables: null);
        Assert.Equal(("Master NDA", ContractKinds.Supplier, ContractTemplateStatuses.Draft, "[]"), (template.Name, template.ContractKind, template.Status, template.Variables));

        template.Revise(null, changeKind: true, contractKind: null, ContractTemplateStatuses.Active, changeVariables: true, variables: null);
        Assert.Equal(("Master NDA", null, ContractTemplateStatuses.Active, null), (template.Name, template.ContractKind, template.Status, template.Variables));

        template.Revise(null, changeKind: true, ContractKinds.Customer, status: null, changeVariables: false, variables: null);
        Assert.Equal(ContractKinds.Customer, template.ContractKind);
    }

    [Fact]
    public void ATemplate_RefusesAnUnknownKindOrStatusOnARevision()
    {
        var template = new ContractTemplate("NDA", null, ContractTemplateStatuses.Draft, null);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => template.Revise(null, changeKind: true, "partner", null, changeVariables: false, variables: null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => template.Revise(null, changeKind: false, null, "published", changeVariables: false, variables: null));
        _ = Assert.Throws<ArgumentException>(() => template.Revise(" ", changeKind: false, null, null, changeVariables: false, variables: null));
    }

    private static ContractSignatureRequest NewRequest() =>
        new(ContractKinds.Supplier, Guid.NewGuid(), Guid.NewGuid(), ContractSignatureRequest.InternalProvider, ContractSignatureOrderModes.Sequential, new string('d', 64), null);
}
