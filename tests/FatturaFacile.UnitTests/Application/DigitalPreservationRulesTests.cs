// <copyright file="DigitalPreservationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators, the hashes and the errors of the digital preservation batches.</summary>
public sealed class DigitalPreservationRulesTests
{
    private static readonly GridRequest Grid = new();

    /// <summary>The list knows the states, the regimes, the classes, the search length and the page size.</summary>
    [Fact]
    public void List_ChecksTheFilters()
    {
        var validator = new ListPreservationBatchesQueryValidator();
        var none = new ListPreservationBatchesQuery(Grid, null, null, null, null);

        Assert.True(validator.Validate(none).IsValid);
        Assert.True(validator.Validate(none with { Status = "sealed", Jurisdiction = "ch", DocumentCategory = "dms_document", Search = new string('s', 100) }).IsValid);
        Assert.Equal("status", Assert.Single(validator.Validate(none with { Status = "open" }).Errors).PropertyName);
        Assert.Equal("jurisdiction", Assert.Single(validator.Validate(none with { Jurisdiction = "de" }).Errors).PropertyName);
        Assert.Equal("document_category", Assert.Single(validator.Validate(none with { DocumentCategory = "letters" }).Errors).PropertyName);
        Assert.Equal("search", Assert.Single(validator.Validate(none with { Search = new string('s', 101) }).Errors).PropertyName);
        Assert.Equal("per_page", Assert.Single(validator.Validate(none with { Grid = new GridRequest(1, 101) }).Errors).PropertyName);
        // The constructor turns a non-positive size into the default, so the size is set directly
        Assert.Equal("per_page", Assert.Single(validator.Validate(none with { Grid = new GridRequest() with { PerPage = 0 } }).Errors).PropertyName);
    }

    /// <summary>The audit log knows a batch id that is not empty, a short action and the page size.</summary>
    [Fact]
    public void AuditLogs_ChecksTheFilters()
    {
        var validator = new ListPreservationAuditLogsQueryValidator();
        var none = new ListPreservationAuditLogsQuery(Grid, null, null);

        Assert.True(validator.Validate(none).IsValid);
        Assert.True(validator.Validate(none with { Action = new string('a', 30), BatchId = Guid.NewGuid() }).IsValid);
        Assert.Equal("batch_id", Assert.Single(validator.Validate(none with { BatchId = Guid.Empty }).Errors).PropertyName);
        Assert.Equal("action", Assert.Single(validator.Validate(none with { Action = new string('a', 31) }).Errors).PropertyName);
        Assert.Equal("per_page", Assert.Single(validator.Validate(none with { Grid = new GridRequest(1, 101) }).Errors).PropertyName);
    }

    /// <summary>A batch needs a class, a period in order and, when given, a known regime.</summary>
    [Fact]
    public void Create_ChecksTheFields()
    {
        var validator = new CreatePreservationBatchCommandValidator();
        var valid = new CreatePreservationBatchCommand("dms_document", new DateOnly(2024, 1, 1), new DateOnly(2024, 12, 31), null);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Jurisdiction = "it", PeriodTo = new DateOnly(2024, 1, 1) }).IsValid);
        Assert.Equal("document_category", Assert.Single(validator.Validate(valid with { DocumentCategory = null }).Errors).PropertyName);
        Assert.Equal("document_category", Assert.Single(validator.Validate(valid with { DocumentCategory = "letters" }).Errors).PropertyName);
        Assert.Equal("period_from", Assert.Single(validator.Validate(valid with { PeriodFrom = null }).Errors).PropertyName);
        Assert.Equal("period_to", Assert.Single(validator.Validate(valid with { PeriodTo = null }).Errors).PropertyName);
        Assert.Equal("period_to", Assert.Single(validator.Validate(valid with { PeriodTo = new DateOnly(2023, 12, 31) }).Errors).PropertyName);
        Assert.Equal("jurisdiction", Assert.Single(validator.Validate(valid with { Jurisdiction = "de" }).Errors).PropertyName);
    }

    /// <summary>The root of one file is the file, the pairs are hashed and an odd node is paired with itself.</summary>
    [Fact]
    public void MerkleRoot_FollowsThePairing()
    {
        var a = Hash("a");
        var b = Hash("b");
        var c = Hash("c");

        Assert.Equal(a, PreservationMerkleTree.Root([a]));
        Assert.Equal(Pair(a, b), PreservationMerkleTree.Root([a, b]));
        Assert.Equal(Pair(Pair(a, b), Pair(c, c)), PreservationMerkleTree.Root([a, b, c]));
        Assert.NotEqual(PreservationMerkleTree.Root([a, b]), PreservationMerkleTree.Root([b, a]));
        Assert.Throws<ArgumentException>(() => PreservationMerkleTree.Root([]));
    }

    /// <summary>A root matches only the hashes it was built from; empty, malformed or missing input never matches.</summary>
    [Fact]
    public void MerkleMatches_ComparesTheRoot()
    {
        var a = Hash("a");
        var b = Hash("b");
        var root = PreservationMerkleTree.Root([a, b]);

        Assert.True(PreservationMerkleTree.Matches([a, b], root));
        Assert.False(PreservationMerkleTree.Matches([b, a], root));
        Assert.False(PreservationMerkleTree.Matches([a, b], null));
        Assert.False(PreservationMerkleTree.Matches([a, b], string.Empty));
        Assert.False(PreservationMerkleTree.Matches([], root));
        Assert.False(PreservationMerkleTree.Matches(["not hex", b], root));
    }

    /// <summary>The archive hash depends on the package, the root and the previous batch.</summary>
    [Fact]
    public void ArchiveHash_ChainsTheBatches()
    {
        var first = PreservationMerkleTree.ArchiveHash("pdv", "root", previousBatchSha256: null);
        var second = PreservationMerkleTree.ArchiveHash("pdv", "root", first);

        Assert.Equal(64, first.Length);
        Assert.Equal(first, PreservationMerkleTree.ArchiveHash("pdv", "root", previousBatchSha256: null));
        Assert.NotEqual(first, second);
        Assert.NotEqual(first, PreservationMerkleTree.ArchiveHash("pdv", "other", previousBatchSha256: null));
        Assert.NotEqual(first, PreservationMerkleTree.ArchiveHash("other", "root", previousBatchSha256: null));
    }

    /// <summary>Every error carries its code and the kind of exception that gives its status.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("preservation_batch_not_found", BatchErrors.NotFound().Code);
        Assert.Equal("preservation_batch_not_draft", BatchErrors.NotDraft().Code);
        Assert.Equal("preservation_batch_not_sealed", BatchErrors.NotSealed().Code);
        Assert.Equal("preservation_batch_already_dispatched", BatchErrors.AlreadyDispatched().Code);
        Assert.Equal("preservation_conservator_failed", BatchErrors.ConservatorFailed().Code);
        Assert.Equal("preservation_batch_nothing", BatchErrors.NothingToCollect().Code);
        Assert.Equal("preservation_batch_category_unsupported", BatchErrors.CategoryUnsupported().Code);
        Assert.Equal("preservation_batch_not_swiss", BatchErrors.NotSwiss().Code);
    }

    /// <summary>A draft batch is not sealed; a sealed and a dispatched one are.</summary>
    [Fact]
    public void LoadedBatch_RequiresASealedBatch()
    {
        var package = new FatturaFacile.Domain.DocumentTrust.PreservationPackage();
        var draft = new LoadedBatch(new PreservationBatch { Status = PreservationBatchStatuses.Draft }, package);
        var sealedBatch = new LoadedBatch(new PreservationBatch { Status = PreservationBatchStatuses.Sealed }, package);
        var dispatched = new LoadedBatch(new PreservationBatch { Status = PreservationBatchStatuses.Dispatched }, package);

        Assert.False(draft.IsSealed);
        Assert.Throws<ConflictException>(draft.RequireSealed);
        Assert.Same(sealedBatch, sealedBatch.RequireSealed());
        Assert.Same(dispatched, dispatched.RequireSealed());
    }

    /// <summary>A batch is intact only when the files and the Merkle root are.</summary>
    [Fact]
    public void BatchInspection_NeedsTheMerkleRoot()
    {
        var intact = new PreservationInspection(ManifestOk: true, CheckedItems: 1, [], []);

        Assert.True(new PreservationBatchInspection(intact, MerkleOk: true).IsIntact);
        Assert.False(new PreservationBatchInspection(intact, MerkleOk: false).IsIntact);
        Assert.False(new PreservationBatchInspection(intact with { ManifestOk = false, Failures = [new PreservationFailureDto(null, null, "manifest_mismatch")] }, MerkleOk: true).IsIntact);
    }

    /// <summary>The commands that change a batch run in a transaction.</summary>
    [Fact]
    public void Commands_AreTransactional()
    {
        Assert.IsType<ITransactionalRequest>(new SealPreservationBatchCommand(Guid.NewGuid()), exactMatch: false);
        Assert.IsType<ITransactionalRequest>(new DispatchPreservationBatchCommand(Guid.NewGuid()), exactMatch: false);
        Assert.IsType<ITransactionalRequest>(new RunPeriodicCheckCommand(Guid.NewGuid(), IpAddress: null), exactMatch: false);
        Assert.IsType<ITransactionalRequest>(new VerifyPreservationBatchCommand(Guid.NewGuid(), IpAddress: null), exactMatch: false);
    }

    /// <summary>The exception of the conservator keeps its message and cause.</summary>
    [Fact]
    public void ConservatorException_KeepsItsCause()
    {
        var cause = new InvalidOperationException("down");

        Assert.Equal("refused", new PreservationConservatorException("refused").Message);
        Assert.Same(cause, new PreservationConservatorException("refused", cause).InnerException);
        Assert.NotNull(new PreservationConservatorException().Message);
    }

    private static string Hash(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    private static string Pair(string left, string right) =>
        Convert.ToHexStringLower(SHA256.HashData([.. Convert.FromHexString(left), .. Convert.FromHexString(right)]));
}
