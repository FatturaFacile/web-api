// <copyright file="WaiverTemplateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.UnitTests.Domain.AdventureParks;

public sealed class WaiverTemplateTests
{
    [Fact]
    public void New_KeepsTheVersionTheLocaleAndStartsEmpty()
    {
        var template = new WaiverTemplate("v1", "de");

        Assert.Equal(("v1", "de", string.Empty), (template.VersionId, template.Locale, template.Title));
        Assert.Empty(template.Paragraphs);
        Assert.Empty(template.Rules);
        Assert.Null(template.TenantId);
    }

    [Fact]
    public void AnOwnTextBelongsToACompany()
    {
        var template = new WaiverTemplate("v1", "it") { Title = "Titolo", Paragraphs = ["uno"], Rules = ["regola"] };
        var tenant = Guid.CreateVersion7();

        template.AssignTenant(tenant);

        Assert.Equal(tenant, template.TenantId);
        Assert.Equal(["uno"], template.Paragraphs);
    }

    [Theory]
    [InlineData(null, "it")]
    [InlineData(" ", "it")]
    [InlineData("v1", null)]
    [InlineData("v1", " ")]
    public void New_RequiresTheVersionAndTheLocale(string? version, string? locale) =>
        Assert.ThrowsAny<ArgumentException>(() => new WaiverTemplate(version!, locale!));
}
