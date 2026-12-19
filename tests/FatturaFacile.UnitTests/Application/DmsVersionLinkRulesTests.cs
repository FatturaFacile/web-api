// <copyright file="DmsVersionLinkRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The link registry and the validators of the versions, the legal hold and the links of a document.</summary>
public sealed class DmsVersionLinkRulesTests
{
    private static readonly Guid Known = new(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11);

    /// <summary>The registry knows its types, names the records and refuses unknown types and records.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Registry_ChecksTypesAndRecords()
    {
        var registry = new DmsLinkTargets([new StubTarget("alpha"), new StubTarget("beta")]);

        Assert.True(registry.Supports("alpha"));
        Assert.False(registry.Supports("gamma"));
        Assert.False(registry.Supports(null));
        Assert.Equal(2, registry.Types.Count);
        Assert.Equal("alpha record", await registry.FindLabelAsync("alpha", Known, CancellationToken.None));
        Assert.Null(await registry.FindLabelAsync("alpha", Guid.NewGuid(), CancellationToken.None));
        Assert.Null(await registry.FindLabelAsync("gamma", Known, CancellationToken.None));
        Assert.Equal("beta record", await registry.RequireAsync("beta", Known, CancellationToken.None));
        var type = await Assert.ThrowsAsync<FieldRuleViolationException>(() => registry.RequireAsync("gamma", Known, CancellationToken.None));
        var record = await Assert.ThrowsAsync<FieldRuleViolationException>(() => registry.RequireAsync("alpha", Guid.NewGuid(), CancellationToken.None));
        Assert.Equal("dms_link_type_invalid", type.Code);
        Assert.Equal("dms_link_target_not_found", record.Code);
    }

    /// <summary>A new version needs a file of an accepted type and a short comment.</summary>
    [Fact]
    public void AddVersionValidator_ChecksTheFileAndTheComment()
    {
        var validator = new AddDocumentVersionCommandValidator();
        var pdf = new DmsUpload("a.pdf", Encoding.ASCII.GetBytes("%PDF-1.4"));

        Assert.True(validator.Validate(new AddDocumentVersionCommand(Guid.NewGuid(), pdf, "ok")).IsValid);
        Assert.Contains(validator.Validate(new AddDocumentVersionCommand(Guid.NewGuid(), null, null)).Errors, e => string.Equals(e.PropertyName, "file", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new AddDocumentVersionCommand(Guid.NewGuid(), new DmsUpload("a.exe", new byte[] { 1 }), null)).Errors, e => string.Equals(e.PropertyName, "file", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new AddDocumentVersionCommand(Guid.NewGuid(), pdf, new string('c', 501))).Errors, e => string.Equals(e.PropertyName, "comment", StringComparison.Ordinal));
    }

    /// <summary>A comparison needs both version numbers, at least 1.</summary>
    [Fact]
    public void CompareValidator_ChecksTheNumbers()
    {
        var validator = new CompareDocumentVersionsQueryValidator();

        Assert.True(validator.Validate(new CompareDocumentVersionsQuery(Guid.NewGuid(), 1, 2)).IsValid);
        var missing = validator.Validate(new CompareDocumentVersionsQuery(Guid.NewGuid(), null, null)).Errors;
        var zero = validator.Validate(new CompareDocumentVersionsQuery(Guid.NewGuid(), 0, 1)).Errors;
        Assert.Contains(missing, e => string.Equals(e.PropertyName, "from", StringComparison.Ordinal));
        Assert.Contains(missing, e => string.Equals(e.PropertyName, "to", StringComparison.Ordinal));
        Assert.Contains(zero, e => string.Equals(e.PropertyName, "from", StringComparison.Ordinal));
        Assert.DoesNotContain(zero, e => string.Equals(e.PropertyName, "to", StringComparison.Ordinal));
    }

    /// <summary>A legal hold needs a reason of at most 500 characters.</summary>
    [Fact]
    public void LegalHoldValidator_ChecksTheReason()
    {
        var validator = new PlaceLegalHoldCommandValidator();

        Assert.True(validator.Validate(new PlaceLegalHoldCommand(Guid.NewGuid(), "Litigation")).IsValid);
        Assert.Contains(validator.Validate(new PlaceLegalHoldCommand(Guid.NewGuid(), null)).Errors, e => string.Equals(e.PropertyName, "reason", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new PlaceLegalHoldCommand(Guid.NewGuid(), "  ")).Errors, e => string.Equals(e.PropertyName, "reason", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new PlaceLegalHoldCommand(Guid.NewGuid(), new string('r', 501))).Errors, e => string.Equals(e.PropertyName, "reason", StringComparison.Ordinal));
    }

    /// <summary>A link needs a type of at most 100 characters and a real record.</summary>
    [Fact]
    public void LinkValidator_ChecksTheTypeAndTheRecord()
    {
        var validator = new AddDocumentLinkCommandValidator();

        Assert.True(validator.Validate(new AddDocumentLinkCommand(Guid.NewGuid(), "contact", Known)).IsValid);
        var empty = validator.Validate(new AddDocumentLinkCommand(Guid.NewGuid(), " ", null)).Errors;
        Assert.Contains(empty, e => string.Equals(e.PropertyName, "linkable_type", StringComparison.Ordinal));
        Assert.Contains(empty, e => string.Equals(e.PropertyName, "linkable_id", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new AddDocumentLinkCommand(Guid.NewGuid(), new string('t', 101), Known)).Errors, e => string.Equals(e.PropertyName, "linkable_type", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new AddDocumentLinkCommand(Guid.NewGuid(), "contact", Guid.Empty)).Errors, e => string.Equals(e.PropertyName, "linkable_id", StringComparison.Ordinal));
    }

    private sealed class StubTarget(string type) : IDmsLinkTarget
    {
        public string Type => type;

        public Task<string?> FindLabelAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult<string?>(id == Known ? $"{type} record" : null);
    }
}
