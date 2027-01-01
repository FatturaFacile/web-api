// <copyright file="SupplierPortalRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Status, address and input rules of the supplier portal.</summary>
public sealed class SupplierPortalRulesTests
{
    /// <summary>The onboarding follows its allowed moves.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The target.</param>
    /// <param name="expected">Whether allowed.</param>
    [Theory]
    [InlineData("invited", "registration_submitted", true)]
    [InlineData("invited", "approved", false)]
    [InlineData("registration_submitted", "under_review", true)]
    [InlineData("documents_required", "under_review", true)]
    [InlineData("under_review", "approved", true)]
    [InlineData("approved", "blocked", true)]
    [InlineData("approved", "rejected", false)]
    [InlineData("rejected", "under_review", true)]
    [InlineData("blocked", "under_review", true)]
    [InlineData("unknown", "approved", false)]
    public void CanMove_FollowsTheTransitions(string from, string to, bool expected) =>
        Assert.Equal(expected, SupplierPortalVocabulary.CanMove(from, to));

    /// <summary>Addresses compare without case or surrounding blanks.</summary>
    [Fact]
    public void NormalizeEmail_IgnoresCaseAndBlanks() =>
        Assert.Equal("ANNA@ACME.TEST", SupplierPortalVocabulary.NormalizeEmail(" anna@Acme.test "));

    /// <summary>A link about a subject needs the subject.</summary>
    [Fact]
    public void IssueMagicLink_NeedsTheSubjectForOtherPurposes()
    {
        var validator = new IssueMagicLinkCommandValidator();
        Assert.True(validator.Validate(new IssueMagicLinkCommand(Guid.NewGuid(), "login", SubjectId: null, Email: null)).IsValid);
        Assert.False(validator.Validate(new IssueMagicLinkCommand(Guid.NewGuid(), "rfq", SubjectId: null, Email: null)).IsValid);
        Assert.False(validator.Validate(new IssueMagicLinkCommand(Guid.NewGuid(), "other", Guid.NewGuid(), "not-an-address")).IsValid);
    }

    /// <summary>A verification needs a token, or an address with a code.</summary>
    [Fact]
    public void Verify_NeedsATokenOrAnAddressWithACode()
    {
        var validator = new VerifySupplierLoginCommandValidator();
        var client = new SupplierPortalClient(IpAddress: null, UserAgent: null);
        Assert.False(validator.Validate(new VerifySupplierLoginCommand(Email: null, Code: null, Token: null, client)).IsValid);
        Assert.True(validator.Validate(new VerifySupplierLoginCommand("a@b.test", "123456", Token: null, client)).IsValid);
    }

    /// <summary>Rejections need a reason.</summary>
    [Fact]
    public void Reviews_NeedAReasonToReject()
    {
        Assert.False(new ReviewSupplierDocumentCommandValidator().Validate(new ReviewSupplierDocumentCommand(Guid.NewGuid(), Accept: false, Reason: null)).IsValid);
        Assert.False(new ReviewProfileChangeCommandValidator().Validate(new ReviewProfileChangeCommand(Guid.NewGuid(), Approve: false, Reason: " ")).IsValid);
        Assert.False(new MoveSupplierOnboardingCommandValidator().Validate(new MoveSupplierOnboardingCommand(Guid.NewGuid(), "block", Reason: null, Notes: null)).IsValid);
        Assert.True(new MoveSupplierOnboardingCommandValidator().Validate(new MoveSupplierOnboardingCommand(Guid.NewGuid(), "approve", Reason: null, Notes: null)).IsValid);
    }
}
