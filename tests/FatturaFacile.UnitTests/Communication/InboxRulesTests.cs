// <copyright file="InboxRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Communication;

namespace FatturaFacile.UnitTests.Communication;

/// <summary>The signature of the inbound e-mail webhook and the shapes of the inbox requests.</summary>
public sealed class InboxRulesTests
{
    private const string Secret = "secret";

    private static readonly byte[] Body = Encoding.UTF8.GetBytes("{}");

    private static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1_000_000);

    /// <summary>A recent call with the right signature is accepted, whatever the case of the hex.</summary>
    [Fact]
    public void Signature_Valid()
    {
        var signature = InboundEmailSignature.Compute(Secret, "1000000", Body);

        Assert.True(InboundEmailSignature.IsValid(Secret, "1000000", signature.ToUpperInvariant(), Body, Now));
    }

    /// <summary>A wrong secret, an old or malformed time and a changed body are refused.</summary>
    [Fact]
    public void Signature_Invalid()
    {
        var signature = InboundEmailSignature.Compute(Secret, "1000000", Body);

        Assert.False(InboundEmailSignature.IsValid("other", "1000000", signature, Body, Now));
        Assert.False(InboundEmailSignature.IsValid(string.Empty, "1000000", signature, Body, Now));
        Assert.False(InboundEmailSignature.IsValid(Secret, "1000000", signature, Body, Now.AddMinutes(6)));
        Assert.False(InboundEmailSignature.IsValid(Secret, "-1", signature, Body, Now));
        Assert.False(InboundEmailSignature.IsValid(Secret, null, signature, Body, Now));
        Assert.False(InboundEmailSignature.IsValid(Secret, "1000000", null, Body, Now));
        Assert.False(InboundEmailSignature.IsValid(Secret, "1000000", signature, Encoding.UTF8.GetBytes("[]"), Now));
    }

    /// <summary>The filters of the conversation list are checked.</summary>
    [Fact]
    public void ListFilters_AreChecked()
    {
        var validator = new ListConversationsQueryValidator();

        Assert.True(validator.Validate(new ListConversationsQuery(new(), "open", "email", "none", "1")).IsValid);
        Assert.Equal(4, validator.Validate(new ListConversationsQuery(new(), "new", "fax", "me", "maybe")).Errors.Count);
        Assert.True(ListConversationsQueryValidator.IsTrue("true"));
        Assert.False(ListConversationsQueryValidator.IsTrue("0"));
    }

    /// <summary>The webhook body needs a sender address and a text.</summary>
    [Fact]
    public void WebhookBody_IsChecked()
    {
        var validator = new InboundEmailPayloadValidator();

        Assert.True(validator.Validate(new InboundEmailPayload { From = "a@example.com", Text = "Hello" }).IsValid);
        Assert.Equal(2, validator.Validate(new InboundEmailPayload { From = "nobody", Text = " " }).Errors.Count);
    }
}
