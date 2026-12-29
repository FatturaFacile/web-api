// <copyright file="AssociationPrivacyRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.NonProfit;
using FatturaFacile.Application.Associations.Privacy;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Associations;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Unit tests of the rules of the data protection records and the household (T2-21).</summary>
public sealed class AssociationPrivacyRulesTests
{
    /// <summary>A new activity needs every required field and known legal bases.</summary>
    [Fact]
    public void Create_RequiresTheFields()
    {
        var validator = new CreateProcessingActivityCommandValidator();

        Assert.True(validator.Validate(new CreateProcessingActivityCommand(Complete("consent"))).IsValid);
        Assert.False(validator.Validate(new CreateProcessingActivityCommand(new ProcessingActivityFields())).IsValid);
        Assert.False(validator.Validate(new CreateProcessingActivityCommand(Complete("whim"))).IsValid);
        Assert.False(validator.Validate(new CreateProcessingActivityCommand(Complete("consent") with { Recipients = new([new string('a', 256)]) })).IsValid);
    }

    /// <summary>A change may omit fields but not blank the required ones.</summary>
    [Fact]
    public void Update_AllowsAbsentFields()
    {
        var validator = new UpdateProcessingActivityCommandValidator();

        Assert.True(validator.Validate(new UpdateProcessingActivityCommand(Guid.NewGuid(), new ProcessingActivityFields { Storage = new(value: null) })).IsValid);
        Assert.False(validator.Validate(new UpdateProcessingActivityCommand(Guid.NewGuid(), new ProcessingActivityFields { Name = new(value: null) })).IsValid);
        Assert.False(validator.Validate(new UpdateProcessingActivityCommand(Guid.NewGuid(), new ProcessingActivityFields { Purposes = new([]) })).IsValid);
    }

    /// <summary>Only the sent fields are written.</summary>
    [Fact]
    public void Fields_ChangeOnlyWhatWasSent()
    {
        var activity = new AssociationProcessingActivity { Name = "Old", Retention = "One year", Storage = "Cabinet", SpecialCategories = true };

        new ProcessingActivityFields { Name = new("New"), Storage = new(value: null) }.ApplyTo(activity);

        Assert.Equal("New", activity.Name);
        Assert.Equal("One year", activity.Retention);
        Assert.Null(activity.Storage);
        Assert.True(activity.SpecialCategories);
    }

    /// <summary>A consent needs a person or a contact, a known method and a past date.</summary>
    [Fact]
    public void Consent_IsValidated()
    {
        var validator = new RecordConsentCommandValidator(TimeProvider.System);
        var valid = new RecordConsentCommand(Guid.NewGuid(), ContactId: null, Guid.NewGuid(), "News", "email", "v1", "Mail of the person", GivenAt: null);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.False(validator.Validate(valid with { MemberId = null }).IsValid);
        Assert.False(validator.Validate(valid with { Method = "phone" }).IsValid);
        Assert.False(validator.Validate(valid with { Proof = string.Empty }).IsValid);
        Assert.False(validator.Validate(valid with { GivenAt = DateTimeOffset.UtcNow.AddDays(1) }).IsValid);
    }

    /// <summary>The household mark cannot be sent as null.</summary>
    [Fact]
    public void Household_IsValidated()
    {
        var validator = new UpdateMemberHouseholdCommandValidator();
        var absent = default(Optional<bool?>);

        Assert.True(validator.Validate(new UpdateMemberHouseholdCommand(Guid.NewGuid(), default, absent, default)).IsValid);
        Assert.False(validator.Validate(new UpdateMemberHouseholdCommand(Guid.NewGuid(), default, new(value: null), default)).IsValid);
    }

    /// <summary>The mapping profile is complete.</summary>
    [Fact]
    public void MappingProfile_IsValid()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<AssociationPrivacyMappingProfile>(), NullLoggerFactory.Instance);

        configuration.AssertConfigurationIsValid();
    }

    private static ProcessingActivityFields Complete(params string[] bases) => new()
    {
        Name = new("Register"),
        Retention = new("Ten years"),
        DataSubjects = new(["Members"]),
        DataCategories = new(["Name"]),
        Purposes = new(["Membership"]),
        LegalBases = new(bases),
    };
}
