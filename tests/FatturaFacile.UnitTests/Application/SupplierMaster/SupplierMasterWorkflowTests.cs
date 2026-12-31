// <copyright file="SupplierMasterWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierMaster;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.SupplierMaster;

/// <summary>The master data, certificate, onboarding, override and policy handlers.</summary>
public sealed class SupplierMasterWorkflowTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    /// <summary>Italian master data is normalised, replaces its addresses and contacts and drives the supplier.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profile_IsSavedAndReplaced()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierProfileInput
        {
            CountryCode = "IT",
            LegalName = " Acme Srl ",
            SupplierType = "goods",
            PartitaIva = "IT00743110157",
            SdiCode = "abc1234",
            QualificationStatus = "qualified",
            Currency = "EUR",
            Addresses = [new ProfileAddressInput { AddressType = "headquarters", Street = "Via 1", PostalCode = "20100", City = "Milano", CountryCode = "it", IsPrimary = true }],
            Contacts = [new ProfileContactInput { ContactType = "commercial", Name = "Anna", Email = " " }],
        };

        var saved = await _harness.Send(new SaveSupplierProfileCommand(supplier.Id, input));
        var replaced = await _harness.Send(new SaveSupplierProfileCommand(supplier.Id, input with { Addresses = [], Contacts = null }));
        var shown = await _harness.Send(new GetSupplierProfileQuery(supplier.Id));

        Assert.Equal("IT00743110157", saved.VatNumber);
        Assert.Equal("qualified", saved.MasterStatus);
        Assert.Equal("IT", Assert.Single(saved.Addresses).CountryCode);
        Assert.Null(Assert.Single(saved.Contacts).Email);
        Assert.Empty(replaced.Addresses);
        Assert.Single(shown.Contacts);
        Assert.Single(_harness.Repository<SupplierMasterProfile>().Items);
    }

    /// <summary>A certificate is added with its default validity, verified, edited back to pending and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificates_FollowTheirLifecycle()
    {
        var supplier = _harness.AddSupplier();
        var input = new CertificationInput { DocumentType = "betreibungsauszug", IssuedAt = new DateOnly(2026, 11, 1), CountryCode = "ch" };

        var added = await _harness.Send(new AddCertificationCommand(supplier.Id, input));
        var verified = await _harness.Send(new VerifyCertificationCommand(added.Id, "verified"));
        var edited = await _harness.Send(new UpdateCertificationCommand(added.Id, new CertificationInput { ExpiresAt = new DateOnly(2028, 1, 1), DocumentType = "custom" }));
        var vault = await _harness.Send(new GetSupplierCertificationsQuery(supplier.Id));
        await _harness.Service<IRequestHandler<RemoveCertificationCommand>>().Handle(new RemoveCertificationCommand(added.Id), CancellationToken.None);

        Assert.Equal(new DateOnly(2027, 2, 1), added.ExpiresAt);
        Assert.Equal("verified", verified.VerificationStatus);
        Assert.Equal("pending", edited.VerificationStatus);
        Assert.Equal("custom", edited.DocumentType);
        Assert.Single(vault.Data);
        Assert.Empty(_harness.Repository<SupplierDocument>().Items);
    }

    /// <summary>A certificate that does not exist is reported as missing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UnknownRecords_AreNotFound()
    {
        var certificate = await Assert.ThrowsAsync<EntityNotFoundException>(async () => _ = await _harness.Send(new VerifyCertificationCommand(Guid.NewGuid(), "verified")));
        var onboarding = await Assert.ThrowsAsync<EntityNotFoundException>(async () => _ = await _harness.Send(new SubmitOnboardingCommand(Guid.NewGuid())));
        AddOwner();
        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(async () => _ = await _harness.Send(new RevokePoOverrideCommand(Guid.NewGuid())));

        Assert.Equal("supplier_certification_not_found", certificate.Code);
        Assert.Equal("supplier_onboarding_not_found", onboarding.Code);
        Assert.Equal("supplier_override_not_found", exception.Code);
    }

    /// <summary>An onboarding can be rejected only by a compliance role, and then edited and submitted again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Onboarding_CanBeRejected()
    {
        var supplier = _harness.AddSupplier();
        var none = await _harness.Send(new GetOnboardingQuery(supplier.Id));
        var started = await _harness.Send(new StartOnboardingCommand(supplier.Id));
        var again = await _harness.Send(new StartOnboardingCommand(supplier.Id));
        var id = started.Id;
        var unknown = await Record.ExceptionAsync(async () => _ = await _harness.Send(new SaveOnboardingAnswersCommand(id, [new AnswerInput(Guid.NewGuid(), null, null)])));
        var answers = EsgCatalog.Questions.Select(q => new AnswerInput(q.Id, Value(q), null)).ToList();
        _ = await _harness.Send(new SaveOnboardingAnswersCommand(id, answers));
        var withoutEvidence = await Record.ExceptionAsync(async () => _ = await _harness.Send(new SubmitOnboardingCommand(id)));
        var evidenced = answers.ConvertAll(a => a with { EvidenceAttachmentId = Guid.NewGuid() });
        _ = await _harness.Send(new SaveOnboardingAnswersCommand(id, evidenced));
        var undecided = await Record.ExceptionAsync(async () => _ = await _harness.Send(new DecideOnboardingCommand(id, "approve", null, null, null)));
        _ = await _harness.Send(new SubmitOnboardingCommand(id));
        var frozen = await Record.ExceptionAsync(async () => _ = await _harness.Send(new SaveOnboardingAnswersCommand(id, evidenced)));
        AddOwner();
        var rejected = await _harness.Send(new DecideOnboardingCommand(id, "reject", "Missing proof", "127.0.0.1", "test"));
        var reopened = await _harness.Send(new SaveOnboardingAnswersCommand(id, evidenced));

        Assert.Null(none);
        Assert.Equal(started.Id, again.Id);
        Assert.NotNull(unknown);
        Assert.NotNull(withoutEvidence);
        Assert.NotNull(undecided);
        Assert.NotNull(frozen);
        Assert.Equal("rejected", rejected.Status);
        Assert.Equal("in_progress", reopened.Status);
        Assert.Equal(SupplierQualificationStatuses.Prospect, supplier.QualificationStatus);
    }

    /// <summary>Only compliance roles decide, override and configure; an override is granted and revoked once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Overrides_NeedARoleAndAreRevokedOnce()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddMember(_harness.ActingUser);
        var refused = await Record.ExceptionAsync(async () => _ = await _harness.Send(new GrantPoOverrideCommand(supplier.Id, ["create"], "Urgent spare part", null)));
        _harness.Repository<TenantMembership>().Items.Clear();
        AddOwner();
        var past = await Record.ExceptionAsync(async () => _ = await _harness.Send(new GrantPoOverrideCommand(supplier.Id, ["create"], "Urgent spare part", _harness.Today.AddDays(-1))));
        var granted = await _harness.Send(new GrantPoOverrideCommand(supplier.Id, ["create", "issue"], " Urgent spare part ", _harness.Today.AddDays(5)));
        var revoked = await _harness.Send(new RevokePoOverrideCommand(granted.Id));
        var twice = await _harness.Send(new RevokePoOverrideCommand(granted.Id));
        var listed = await _harness.Send(new ListPoOverridesQuery(supplier.Id));
        var eligibility = await _harness.Send(new GetPoEligibilityQuery(supplier.Id, null));

        Assert.IsType<ForbiddenAccessException>(refused);
        Assert.NotNull(past);
        Assert.True(granted.Active);
        Assert.Equal("Urgent spare part", granted.Reason);
        Assert.False(revoked.Active);
        Assert.Equal(revoked.RevokedAt, twice.RevokedAt);
        Assert.Single(listed);
        Assert.Equal(SupplierMasterRules.IssueStage, eligibility.Stage);
    }

    /// <summary>The policy defaults apply until it is saved, and saving keeps one row.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreSavedOnce()
    {
        AddOwner();
        var defaults = await _harness.Send(new GetRatingSettingsQuery());
        var input = Policy();

        _ = await _harness.Send(new UpdateRatingSettingsCommand(input));
        var saved = await _harness.Send(new UpdateRatingSettingsCommand(input with { BlockModePayment = "block", AlertDays = [0, 30, 30] }));

        Assert.Equal("warn", defaults.BlockModeCreate);
        Assert.Equal("block", saved.BlockModePayment);
        Assert.Single(_harness.Repository<SupplierRatingSettings>().Items);
        Assert.Equal("30,0", _harness.Repository<SupplierRatingSettings>().Items[0].AlertDays);
    }

    /// <summary>The validators refuse unbalanced weights, unordered tiers, short reasons and wrong identifiers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validators_RefuseWrongInput()
    {
        var policy = await _harness.ValidateAsync(new UpdateRatingSettingsCommand(Policy() with { WeightOtif = 90, TierAThreshold = 10 }));
        var reason = await _harness.ValidateAsync(new GrantPoOverrideCommand(Guid.NewGuid(), ["create", "create"], "short", null));
        var profile = await _harness.ValidateAsync(new SaveSupplierProfileCommand(
            Guid.NewGuid(),
            new SupplierProfileInput { CountryCode = "CH", LegalName = "x", SupplierType = "goods", UidNumber = "CHE-1", Iban = "1", WithholdingEnabled = true }));

        Assert.Contains("weight_otif", policy.Keys);
        Assert.Contains("tier_a_threshold", policy.Keys);
        Assert.Contains("actions", reason.Keys);
        Assert.Contains("reason", reason.Keys);
        Assert.NotEmpty(profile);
    }

    /// <summary>Identifiers are checked and normalised by type.</summary>
    /// <param name="type">The identifier type.</param>
    /// <param name="value">The value.</param>
    /// <param name="valid">Whether it is valid.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("uid", "CHE-116.281.710", true)]
    [InlineData("iban", "CH9300762011623852957", true)]
    [InlineData("iban", "CH00", false)]
    [InlineData("partita_iva", "00743110157", true)]
    [InlineData("codice_fiscale", "00743110157", true)]
    [InlineData("sdi_code", "abc1234", true)]
    [InlineData("sdi_code", "a", false)]
    public async Task Identifiers_AreChecked(string type, string value, bool valid)
    {
        var result = await new ValidateIdentifierQueryHandler().Handle(new ValidateIdentifierQuery(type, value), CancellationToken.None);

        Assert.Equal(valid, result["valid"]);
        Assert.Equal(type, result["type"]);
    }

    /// <inheritdoc/>
    public void Dispose() => _harness.Dispose();

    private static RatingSettingsInput Policy() => new()
    {
        WeightOtif = 35,
        WeightQuality = 30,
        WeightPrice = 15,
        WeightCompliance = 20,
        MinimumScore = 50m,
        TierAThreshold = 90,
        TierBThreshold = 75,
        TierCThreshold = 60,
        BlockModeCreate = "warn",
        BlockModeApprove = "warn",
        BlockModeIssue = "warn",
        BlockOnCertifications = true,
        BlockOnRating = true,
        BlockOnStatus = true,
        AlertDays = [30, 15, 0],
        OtifToleranceDays = 0,
        OtifTolerancePercent = 0m,
        EvaluationMonths = 12,
    };

    private static JsonElement Value(EsgQuestion question)
    {
        object value = question.QuestionType switch
        {
            "single_choice" => question.Options![0].Value,
            "multiple_choice" => new[] { question.Options![0].Value },
            "numeric" => 1,
            _ => true,
        };
        return JsonSerializer.SerializeToElement(value);
    }

    private void AddOwner() =>
        _harness.Repository<TenantMembership>().Items.Add(new TenantMembership(_harness.Tenant, _harness.ActingUser, TenantRoles.Owner));
}
