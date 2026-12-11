// <copyright file="PublicProposalValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Signing;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class PublicProposalValidatorsTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("123456", true)]
    [InlineData("1234567890123", false)]
    public void Pin_IsRequiredAndShort(string? pin, bool valid) =>
        Assert.Equal(valid, new VerifyPublicQuoteAccessCommandValidator().Validate(new VerifyPublicQuoteAccessCommand("t", pin, null)).IsValid);

    [Fact]
    public void Selections_AreRequired_BoundedAndKeyedByLine()
    {
        var validator = new UpdateCustomerQuoteSelectionsCommandValidator();
        var valid = new Dictionary<string, bool>(StringComparer.Ordinal) { [Guid.NewGuid().ToString()] = true };
        var tooMany = Enumerable.Range(0, UpdateCustomerQuoteSelectionsCommandValidator.MaxSelections + 1).ToDictionary(_ => Guid.NewGuid().ToString(), _ => true, StringComparer.Ordinal);
        var badKey = new Dictionary<string, bool>(StringComparer.Ordinal) { ["not-a-line"] = true };

        Assert.True(validator.Validate(new UpdateCustomerQuoteSelectionsCommand("t", null, valid, null)).IsValid);
        Assert.True(validator.Validate(new UpdateCustomerQuoteSelectionsCommand("t", null, new Dictionary<string, bool>(StringComparer.Ordinal), null)).IsValid);
        Assert.Equal(new[] { "selections" }, Fields(validator.Validate(new UpdateCustomerQuoteSelectionsCommand("t", null, null, null))));
        Assert.Equal(new[] { "selections" }, Fields(validator.Validate(new UpdateCustomerQuoteSelectionsCommand("t", null, tooMany, null))));
        Assert.Equal(new[] { "selections.not-a-line" }, Fields(validator.Validate(new UpdateCustomerQuoteSelectionsCommand("t", null, badKey, null))));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("no", false)]
    [InlineData("yes", true)]
    public void Rejection_NeedsAReasonOfAFewCharacters(string? reason, bool valid) =>
        Assert.Equal(valid, new RejectPublicQuoteCommandValidator().Validate(new RejectPublicQuoteCommand("t", null, reason, null)).IsValid);

    [Fact]
    public void Rejection_ReasonIsBounded()
    {
        var validator = new RejectPublicQuoteCommandValidator();

        Assert.True(validator.Validate(new RejectPublicQuoteCommand("t", null, new string('x', RejectPublicQuoteCommandValidator.ReasonMaxLength), null)).IsValid);
        Assert.False(validator.Validate(new RejectPublicQuoteCommand("t", null, new string('x', RejectPublicQuoteCommandValidator.ReasonMaxLength + 1), null)).IsValid);
    }

    [Fact]
    public void Comment_NeedsABody_AndBoundsTheTextAndTheName()
    {
        var validator = new PostPublicQuoteCommentCommandValidator();

        Assert.True(validator.Validate(new PostPublicQuoteCommentCommand("t", null, "Hello", null, "Jane", null)).IsValid);
        Assert.Equal(new[] { "body" }, Fields(validator.Validate(new PostPublicQuoteCommentCommand("t", null, null, null, null, null))));
        Assert.Equal(new[] { "body" }, Fields(validator.Validate(new PostPublicQuoteCommentCommand("t", null, new string('x', PostPublicQuoteCommentCommandValidator.BodyMaxLength + 1), null, null, null))));
        Assert.Equal(new[] { "author_name" }, Fields(validator.Validate(new PostPublicQuoteCommentCommand("t", null, "Hello", null, new string('x', PostPublicQuoteCommentCommandValidator.AuthorMaxLength + 1), null))));
    }

    [Fact]
    public void Signature_NeedsTheSignerAndTheConsent()
    {
        var validator = new InitiateQuoteSignatureCommandValidator();

        Assert.True(validator.Validate(Initiate()).IsValid);
        Assert.True(validator.Validate(Initiate(role: "Buyer", email: "buyer@acme.test", phone: "+41790000000", channel: "sms")).IsValid);
        Assert.Equal(new[] { "signer_name" }, Fields(validator.Validate(Initiate(name: null))));
        Assert.Equal(new[] { "signer_name" }, Fields(validator.Validate(Initiate(name: new string('x', 191)))));
        Assert.Equal(new[] { "signer_role" }, Fields(validator.Validate(Initiate(role: new string('x', 121)))));
        Assert.Equal(new[] { "signer_email" }, Fields(validator.Validate(Initiate(email: "not-an-email"))));
        Assert.Equal(new[] { "signer_email" }, Fields(validator.Validate(Initiate(email: new string('x', 185) + "@a.test"))));
        Assert.Equal(new[] { "signer_phone" }, Fields(validator.Validate(Initiate(phone: new string('1', 41)))));
        Assert.Equal(new[] { "otp_channel" }, Fields(validator.Validate(Initiate(channel: "pigeon"))));
        Assert.Equal(new[] { "consent" }, Fields(validator.Validate(Initiate(consent: null))));
        Assert.Equal(new[] { "consent" }, Fields(validator.Validate(Initiate(consent: false))));
    }

    [Theory]
    [InlineData(null, "123456", false)]
    [InlineData("not-a-guid", "123456", false)]
    [InlineData("0b1f4d52-0000-4000-8000-000000000001", null, false)]
    [InlineData("0b1f4d52-0000-4000-8000-000000000001", "12345", false)]
    [InlineData("0b1f4d52-0000-4000-8000-000000000001", "12a456", false)]
    [InlineData("0b1f4d52-0000-4000-8000-000000000001", "123456", true)]
    public void Completion_NeedsTheEnvelopeAndASixDigitCode(string? envelope, string? otp, bool valid) =>
        Assert.Equal(valid, new CompleteQuoteSignatureCommandValidator().Validate(new CompleteQuoteSignatureCommand("t", null, envelope, otp, null, null)).IsValid);

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];

    private static InitiateQuoteSignatureCommand Initiate(string? name = "Jane Buyer", string? role = null, string? email = null, string? phone = null, string? channel = null, bool? consent = true) =>
        new("t", null, name, role, email, phone, channel, consent, null, null);
}
