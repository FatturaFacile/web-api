// <copyright file="AcademyHelpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Academy.Help;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Academy;

public sealed class AcademyHelpTests
{
    [Theory]
    [InlineData("/sales/invoices/", "/sales/invoices")]
    [InlineData("sales/invoices?page=2#top", "/sales/invoices")]
    [InlineData("https://app.test/sales/invoices", "/sales/invoices")]
    [InlineData("//app.test/sales", "/sales")]
    [InlineData("https://app.test", "/")]
    [InlineData("/redirect/http://x", "/redirect/http://x")]
    public void Normalise_KeepsThePath(string route, string expected) => Assert.Equal(expected, HelpRouteMatcher.Normalise(route));

    [Theory]
    [InlineData("/invoices/:id", "/invoices/42", 1)]
    [InlineData("/invoices/new", "/invoices/new", 2)]
    [InlineData("/invoices", "/orders", -1)]
    [InlineData("/invoices", "/invoices/42", -1)]
    [InlineData("/invoices/*", "/invoices/42/edit", 1)]
    [InlineData("/invoices/*", "/", -1)]
    [InlineData("/a/b/*", "/a", -1)]
    [InlineData("/*", "/anything/at/all", 0)]
    [InlineData("/", "/", 1)]
    public void Score_CountsTheLiteralSegments(string pattern, string path, int expected) => Assert.Equal(expected, HelpRouteMatcher.Score(pattern, path));

    [Fact]
    public async Task TheMostSpecificPatternWins_ATenantArticleBeatsASharedOne_OnlyWhenItMatches()
    {
        var harness = new AcademyHarness();
        var articles = new InMemoryRepository<ContextualHelpArticle>(
            Article("/*", "en"),
            Article("/invoices/:id", "en"),
            Article("/invoices/new", "en"),
            Article("/elsewhere", "en", harness.Tenant.Id));
        var handler = new GetContextualHelpQueryHandler(harness.Learner, articles);

        var specific = await handler.Handle(new GetContextualHelpQuery("/invoices/new", "en"), default);
        Assert.Equal("/invoices/new", specific.RoutePattern);
        Assert.Equal("tip", specific.FieldTooltips["field"]);

        articles.Items.Add(Article("/invoices/*", "en", harness.Tenant.Id));
        var own = await handler.Handle(new GetContextualHelpQuery("/invoices/new", "en"), default);

        Assert.Equal("/invoices/*", own.RoutePattern);
    }

    [Fact]
    public async Task TheLanguageFallsBackAndTheServedOneIsReported()
    {
        var harness = new AcademyHarness();
        var handler = new GetContextualHelpQueryHandler(harness.Learner, new InMemoryRepository<ContextualHelpArticle>(Article("/a", "it-IT"), Article("/b", "en")));

        var italian = await handler.Handle(new GetContextualHelpQuery("/a", "it-CH"), default);
        var english = await handler.Handle(new GetContextualHelpQuery("/b", "de"), default);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetContextualHelpQuery("/c", "en"), default));

        Assert.Equal("it-IT", italian.Locale);
        Assert.Equal("en", english.Locale);
        Assert.Equal(AcademyErrors.HelpNotFound, missing.Code);
    }

    [Theory]
    [InlineData("/a", null, true)]
    [InlineData(null, null, false)]
    [InlineData("  ", null, false)]
    [InlineData("/a", "es", false)]
    public void Validator_NeedsARouteAndAKnownLanguage(string? route, string? locale, bool valid) =>
        Assert.Equal(valid, new GetContextualHelpQueryValidator().Validate(new GetContextualHelpQuery(route, locale)).IsValid);

    [Fact]
    public void Validator_LimitsTheRouteLength()
    {
        var result = new GetContextualHelpQueryValidator().Validate(new GetContextualHelpQuery(new string('a', 256), null));

        Assert.Equal("route", Assert.Single(result.Errors).PropertyName);
    }

    private static ContextualHelpArticle Article(string pattern, string locale, Guid? tenantId = null)
    {
        var article = new ContextualHelpArticle(pattern, locale);
        article.AssignTenant(tenantId);
        article.Write("Title", "Body", new Dictionary<string, string>(StringComparer.Ordinal) { ["field"] = "tip" });
        return article;
    }
}
