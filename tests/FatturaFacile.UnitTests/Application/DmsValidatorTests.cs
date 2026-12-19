// <copyright file="DmsValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the document manager requests.</summary>
public sealed class DmsValidatorTests
{
    private static readonly DmsApprovalStepInput GoodStep = new("Boss", "role", null, "admin");

    /// <summary>The AI setting must carry a boolean.</summary>
    [Fact]
    public void AiSettings_NeedAFlag()
    {
        var validator = new UpdateAiSettingsCommandValidator();

        Assert.True(validator.Validate(new UpdateAiSettingsCommand(true)).IsValid);
        Assert.True(validator.Validate(new UpdateAiSettingsCommand(false)).IsValid);
        Assert.Equal("external_providers_enabled", Assert.Single(validator.Validate(new UpdateAiSettingsCommand(null)).Errors).PropertyName);
    }

    /// <summary>A rejection needs a comment; every comment is limited in length.</summary>
    [Fact]
    public void Decisions_NeedACommentToReject()
    {
        var validator = new DecideApprovalCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new DecideApprovalCommand(id, true, null)).IsValid);
        Assert.True(validator.Validate(new DecideApprovalCommand(id, true, "ok")).IsValid);
        Assert.True(validator.Validate(new DecideApprovalCommand(id, false, "no")).IsValid);
        Assert.Equal("comment", Assert.Single(validator.Validate(new DecideApprovalCommand(id, false, null)).Errors).PropertyName);
        Assert.Equal("comment", Assert.Single(validator.Validate(new DecideApprovalCommand(id, false, " ")).Errors).PropertyName);
        Assert.Equal("comment", Assert.Single(validator.Validate(new DecideApprovalCommand(id, true, new string('c', 1001))).Errors).PropertyName);
        Assert.True(validator.Validate(new DecideApprovalCommand(id, true, new string('c', 1000))).IsValid);
    }

    /// <summary>The request filters accept the known statuses and flags.</summary>
    [Fact]
    public void ApprovalRequests_CheckTheFilters()
    {
        var validator = new ListApprovalRequestsQueryValidator();
        var grid = GridRequest.Default;

        Assert.True(validator.Validate(new ListApprovalRequestsQuery(grid, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListApprovalRequestsQuery(grid, "pending", Guid.NewGuid(), "TRUE")).IsValid);
        Assert.True(validator.Validate(new ListApprovalRequestsQuery(grid, "cancelled", null, "0")).IsValid);
        Assert.Equal("status", Assert.Single(validator.Validate(new ListApprovalRequestsQuery(grid, "bogus", null, null)).Errors).PropertyName);
        Assert.Equal("document_id", Assert.Single(validator.Validate(new ListApprovalRequestsQuery(grid, null, Guid.Empty, null)).Errors).PropertyName);
        Assert.Equal("awaiting_me", Assert.Single(validator.Validate(new ListApprovalRequestsQuery(grid, null, null, "maybe")).Errors).PropertyName);
    }

    /// <summary>A new template needs a name and a route of one to ten valid steps.</summary>
    [Fact]
    public void NewTemplates_NeedANameAndSteps()
    {
        var validator = new CreateApprovalTemplateCommandValidator();

        Assert.True(validator.Validate(new CreateApprovalTemplateCommand("Route", null, null, [GoodStep])).IsValid);
        Assert.True(validator.Validate(new CreateApprovalTemplateCommand("Route", "invoice", false, [.. Enumerable.Repeat(GoodStep, 10)])).IsValid);
        var empty = validator.Validate(new CreateApprovalTemplateCommand(null, null, null, null));
        Assert.Equal(["name", "steps"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal("name", Assert.Single(validator.Validate(new CreateApprovalTemplateCommand("  ", null, null, [GoodStep])).Errors).PropertyName);
        Assert.Equal("steps", Assert.Single(validator.Validate(new CreateApprovalTemplateCommand("Route", null, null, [])).Errors).PropertyName);
        Assert.Equal("steps", Assert.Single(validator.Validate(new CreateApprovalTemplateCommand("Route", null, null, [.. Enumerable.Repeat(GoodStep, 11)])).Errors).PropertyName);
        var long1 = validator.Validate(new CreateApprovalTemplateCommand(new string('n', 161), new string('t', 61), null, [GoodStep]));
        Assert.Equal(["name", "document_type"], long1.Errors.Select(e => e.PropertyName));
    }

    /// <summary>Every step names its approver according to its type.</summary>
    [Fact]
    public void Steps_NameTheirApprover()
    {
        var validator = new CreateApprovalTemplateCommandValidator();
        var user = Guid.NewGuid();

        Assert.True(validator.Validate(new CreateApprovalTemplateCommand("R", null, null, [new("A", "user", user, null)])).IsValid);
        var errors = validator.Validate(new CreateApprovalTemplateCommand(
            "R",
            null,
            null,
            [
                new(null, null, null, null),
                new(new string('s', 161), "robot", null, null),
                new("C", "user", null, null),
                new("D", "user", Guid.Empty, null),
                new("E", "role", null, null),
                new("F", "role", null, new string('r', 61)),
            ])).Errors.Select(e => e.PropertyName).ToArray();

        Assert.Equal(
            ["steps.0.name", "steps.0.approver_type", "steps.1.name", "steps.1.approver_type", "steps.2.approver_user_id", "steps.3.approver_user_id", "steps.4.approver_role", "steps.5.approver_role"],
            errors);
    }

    /// <summary>An update checks only the fields that were sent.</summary>
    [Fact]
    public void TemplateUpdates_CheckTheSentFields()
    {
        var validator = new UpdateApprovalTemplateCommandValidator();
        var id = Guid.NewGuid();
        var none = default(Optional<string?>);

        Assert.True(validator.Validate(new UpdateApprovalTemplateCommand(id, none, none, null, null)).IsValid);
        Assert.True(validator.Validate(new UpdateApprovalTemplateCommand(id, new Optional<string?>("New"), new Optional<string?>(null), true, [GoodStep])).IsValid);
        Assert.True(validator.Validate(new UpdateApprovalTemplateCommand(id, new Optional<string?>(null), none, null, null)).IsValid);
        Assert.Equal("name", Assert.Single(validator.Validate(new UpdateApprovalTemplateCommand(id, new Optional<string?>(" "), none, null, null)).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(new UpdateApprovalTemplateCommand(id, new Optional<string?>(new string('n', 161)), none, null, null)).Errors).PropertyName);
        Assert.Equal("document_type", Assert.Single(validator.Validate(new UpdateApprovalTemplateCommand(id, none, new Optional<string?>(new string('t', 61)), null, null)).Errors).PropertyName);
        Assert.Equal("steps", Assert.Single(validator.Validate(new UpdateApprovalTemplateCommand(id, none, none, null, [])).Errors).PropertyName);
    }
}
