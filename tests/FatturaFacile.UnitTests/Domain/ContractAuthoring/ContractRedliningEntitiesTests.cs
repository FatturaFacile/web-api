// <copyright file="ContractRedliningEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.UnitTests.Domain.ContractAuthoring;

public sealed class ContractRedliningEntitiesTests
{
    [Fact]
    public void ATemplate_KeepsItsFields_AndKnowsWhenItIsActive()
    {
        var active = new ContractTemplate(" NDA ", ContractKinds.Supplier, ContractTemplateStatuses.Active, "[]");
        var draft = new ContractTemplate("Draft", null, ContractTemplateStatuses.Draft, null);
        active.AssignTenant(Guid.NewGuid());

        Assert.Equal(("NDA", ContractKinds.Supplier, "[]", true), (active.Name, active.ContractKind, active.Variables, active.IsActive));
        Assert.Equal((null, null, false), (draft.ContractKind, draft.Variables, draft.IsActive));
        Assert.NotNull(active.TenantId);
    }

    [Fact]
    public void ATemplate_RejectsAnUnknownKindOrStatus()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractTemplate("A", "partner", ContractTemplateStatuses.Draft, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractTemplate("A", null, "published", null));
        _ = Assert.Throws<ArgumentException>(() => new ContractTemplate(" ", null, ContractTemplateStatuses.Draft, null));
    }

    [Fact]
    public void ATemplateClause_NeedsAPositionFromOne()
    {
        var template = Guid.NewGuid();
        var clause = Guid.NewGuid();

        var entry = new ContractTemplateClause(template, clause, 1, isOptional: true);
        entry.AssignTenant(Guid.NewGuid());

        Assert.Equal((template, clause, 1, true), (entry.TemplateId, entry.ClauseId, entry.Position, entry.IsOptional));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractTemplateClause(template, clause, 0, false));
    }

    [Fact]
    public void ASignatureRequest_StartsAsADraft()
    {
        var day = new DateOnly(2027, 8, 1);
        var request = new ContractSignatureRequest(ContractKinds.Customer, Guid.NewGuid(), Guid.NewGuid(), "internal", ContractSignatureOrderModes.Parallel, new string('a', 64), day);
        request.AssignTenant(Guid.NewGuid());

        Assert.Equal((ContractSignatureStatuses.Draft, ContractSignatureOrderModes.Parallel, day, null, null, null), (request.Status, request.OrderMode, request.ExpiresOn, request.ProviderReference, request.SentAt, request.CompletedAt));
        Assert.NotNull(request.TenantId);
    }

    [Fact]
    public void ASignatureRequest_RejectsAnUnknownKindOrOrder()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractSignatureRequest("partner", Guid.NewGuid(), Guid.NewGuid(), "internal", ContractSignatureOrderModes.Sequential, "h", null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractSignatureRequest(ContractKinds.Supplier, Guid.NewGuid(), Guid.NewGuid(), "internal", "random", "h", null));
        _ = Assert.Throws<ArgumentException>(() => new ContractSignatureRequest(ContractKinds.Supplier, Guid.NewGuid(), Guid.NewGuid(), " ", ContractSignatureOrderModes.Sequential, "h", null));
    }

    [Fact]
    public void TheSignatureStatuses_ListTheOpenOnes()
    {
        Assert.Equal(6, ContractSignatureStatuses.All.Count);
        Assert.Equal([ContractSignatureStatuses.Draft, ContractSignatureStatuses.Sent], ContractSignatureStatuses.Open);
        Assert.Equal(2, ContractSignatureOrderModes.All.Count);
    }

    [Fact]
    public void ASigner_IsPendingAtItsPosition()
    {
        var request = Guid.NewGuid();

        var signer = new ContractSigner(request, " Ada ", "ada@example.test", 2);
        signer.AssignTenant(Guid.NewGuid());

        Assert.Equal((request, "Ada", "ada@example.test", 2, ContractSigner.PendingStatus), (signer.RequestId, signer.Name, signer.Email, signer.Position, signer.Status));
        Assert.Equal((null, null, null, null), (signer.TokenHash, signer.SignedAt, signer.SignatureHash, signer.DeclineReason));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractSigner(request, "A", "a@example.test", 0));
    }

    [Fact]
    public void ASignatureEvent_KeepsItsDetails()
    {
        var request = Guid.NewGuid();
        var actor = Guid.NewGuid();

        var entry = new ContractSignatureEvent(request, null, ContractSignatureEvent.CreatedEvent, actor, /*lang=json,strict*/ "{\"a\":1}");
        entry.AssignTenant(Guid.NewGuid());

        Assert.Equal((request, null, "created", actor, /*lang=json,strict*/ "{\"a\":1}"), (entry.RequestId, entry.SignerId, entry.Event, entry.ActorId, entry.Metadata));
        _ = Assert.Throws<ArgumentException>(() => new ContractSignatureEvent(request, null, " ", null, null));
    }

    [Fact]
    public void ADocumentVersion_RecordsWhereItCameFrom()
    {
        var round = Guid.NewGuid();
        var author = Guid.NewGuid();
        var template = Guid.NewGuid();
        var version = new ContractDocumentVersion(ContractKinds.Supplier, Guid.NewGuid(), 1, "Body", ContractDocumentVersion.CounterpartySource, new string('b', 64));

        version.RecordOrigin(round, author, "note", template, "{}");

        Assert.Equal((round, author, "note", template, "{}"), (version.RoundId, version.AuthorId, version.Notes, version.TemplateId, version.Variables));
        Assert.Equal(500, ContractDocumentVersion.NotesMaxLength);
    }
}
