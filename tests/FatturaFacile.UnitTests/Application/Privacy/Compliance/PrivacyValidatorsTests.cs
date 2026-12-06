// <copyright file="PrivacyValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Privacy.Compliance.Activities;
using FatturaFacile.Application.Privacy.Compliance.Breaches;
using FatturaFacile.Application.Privacy.Compliance.Deadlines;
using FatturaFacile.Application.Privacy.Compliance.Requests;
using FatturaFacile.Application.Privacy.Compliance.Retention;
using FatturaFacile.Application.Privacy.Compliance.Subprocessors;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Privacy.Compliance;

public sealed class PrivacyValidatorsTests
{
    private static readonly string[] OneCategory = ["email"];
    private static readonly string[] EmptyList = [];

    [Fact]
    public void ReportBreach_AcceptsAValidPayloadAndRejectsEachBrokenRule()
    {
        var validator = new ReportPrivacyBreachCommandValidator();
        var ok = new ReportPrivacyBreachCommand("Leak", "high", null, 1, 1, "d", OneCategory, "c", "m");

        Assert.True(Valid(validator, ok));
        Assert.False(Valid(validator, ok with { Title = null }));
        Assert.False(Valid(validator, ok with { Title = " " }));
        Assert.False(Valid(validator, ok with { Title = Long(191) }));
        Assert.False(Valid(validator, ok with { Severity = "bogus" }));
        Assert.False(Valid(validator, ok with { Severity = null }));
        Assert.False(Valid(validator, ok with { AffectedRecordsCount = -1 }));
        Assert.False(Valid(validator, ok with { AffectedSubjectsCount = -1 }));
        Assert.False(Valid(validator, ok with { DataCategories = null }));
        Assert.False(Valid(validator, ok with { DataCategories = EmptyList }));
        Assert.False(Valid(validator, ok with { DataCategories = [Long(81)] }));
        Assert.False(Valid(validator, ok with { Description = Long(4001) }));
        Assert.True(Valid(validator, ok with { Description = null, AffectedRecordsCount = null, AffectedSubjectsCount = null }));
    }

    [Fact]
    public void BreachWorkflowValidators_CheckTheirFields()
    {
        var id = Guid.NewGuid();
        var contain = new ContainPrivacyBreachCommandValidator();
        var notify = new NotifyPrivacyBreachAuthorityCommandValidator();
        var notRequired = new MarkPrivacyBreachNotificationNotRequiredCommandValidator();

        Assert.True(Valid(contain, new ContainPrivacyBreachCommand(id, null)));
        Assert.False(Valid(contain, new ContainPrivacyBreachCommand(id, Long(2001))));
        Assert.True(Valid(notify, new NotifyPrivacyBreachAuthorityCommand(id, "nLPD", null, null)));
        Assert.False(Valid(notify, new NotifyPrivacyBreachAuthorityCommand(id, "other", null, null)));
        Assert.False(Valid(notify, new NotifyPrivacyBreachAuthorityCommand(id, null, null, null)));
        Assert.False(Valid(notify, new NotifyPrivacyBreachAuthorityCommand(id, "GDPR", null, Long(2001))));
        Assert.True(Valid(notRequired, new MarkPrivacyBreachNotificationNotRequiredCommand(id, "encrypted")));
        Assert.False(Valid(notRequired, new MarkPrivacyBreachNotificationNotRequiredCommand(id, null)));
    }

    [Fact]
    public void RequestValidators_CheckTheirFields()
    {
        var id = Guid.NewGuid();
        var register = new RegisterPrivacyRequestCommandValidator();
        var ok = new RegisterPrivacyRequestCommand("access", null, "contact", id, null, null);

        Assert.True(Valid(register, ok));
        Assert.True(Valid(register, ok with { Regulation = "GDPR", RequesterReference = "r", Notes = "n" }));
        Assert.False(Valid(register, ok with { RequestType = "x" }));
        Assert.False(Valid(register, ok with { Regulation = "x" }));
        Assert.False(Valid(register, ok with { SubjectType = null }));
        Assert.False(Valid(register, ok with { SubjectId = Guid.Empty }));
        Assert.False(Valid(register, ok with { Notes = Long(2001) }));

        Assert.True(Valid(new VerifyPrivacyRequestIdentityCommandValidator(), new VerifyPrivacyRequestIdentityCommand(id, "passport", null)));
        Assert.False(Valid(new VerifyPrivacyRequestIdentityCommandValidator(), new VerifyPrivacyRequestIdentityCommand(id, null, null)));
        Assert.False(Valid(new VerifyPrivacyRequestIdentityCommandValidator(), new VerifyPrivacyRequestIdentityCommand(id, "p", Long(2001))));
        Assert.True(Valid(new RejectPrivacyRequestCommandValidator(), new RejectPrivacyRequestCommand(id, "no")));
        Assert.False(Valid(new RejectPrivacyRequestCommandValidator(), new RejectPrivacyRequestCommand(id, null)));
        Assert.True(Valid(new CompletePrivacyRequestCommandValidator(), new CompletePrivacyRequestCommand(id, null)));
        Assert.False(Valid(new CompletePrivacyRequestCommandValidator(), new CompletePrivacyRequestCommand(id, Long(4001))));
        Assert.True(Valid(new ExtendPrivacyRequestCommandValidator(), new ExtendPrivacyRequestCommand(id, 10, "why")));
        Assert.False(Valid(new ExtendPrivacyRequestCommandValidator(), new ExtendPrivacyRequestCommand(id, 0, "why")));
        Assert.False(Valid(new ExtendPrivacyRequestCommandValidator(), new ExtendPrivacyRequestCommand(id, 61, "why")));
        Assert.False(Valid(new ExtendPrivacyRequestCommandValidator(), new ExtendPrivacyRequestCommand(id, null, "why")));
        Assert.False(Valid(new ExtendPrivacyRequestCommandValidator(), new ExtendPrivacyRequestCommand(id, 5, null)));
    }

    [Fact]
    public void SettingsAndRetentionValidators_CheckRanges()
    {
        Assert.True(Valid(new UpdatePrivacySettingsCommandValidator(), new UpdatePrivacySettingsCommand(30)));
        Assert.False(Valid(new UpdatePrivacySettingsCommandValidator(), new UpdatePrivacySettingsCommand(0)));
        Assert.False(Valid(new UpdatePrivacySettingsCommandValidator(), new UpdatePrivacySettingsCommand(91)));
        Assert.False(Valid(new UpdatePrivacySettingsCommandValidator(), new UpdatePrivacySettingsCommand(null)));

        var save = new SavePrivacyRetentionPolicyCommandValidator();
        Assert.True(Valid(save, new SavePrivacyRetentionPolicyCommand("contacts", 30, true, null)));
        Assert.False(Valid(save, new SavePrivacyRetentionPolicyCommand("contacts", 0, true, null)));
        Assert.False(Valid(save, new SavePrivacyRetentionPolicyCommand("contacts", null, true, null)));
        Assert.False(Valid(save, new SavePrivacyRetentionPolicyCommand("contacts", 30, true, Long(2001))));

        var run = new RunPrivacyRetentionCommandValidator();
        Assert.True(Valid(run, new RunPrivacyRetentionCommand(true, null)));
        Assert.False(Valid(run, new RunPrivacyRetentionCommand(true, Long(121))));

        var adopt = new AdoptPrivacyRetentionSuggestionCommandValidator();
        Assert.True(Valid(adopt, new AdoptPrivacyRetentionSuggestionCommand("contacts", true, null, null)));
    }

    [Fact]
    public void RegisterValidators_CheckTheirFields()
    {
        var activity = new CreatePrivacyProcessingActivityCommandValidator();
        var ok = new CreatePrivacyProcessingActivityCommand("T", "P", "contract", OneCategory, OneCategory, null, null, null, "10y", null, null);

        Assert.True(Valid(activity, ok));
        Assert.True(Valid(activity, ok with { Status = "archived" }));
        Assert.False(Valid(activity, ok with { Status = "x" }));
        Assert.False(Valid(activity, ok with { Title = null }));
        Assert.False(Valid(activity, ok with { Purpose = null }));
        Assert.False(Valid(activity, ok with { LegalBasis = null }));
        Assert.False(Valid(activity, ok with { RetentionPeriod = null }));
        Assert.False(Valid(activity, ok with { DataCategories = null }));
        Assert.False(Valid(activity, ok with { SubjectCategories = EmptyList }));
        Assert.False(Valid(activity, ok with { TransferSafeguards = Long(500) }));

        var subprocessor = new CreatePrivacySubprocessorCommandValidator();
        var sub = new CreatePrivacySubprocessorCommand("Cloud", "Hosting", "US", null, null, null);

        Assert.True(Valid(subprocessor, sub));
        Assert.False(Valid(subprocessor, sub with { Name = null }));
        Assert.False(Valid(subprocessor, sub with { ServiceType = null }));
        Assert.False(Valid(subprocessor, sub with { CountryCode = null }));
        Assert.False(Valid(subprocessor, sub with { CountryCode = "USA" }));
        Assert.False(Valid(subprocessor, sub with { SafeguardMechanism = Long(81) }));
    }

    private static bool Valid<T>(IValidator<T> validator, T command) => validator.Validate(command).IsValid;

    private static string Long(int length) => new('x', length);
}
