// <copyright file="DocumentTrustValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Grid;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the requests of the preservation archive.</summary>
public sealed class DocumentTrustValidatorTests
{
    private static readonly GridRequest Grid = new();

    /// <summary>A document needs an id and, when a type is sent, the document manager type.</summary>
    [Fact]
    public void Preserve_ChecksTheDocumentAndTheType()
    {
        var validator = new PreserveDocumentCommandValidator();

        Assert.True(validator.Validate(new PreserveDocumentCommand(null, Guid.NewGuid())).IsValid);
        Assert.True(validator.Validate(new PreserveDocumentCommand(" ", Guid.NewGuid())).IsValid);
        Assert.True(validator.Validate(new PreserveDocumentCommand("dms_document", Guid.NewGuid())).IsValid);
        Assert.Equal("document_id", Assert.Single(validator.Validate(new PreserveDocumentCommand(null, null)).Errors).PropertyName);
        Assert.Equal("document_id", Assert.Single(validator.Validate(new PreserveDocumentCommand(null, Guid.Empty)).Errors).PropertyName);
        Assert.Equal("document_type", Assert.Single(validator.Validate(new PreserveDocumentCommand("invoice", Guid.NewGuid())).Errors).PropertyName);
    }

    /// <summary>The records of a document need the document.</summary>
    [Fact]
    public void Records_NeedTheDocument()
    {
        var validator = new ListPreservationRecordsQueryValidator();

        Assert.True(validator.Validate(new ListPreservationRecordsQuery(Grid, Guid.NewGuid())).IsValid);
        Assert.Equal("document_id", Assert.Single(validator.Validate(new ListPreservationRecordsQuery(Grid, null)).Errors).PropertyName);
        Assert.Equal("document_id", Assert.Single(validator.Validate(new ListPreservationRecordsQuery(Grid, Guid.Empty)).Errors).PropertyName);
    }

    /// <summary>The access log checks its package and its action.</summary>
    [Fact]
    public void AccessLogs_CheckThePackageAndTheAction()
    {
        var validator = new ListPreservationAccessLogsQueryValidator();

        Assert.True(validator.Validate(new ListPreservationAccessLogsQuery(Grid, null, null)).IsValid);
        Assert.True(validator.Validate(new ListPreservationAccessLogsQuery(Grid, Guid.NewGuid(), new string('a', 30))).IsValid);
        Assert.Equal("package_id", Assert.Single(validator.Validate(new ListPreservationAccessLogsQuery(Grid, Guid.Empty, null)).Errors).PropertyName);
        Assert.Equal("action", Assert.Single(validator.Validate(new ListPreservationAccessLogsQuery(Grid, null, new string('a', 31))).Errors).PropertyName);
    }

    /// <summary>The proposal list knows the four states.</summary>
    [Fact]
    public void ProposalList_ChecksTheStatus()
    {
        var validator = new ListDisposalProposalsQueryValidator();

        Assert.True(validator.Validate(new ListDisposalProposalsQuery(null)).IsValid);
        Assert.All(new[] { "pending", "approved", "rejected", "executed" }, status => Assert.True(validator.Validate(new ListDisposalProposalsQuery(status)).IsValid));
        Assert.Equal("status", Assert.Single(validator.Validate(new ListDisposalProposalsQuery("done")).Errors).PropertyName);
    }

    /// <summary>A proposal needs a package and a note of at most 500 characters; so do the decisions.</summary>
    [Fact]
    public void Disposal_ChecksThePackageAndTheNotes()
    {
        var propose = new ProposeDisposalCommandValidator();
        var approve = new ApproveDisposalCommandValidator();
        var reject = new RejectDisposalCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(propose.Validate(new ProposeDisposalCommand(id, null)).IsValid);
        Assert.True(propose.Validate(new ProposeDisposalCommand(id, new string('n', 500))).IsValid);
        Assert.Equal("package_id", Assert.Single(propose.Validate(new ProposeDisposalCommand(null, null)).Errors).PropertyName);
        Assert.Equal("package_id", Assert.Single(propose.Validate(new ProposeDisposalCommand(Guid.Empty, null)).Errors).PropertyName);
        Assert.Equal("note", Assert.Single(propose.Validate(new ProposeDisposalCommand(id, new string('n', 501))).Errors).PropertyName);
        Assert.True(approve.Validate(new ApproveDisposalCommand(id, null)).IsValid);
        Assert.Equal("note", Assert.Single(approve.Validate(new ApproveDisposalCommand(id, new string('n', 501))).Errors).PropertyName);
        Assert.True(reject.Validate(new RejectDisposalCommand(id, "No")).IsValid);
        Assert.Equal("note", Assert.Single(reject.Validate(new RejectDisposalCommand(id, new string('n', 501))).Errors).PropertyName);
    }

    /// <summary>The search checks every filter and the page size.</summary>
    [Fact]
    public void Search_ChecksTheFilters()
    {
        var validator = new SearchPreservationItemsQueryValidator();
        var none = new SearchPreservationItemsQuery(Grid, null, null, null, null, null, null, null, null, IpAddress: null);

        Assert.True(validator.Validate(none).IsValid);
        Assert.True(validator.Validate(none with { Sha256 = new string('a', 64), DocumentClass = "payslip", DateFrom = new DateOnly(2020, 1, 1), DateTo = new DateOnly(2020, 1, 1) }).IsValid);
        Assert.Equal("document_class", Assert.Single(validator.Validate(none with { DocumentClass = "letters" }).Errors).PropertyName);
        Assert.Equal("package_id", Assert.Single(validator.Validate(none with { PackageId = Guid.Empty }).Errors).PropertyName);
        Assert.Equal("number", Assert.Single(validator.Validate(none with { Number = new string('n', 101) }).Errors).PropertyName);
        Assert.Equal("counterpart", Assert.Single(validator.Validate(none with { Counterpart = new string('c', 256) }).Errors).PropertyName);
        Assert.Equal("vat_number", Assert.Single(validator.Validate(none with { VatNumber = new string('v', 41) }).Errors).PropertyName);
        Assert.Equal("date_to", Assert.Single(validator.Validate(none with { DateFrom = new DateOnly(2020, 2, 2), DateTo = new DateOnly(2020, 2, 1) }).Errors).PropertyName);
        Assert.Equal("sha256", Assert.Single(validator.Validate(none with { Sha256 = "abc" }).Errors).PropertyName);
        Assert.Equal("per_page", Assert.Single(validator.Validate(none with { Grid = new GridRequest(1, 150) }).Errors).PropertyName);
    }
}
