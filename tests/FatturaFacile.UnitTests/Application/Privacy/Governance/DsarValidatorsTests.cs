// <copyright file="DsarValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Domain.Privacy;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Privacy.Governance;

public sealed class DsarValidatorsTests
{
    [Fact]
    public void Create_WithoutTheRequiredFields_ReportsThem() =>
        Assert.Equal(["request_type", "subject_email", "subject_full_name", "subject_type"], Fields(new CreateDsarRequestCommandValidator().Validate(new CreateDsarRequestCommand(null, null, null, null, null, null, null))));

    [Fact]
    public void Create_InvalidValues_AreRefused()
    {
        var result = new CreateDsarRequestCommandValidator().Validate(new CreateDsarRequestCommand(
            "robot",
            new string('e', 65),
            "not-an-email",
            new string('n', 256),
            "teleport",
            null,
            new string('a', 5001)));

        Assert.Equal(["audit_notes", "request_type", "subject_email", "subject_entity_id", "subject_full_name", "subject_type"], Fields(result));
    }

    [Fact]
    public void Create_ATooLongEmail_IsRefused() =>
        Assert.Equal(["subject_email"], Fields(new CreateDsarRequestCommandValidator().Validate(Valid() with { SubjectEmail = new string('a', 250) + "@b.test" })));

    [Fact]
    public void VerifyIdentity_RequiresAMethodOfAtMost80Characters()
    {
        var validator = new VerifyDsarIdentityCommandValidator();

        Assert.True(validator.Validate(new VerifyDsarIdentityCommand(Guid.NewGuid(), "passport")).IsValid);
        Assert.Equal(["method"], Fields(validator.Validate(new VerifyDsarIdentityCommand(Guid.NewGuid(), null))));
        Assert.Equal(["method"], Fields(validator.Validate(new VerifyDsarIdentityCommand(Guid.NewGuid(), new string('m', 81)))));
    }

    [Fact]
    public void Extend_RequiresDaysBetween1And60AndAJustification()
    {
        var validator = new ExtendDsarRequestCommandValidator();

        Assert.True(validator.Validate(new ExtendDsarRequestCommand(Guid.NewGuid(), 60, "complex")).IsValid);
        Assert.Equal(["days", "justification"], Fields(validator.Validate(new ExtendDsarRequestCommand(Guid.NewGuid(), null, null))));
        Assert.Equal(["days"], Fields(validator.Validate(new ExtendDsarRequestCommand(Guid.NewGuid(), 0, "x"))));
        Assert.Equal(["days"], Fields(validator.Validate(new ExtendDsarRequestCommand(Guid.NewGuid(), 61, "x"))));
        Assert.Equal(["justification"], Fields(validator.Validate(new ExtendDsarRequestCommand(Guid.NewGuid(), 5, new string('j', 2001)))));
    }

    [Fact]
    public void List_AcceptsKnownStatusesOnly()
    {
        var validator = new ListDsarRequestsQueryValidator();

        Assert.True(validator.Validate(new ListDsarRequestsQuery(GridRequest.Default)).IsValid);
        Assert.True(validator.Validate(new ListDsarRequestsQuery(GridRequest.Default, DsarStatuses.Open)).IsValid);
        Assert.Equal(["status"], Fields(validator.Validate(new ListDsarRequestsQuery(GridRequest.Default, "limbo"))));
    }

    [Fact]
    public void Create_AValidRequest_IsValid() => Assert.True(new CreateDsarRequestCommandValidator().Validate(Valid()).IsValid);

    private static CreateDsarRequestCommand Valid() =>
        new(DsarSubjectTypes.Lead, "1", "jane@example.test", "Jane Doe", DsarRequestTypes.Objection, ReceivedAt: null, "note");

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
