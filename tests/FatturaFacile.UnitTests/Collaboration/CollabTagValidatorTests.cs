// <copyright file="CollabTagValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Collaboration;

namespace FatturaFacile.UnitTests.Collaboration;

/// <summary>The rules of a tag.</summary>
public sealed class CollabTagValidatorTests
{
    /// <summary>A new tag needs a short name and a "#rrggbb" colour.</summary>
    /// <param name="name">The name.</param>
    /// <param name="color">The colour.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("VIP", null, true)]
    [InlineData("VIP", "#A0b1C2", true)]
    [InlineData("VIP", "", true)]
    [InlineData("VIP", "red", false)]
    [InlineData("VIP", "#12345", false)]
    [InlineData("", null, false)]
    [InlineData(null, null, false)]
    public void Create_ChecksNameAndColor(string? name, string? color, bool valid) =>
        Assert.Equal(valid, new CreateTagCommandValidator().Validate(new CreateTagCommand(new CollabTagInput { Name = name, Color = color })).IsValid);

    /// <summary>A change checks only what was sent.</summary>
    [Fact]
    public void Update_ChecksOnlyTheSentMembers()
    {
        var validator = new UpdateTagCommandValidator();
        var onlyColor = JsonSerializer.Deserialize<CollabTagInput>("""{"Color":null}""")!;

        Assert.False(onlyColor.NameSent);
        Assert.True(onlyColor.ColorSent);
        Assert.True(validator.Validate(new UpdateTagCommand(Guid.NewGuid(), onlyColor)).IsValid);
        Assert.False(validator.Validate(new UpdateTagCommand(Guid.NewGuid(), new CollabTagInput { Name = null })).IsValid);
    }

    /// <summary>A tag is named by identifier or by a short name.</summary>
    [Fact]
    public void Attach_NeedsAnIdentifierOrAName()
    {
        var validator = new AttachRecordTagCommandValidator();

        Assert.True(validator.Validate(Attach(new CollabAttachTagInput(Guid.NewGuid()))).IsValid);
        Assert.True(validator.Validate(Attach(new CollabAttachTagInput(Name: "VIP"))).IsValid);
        Assert.False(validator.Validate(Attach(new CollabAttachTagInput())).IsValid);
        Assert.False(validator.Validate(Attach(new CollabAttachTagInput(Name: new string('a', 61)))).IsValid);
    }

    /// <summary>The search text of the list is limited.</summary>
    [Fact]
    public void List_LimitsTheSearchText() =>
        Assert.False(new ListTagsQueryValidator().Validate(new ListTagsQuery(new string('a', 61), new FatturaFacile.Application.Grid.GridRequest())).IsValid);

    private static AttachRecordTagCommand Attach(CollabAttachTagInput input) => new("contact", Guid.NewGuid(), input);
}
