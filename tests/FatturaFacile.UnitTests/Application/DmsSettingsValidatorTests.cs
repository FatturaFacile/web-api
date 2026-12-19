// <copyright file="DmsSettingsValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the tag, retention policy, storage and search requests of the document manager.</summary>
public sealed class DmsSettingsValidatorTests
{
    /// <summary>A tag needs a name of at most 80 characters and a color of at most 20.</summary>
    [Fact]
    public void Tags_CheckTheNameAndTheColor()
    {
        var validator = new CreateTagCommandValidator();

        Assert.True(validator.Validate(new CreateTagCommand("Urgent", "#f00")).IsValid);
        Assert.True(validator.Validate(new CreateTagCommand("Urgent", null)).IsValid);
        Assert.Equal("name", Assert.Single(validator.Validate(new CreateTagCommand(null, null)).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(new CreateTagCommand(" ", null)).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(new CreateTagCommand(new string('n', 81), null)).Errors).PropertyName);
        Assert.Equal("color", Assert.Single(validator.Validate(new CreateTagCommand("A", new string('c', 21))).Errors).PropertyName);
    }

    /// <summary>A policy needs a name, 1 to 1200 months and a known action, whether it is created or changed.</summary>
    [Fact]
    public void Policies_CheckEveryField()
    {
        var create = new CreateRetentionPolicyCommandValidator();
        var update = new UpdateRetentionPolicyCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(create.Validate(new CreateRetentionPolicyCommand("Invoices", "invoice", 1, "archive", true)).IsValid);
        Assert.True(create.Validate(new CreateRetentionPolicyCommand("Invoices", null, 1200, "delete", null)).IsValid);
        Assert.True(update.Validate(new UpdateRetentionPolicyCommand(id, "Invoices", null, 12, "archive", null)).IsValid);
        Assert.Equal("name", Assert.Single(create.Validate(new CreateRetentionPolicyCommand(null, null, 12, "archive", null)).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(create.Validate(new CreateRetentionPolicyCommand(new string('n', 191), null, 12, "archive", null)).Errors).PropertyName);
        Assert.Equal("document_type", Assert.Single(create.Validate(new CreateRetentionPolicyCommand("A", new string('t', 101), 12, "archive", null)).Errors).PropertyName);
        Assert.Equal("retention_months", Assert.Single(create.Validate(new CreateRetentionPolicyCommand("A", null, null, "archive", null)).Errors).PropertyName);
        Assert.Equal("retention_months", Assert.Single(update.Validate(new UpdateRetentionPolicyCommand(id, "A", null, 0, "archive", null)).Errors).PropertyName);
        Assert.Equal("retention_months", Assert.Single(update.Validate(new UpdateRetentionPolicyCommand(id, "A", null, 1201, "archive", null)).Errors).PropertyName);
        Assert.Equal("action", Assert.Single(create.Validate(new CreateRetentionPolicyCommand("A", null, 12, null, null)).Errors).PropertyName);
        Assert.Equal("action", Assert.Single(update.Validate(new UpdateRetentionPolicyCommand(id, "A", null, 12, "shred", null)).Errors).PropertyName);
    }

    /// <summary>The quota must be sent, whole, not negative and within the range of a long.</summary>
    [Fact]
    public void Quotas_MustBeWholeAndNotNegative()
    {
        var validator = new UpdateStorageQuotaCommandValidator();

        Assert.True(validator.Validate(new UpdateStorageQuotaCommand(new Optional<decimal?>(0))).IsValid);
        Assert.True(validator.Validate(new UpdateStorageQuotaCommand(new Optional<decimal?>(1024))).IsValid);
        Assert.True(validator.Validate(new UpdateStorageQuotaCommand(new Optional<decimal?>(null))).IsValid);
        Assert.Equal("quota_bytes", Assert.Single(validator.Validate(new UpdateStorageQuotaCommand(default)).Errors).PropertyName);
        Assert.Equal("quota_bytes", Assert.Single(validator.Validate(new UpdateStorageQuotaCommand(new Optional<decimal?>(1.5m))).Errors).PropertyName);
        Assert.Equal("quota_bytes", Assert.Single(validator.Validate(new UpdateStorageQuotaCommand(new Optional<decimal?>(-1))).Errors).PropertyName);
        Assert.Equal("quota_bytes", Assert.Single(validator.Validate(new UpdateStorageQuotaCommand(new Optional<decimal?>(long.MaxValue + 1m))).Errors).PropertyName);
    }

    /// <summary>The search checks every filter it was given.</summary>
    [Fact]
    public void Searches_CheckTheFilters()
    {
        var validator = new SearchDocumentsQueryValidator(new DmsLinkTargets([new StubTarget()]));
        var plain = new SearchDocumentsQuery(new GridRequest(), null, null, null, null, null, null, null, null, null, null, null);

        Assert.True(validator.Validate(plain).IsValid);
        Assert.True(validator.Validate(plain with { Q = "lease", LinkableType = "stub", Tags = ["a", "b"], SignatureStatus = "pending", Source = "web", Confidential = "TRUE" }).IsValid);
        Assert.Equal("q", Assert.Single(validator.Validate(plain with { Q = new string('q', 201) }).Errors).PropertyName);
        Assert.Equal("document_type", Assert.Single(validator.Validate(plain with { DocumentType = new string('t', 101) }).Errors).PropertyName);
        Assert.Equal("linkable_type", Assert.Single(validator.Validate(plain with { LinkableType = "planet" }).Errors).PropertyName);
        Assert.Equal("linkable_id", Assert.Single(validator.Validate(plain with { LinkableId = Guid.Empty }).Errors).PropertyName);
        Assert.Equal("folder_id", Assert.Single(validator.Validate(plain with { FolderId = Guid.Empty }).Errors).PropertyName);
        Assert.Equal("tags.1", Assert.Single(validator.Validate(plain with { Tags = ["ok", new string('t', 101)] }).Errors).PropertyName);
        Assert.Equal("date_to", Assert.Single(validator.Validate(plain with { DateFrom = new DateOnly(2026, 2, 1), DateTo = new DateOnly(2026, 1, 1) }).Errors).PropertyName);
        Assert.Equal("signature_status", Assert.Single(validator.Validate(plain with { SignatureStatus = "maybe" }).Errors).PropertyName);
        Assert.Equal("source", Assert.Single(validator.Validate(plain with { Source = "pigeon" }).Errors).PropertyName);
        Assert.Equal("confidential", Assert.Single(validator.Validate(plain with { Confidential = "perhaps" }).Errors).PropertyName);
        Assert.Equal("per_page", Assert.Single(validator.Validate(plain with { Grid = new GridRequest(1, 4) }).Errors).PropertyName);
        Assert.Equal("per_page", Assert.Single(validator.Validate(plain with { Grid = new GridRequest(1, 101) }).Errors).PropertyName);
        Assert.True(validator.Validate(plain with { Grid = new GridRequest(1, 5) }).IsValid);
        Assert.True(validator.Validate(plain with { Grid = new GridRequest(1, 100) }).IsValid);
    }

    private sealed class StubTarget : IDmsLinkTarget
    {
        public string Type => "stub";

        public Task<string?> FindLabelAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<string?>("stub");
    }
}
