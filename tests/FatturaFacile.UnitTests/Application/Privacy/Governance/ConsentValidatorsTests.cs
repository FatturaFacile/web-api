// <copyright file="ConsentValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Privacy.Governance.Consents;
using FatturaFacile.Domain.Privacy;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Privacy.Governance;

public sealed class ConsentValidatorsTests
{
    [Fact]
    public void Record_WithoutTheRequiredFields_ReportsThem()
    {
        var result = new RecordConsentCommandValidator().Validate(new RecordConsentCommand(null, null, null, null, null, null, null, null, null, null));

        Assert.Equal(["consent_granted", "policy_version", "proof_channel", "purpose_code", "subject_identifier", "subject_type"], Fields(result));
    }

    [Fact]
    public void Record_InvalidValues_AreRefused()
    {
        var result = new RecordConsentCommandValidator().Validate(Valid() with
        {
            SubjectType = "robot",
            SubjectEntityId = new string('e', 65),
            SubjectIdentifier = new string('i', 256),
            PurposeCode = "lower case",
            PolicyVersion = new string('v', 41),
            ProofChannel = "smoke",
            IpAddress = "not-an-ip",
            UserAgent = new string('u', 501),
        });

        Assert.Equal(["ip_address", "policy_version", "proof_channel", "purpose_code", "subject_entity_id", "subject_identifier", "subject_type", "user_agent"], Fields(result));
    }

    [Fact]
    public void Record_ALongPurposeCode_IsRefused() =>
        Assert.Equal(["purpose_code"], Fields(new RecordConsentCommandValidator().Validate(Valid() with { PurposeCode = new string('P', 61) })));

    [Fact]
    public void Record_AnIpv6Address_IsValid() =>
        Assert.True(new RecordConsentCommandValidator().Validate(Valid() with { IpAddress = "2001:db8::1" }).IsValid);

    [Fact]
    public void List_ValidFilters_AreValid() =>
        Assert.True(new ListConsentLedgerQueryValidator().Validate(new ListConsentLedgerQuery(GridRequest.Default, "a@b.test", "1", "P", "true", "v1")).IsValid);

    [Fact]
    public void List_InvalidFilters_AreRefused()
    {
        var result = new ListConsentLedgerQueryValidator().Validate(new ListConsentLedgerQuery(
            GridRequest.Default,
            new string('i', 256),
            new string('e', 65),
            new string('p', 61),
            "maybe",
            new string('v', 41)));

        Assert.Equal(["consent_granted", "policy_version", "purpose_code", "subject_entity_id", "subject_identifier"], Fields(result));
    }

    [Fact]
    public void Record_AValidConsent_IsValid() => Assert.True(new RecordConsentCommandValidator().Validate(Valid()).IsValid);

    private static RecordConsentCommand Valid() =>
        new(DsarSubjectTypes.Lead, "1", "jane@example.test", "NEWSLETTER", ConsentGranted: true, "v1", ConsentProofChannels.WebForm, CapturedAt: null, "10.0.0.1", "agent");

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
