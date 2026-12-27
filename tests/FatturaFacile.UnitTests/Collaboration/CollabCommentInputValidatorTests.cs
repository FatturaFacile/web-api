// <copyright file="CollabCommentInputValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Collaboration;

namespace FatturaFacile.UnitTests.Collaboration;

/// <summary>The rules of a comment.</summary>
public sealed class CollabCommentInputValidatorTests
{
    private readonly CollabCommentInputValidator _validator = new();

    /// <summary>A text with distinct mentions is accepted.</summary>
    [Fact]
    public void Accepts_ATextWithMentions() =>
        Assert.True(_validator.Validate(new CollabCommentInput("Hello", [Guid.NewGuid(), Guid.NewGuid()])).IsValid);

    /// <summary>The text is required and limited.</summary>
    /// <param name="length">The length of the text.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(5001)]
    public void Refuses_AnEmptyOrTooLongText(int length) =>
        Assert.Contains(_validator.Validate(new CollabCommentInput(new string('a', length), Mentions: null)).Errors, e => string.Equals(e.PropertyName, "body", StringComparison.Ordinal));

    /// <summary>At most twenty distinct members can be mentioned.</summary>
    [Fact]
    public void Refuses_TooManyOrRepeatedMentions()
    {
        var id = Guid.NewGuid();

        Assert.False(_validator.Validate(new CollabCommentInput("x", [id, id])).IsValid);
        Assert.False(_validator.Validate(new CollabCommentInput("x", [.. Enumerable.Range(0, 21).Select(_ => Guid.NewGuid())])).IsValid);
    }
}
