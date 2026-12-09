// <copyright file="AiOrchestratorRagTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Rag;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.AiOrchestrator;

public sealed class AiOrchestratorRagTests
{
    [Fact]
    public void Chunker_ReturnsNothingForABlankText()
    {
        Assert.Empty(TextChunker.Chunk(" \r\n \n\n "));
        _ = Assert.Throws<ArgumentNullException>(() => TextChunker.Chunk(null!));
    }

    [Fact]
    public void Chunker_KeepsShortParagraphsTogetherAndNormalizesLineBreaks()
    {
        var chunks = TextChunker.Chunk("first\r\n\r\nsecond\n\n\n\nthird");

        Assert.Equal(["first\n\nsecond\n\nthird"], chunks);
    }

    [Fact]
    public void Chunker_StartsANewChunkWhenTheNextParagraphDoesNotFit()
    {
        var a = new string('a', 150);
        var b = new string('b', 150);

        var chunks = TextChunker.Chunk(a + "\n\n" + b, chunkChars: 200);

        Assert.Equal([a, b], chunks);
    }

    [Fact]
    public void Chunker_CutsALongParagraphInOverlappingWindows()
    {
        var text = string.Concat(Enumerable.Range(0, 450).Select(i => (char)('a' + (i % 26))));

        var chunks = TextChunker.Chunk(text, chunkChars: 200, overlapChars: 50);

        Assert.Equal(3, chunks.Count);
        Assert.Equal([200, 200, 150], chunks.Select(c => c.Length));
        Assert.Equal(text[150..200], chunks[1][..50]);
        Assert.Equal(text[300..350], chunks[2][..50]);
    }

    [Fact]
    public void Chunker_FlushesTheOpenChunkBeforeALongParagraph()
    {
        var chunks = TextChunker.Chunk("short\n\n" + new string('z', 500), chunkChars: 200, overlapChars: 50);

        Assert.Equal("short", chunks[0]);
        Assert.Equal(4, chunks.Count);
    }

    [Fact]
    public void Chunker_CoercesTheSizeAndTheOverlap()
    {
        var chunks = TextChunker.Chunk(new string('q', 300), chunkChars: 10, overlapChars: 5000);

        Assert.Equal(200, chunks[0].Length);
        Assert.True(chunks.Count >= 2);
    }

    [Fact]
    public void Access_GrantsEverythingForTheWildcardAndSplitsExactFromModuleGrants()
    {
        Assert.True(RagAccess.Granted(["a.view", "*"]).Unrestricted);
        Assert.True(RagAccess.Everything().Unrestricted);

        var access = RagAccess.Granted(["a.view", "b.*", "a.view", "b.*"]);

        Assert.False(access.Unrestricted);
        Assert.Equal(["a.view"], access.Permissions);
        Assert.Equal(["b."], access.Prefixes);
        Assert.Empty(RagAccess.Granted([]).Permissions);
        _ = Assert.Throws<ArgumentNullException>(() => RagAccess.Granted(null!));
    }

    [Fact]
    public void Pad_FillsTheVectorWithZerosAndRefusesTheOutOfRange()
    {
        var padded = RagChunkStore.Pad([1.0, 2.0]);
        var full = new double[RagChunkStore.Dimension];

        Assert.Equal(RagChunkStore.Dimension, padded.Count);
        Assert.Equal(2.0, padded[1]);
        Assert.Equal(0.0, padded[2]);
        Assert.Same(full, RagChunkStore.Pad(full));
        Assert.Equal(AiOrchestratorErrors.EmbeddingEmpty, Assert.Throws<UpstreamFailureException>(() => RagChunkStore.Pad([])).Code);
        Assert.Equal(AiOrchestratorErrors.EmbeddingDimensionExceeded, Assert.Throws<UpstreamFailureException>(() => RagChunkStore.Pad(new double[RagChunkStore.Dimension + 1])).Code);
        _ = Assert.Throws<ArgumentNullException>(() => RagChunkStore.Pad(null!));
    }

    [Fact]
    public async Task Resolver_GivesOwnersAndAdministratorsEverything()
    {
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();

        foreach (var role in new[] { TenantRoles.Owner, TenantRoles.Admin })
        {
            var resolver = Resolver(tenant, user, [new TenantMembership(tenant, user, role)]);

            Assert.True((await resolver.ForCallerAsync(CancellationToken.None)).Unrestricted);
        }
    }

    [Fact]
    public async Task Resolver_GivesAMemberTheGrantsOfTheMembership()
    {
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();
        var membership = new TenantMembership(tenant, user, "sales_manager");
        membership.Grant("payroll.view");
        membership.Grant("crm.*");

        var access = await Resolver(tenant, user, [membership]).ForCallerAsync(CancellationToken.None);

        Assert.False(access.Unrestricted);
        Assert.Contains("payroll.view", access.Permissions);
        Assert.Equal(["crm."], access.Prefixes);
    }

    [Fact]
    public async Task Resolver_GivesNothingToAnAnonymousCallerAStrangerOrASuspendedMember()
    {
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();
        var suspended = new TenantMembership(tenant, user, TenantRoles.Owner);
        suspended.Suspend(DateTime.UtcNow);

        var anonymous = await Resolver(tenant, null, []).ForCallerAsync(CancellationToken.None);
        var noTenant = await Resolver(null, user, []).ForCallerAsync(CancellationToken.None);
        var stranger = await Resolver(tenant, user, []).ForCallerAsync(CancellationToken.None);
        var banned = await Resolver(tenant, user, [suspended]).ForCallerAsync(CancellationToken.None);

        foreach (var access in new[] { anonymous, noTenant, stranger, banned })
        {
            Assert.False(access.Unrestricted);
            Assert.Empty(access.Permissions);
            Assert.Empty(access.Prefixes);
        }
    }

    private static RagAccessResolver Resolver(Guid? tenant, Guid? user, IReadOnlyList<TenantMembership> memberships)
    {
        var repository = new Mock<IRepository<TenantMembership>>();
        _ = repository
            .Setup(r => r.ListAsync(It.IsAny<Expression<Func<TenantMembership, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(memberships);
        var currentUser = new Mock<ICurrentUserService>();
        _ = currentUser.SetupGet(c => c.UserId).Returns(user);
        var tenants = new Mock<ITenantProvider>();
        _ = tenants.SetupGet(t => t.TenantId).Returns(tenant);
        return new RagAccessResolver(repository.Object, currentUser.Object, tenants.Object);
    }
}
