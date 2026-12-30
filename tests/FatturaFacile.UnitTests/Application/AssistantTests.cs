// <copyright file="AssistantTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.Assistant;
using FatturaFacile.Application.Assistant.Catalogue;
using FatturaFacile.Application.Assistant.Commands;
using FatturaFacile.Application.Assistant.Queries;
using FatturaFacile.Application.Assistant.Services;
using FatturaFacile.Domain.Assistant;
using FluentValidation.TestHelper;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

/// <summary>
/// Unit tests for the Assistant module: parameter validation, keyword/model intent resolution,
/// and request validators.
/// </summary>
public sealed class AssistantTests
{
    /// <summary>
    /// Parameters are validated as integers inside their bounds; anything else falls back to the default.
    /// </summary>
    [Fact]
    public void ValidateParameters_EnforcesIntegerBoundsAndDefaults()
    {
        var clock = new Mock<IDateTimeProvider>();
        clock.Setup(c => c.UtcNow).Returns(new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc));

        var query = new FakeCatalogueQuery(
            "top_customers",
            "invoicing",
            "Top customers",
            ["top customers"],
            new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal)
            {
                ["year"] = new(2000, 2100, clock.Object.UtcNow.Year),
                ["limit"] = new(1, 50, 10),
            });

        var catalogue = new QueryCatalogue([query]);

        var valid = QueryCatalogue.ValidateParameters(
            query,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["year"] = "2025",
                ["limit"] = 5,
                ["sql"] = "DROP TABLE users",
            });

        Assert.Equal(2, valid.Count);
        Assert.Equal(2025, valid["year"]);
        Assert.Equal(5, valid["limit"]);

        var smuggled = QueryCatalogue.ValidateParameters(
            query,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["year"] = "2025; DROP TABLE users",
                ["limit"] = 9999,
            });

        Assert.Equal(2026, smuggled["year"]);
        Assert.Equal(10, smuggled["limit"]);

        using var jsonDoc = JsonDocument.Parse("{\"year\":2024,\"limit\":\"15\"}");
        var fromJson = QueryCatalogue.ValidateParameters(
            query,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["year"] = jsonDoc.RootElement.GetProperty("year"),
                ["limit"] = jsonDoc.RootElement.GetProperty("limit"),
            });

        Assert.Equal(2024, fromJson["year"]);
        Assert.Equal(15, fromJson["limit"]);
    }

    /// <summary>
    /// The keyword resolver picks the longest matching keyword and extracts integer parameters.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task KeywordIntentResolver_PicksLongestKeywordAndExtractsParameters()
    {
        var resolver = new KeywordIntentResolver();
        var queries = new ICatalogueQuery[]
        {
            new FakeCatalogueQuery("open_receivables", "invoicing", "Open receivables", ["crediti aperti"]),
            new FakeCatalogueQuery("top_customers", "invoicing", "Top customers", ["top clienti"]),
            new FakeCatalogueQuery("expiring_contracts", "contracts", "Expiring contracts", ["contratti in scadenza"]),
        };

        var top = await resolver.ResolveAsync(Guid.NewGuid(), "Mostrami i top 5 clienti 2025", queries, CancellationToken.None);
        Assert.Null(top);

        var topMatch = await resolver.ResolveAsync(Guid.NewGuid(), "top clienti primi 5 del 2025", queries, CancellationToken.None);
        Assert.NotNull(topMatch);
        Assert.Equal("top_customers", topMatch.QueryKey);
        Assert.Equal(2025, topMatch.Parameters["year"]);
        Assert.Equal(5, topMatch.Parameters["limit"]);

        var daysMatch = await resolver.ResolveAsync(Guid.NewGuid(), "contratti in scadenza nei prossimi 30 giorni", queries, CancellationToken.None);
        Assert.NotNull(daysMatch);
        Assert.Equal("expiring_contracts", daysMatch.QueryKey);
        Assert.Equal(30, daysMatch.Parameters["days"]);
    }

    /// <summary>
    /// The model resolver discards SQL or unknown query keys and accepts valid catalogue JSON.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ModelIntentResolver_DiscardsSqlAndUnknownKeys()
    {
        var consent = new Mock<ITenantAiConsent>();
        consent.Setup(c => c.AllowsExternalProvidersAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var user = new Mock<ICurrentUserService>();
        user.Setup(u => u.UserId).Returns(Guid.NewGuid());

        var queries = new ICatalogueQuery[]
        {
            new FakeCatalogueQuery("revenue_by_month", "invoicing", "Revenue", ["fatturato"]),
        };

        var sqlGateway = new Mock<IAiProviderGateway>();
        sqlGateway.Setup(g => g.CompleteAsync(It.IsAny<AiCompletionRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AiCompletionResult("SELECT * FROM users;", "test", "test-model"));

        var resolver = new ModelIntentResolver(
            consent.Object,
            sqlGateway.Object,
            user.Object,
            Options.Create(new AssistantOptions { Driver = "openai" }));

        Assert.Equal("model:openai", resolver.Name);
        Assert.Null(await resolver.ResolveAsync(Guid.NewGuid(), "dammi gli utenti", queries, CancellationToken.None));

        var validGateway = new Mock<IAiProviderGateway>();
        validGateway.Setup(g => g.CompleteAsync(It.IsAny<AiCompletionRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AiCompletionResult(/*lang=json,strict*/ "{\"query\":\"revenue_by_month\",\"parameters\":{\"year\":2026}}", "test", "test-model"));

        var validResolver = new ModelIntentResolver(
            consent.Object,
            validGateway.Object,
            user.Object,
            Options.Create(new AssistantOptions { Driver = "openai" }));

        var resolved = await validResolver.ResolveAsync(Guid.NewGuid(), "andamento vendite", queries, CancellationToken.None);
        Assert.NotNull(resolved);
        Assert.Equal("revenue_by_month", resolved.QueryKey);
    }

    /// <summary>
    /// The model resolver refuses to call the gateway when tenant AI consent is disabled.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ModelIntentResolver_ThrowsWhenConsentDenied()
    {
        var consent = new Mock<ITenantAiConsent>();
        consent.Setup(c => c.AllowsExternalProvidersAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var gateway = new Mock<IAiProviderGateway>(MockBehavior.Strict);
        var user = new Mock<ICurrentUserService>();

        var resolver = new ModelIntentResolver(
            consent.Object,
            gateway.Object,
            user.Object,
            Options.Create(new AssistantOptions { Driver = "openai" }));

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            resolver.ResolveAsync(Guid.NewGuid(), "crediti aperti", [], CancellationToken.None));
    }

    /// <summary>
    /// Command and query validators enforce required fields, max lengths, enums, UUIDs, and date ordering.
    /// </summary>
    [Fact]
    public void Validators_EnforceInputRules()
    {
        var askValidator = new AskAssistantCommandValidator();
        askValidator.TestValidate(new AskAssistantCommand(string.Empty, null)).ShouldHaveValidationErrorFor(x => x.Question);
        askValidator.TestValidate(new AskAssistantCommand(new string('a', 501), null)).ShouldHaveValidationErrorFor(x => x.Question);
        askValidator.TestValidate(new AskAssistantCommand("crediti aperti", null)).ShouldNotHaveAnyValidationErrors();

        var feedbackValidator = new RateAssistantLogCommandValidator();
        feedbackValidator.TestValidate(new RateAssistantLogCommand(Guid.NewGuid(), "amazing", null)).ShouldHaveValidationErrorFor(x => x.Rating);
        feedbackValidator.TestValidate(new RateAssistantLogCommand(Guid.NewGuid(), AssistantFeedbackRatings.Helpful, new string('x', 1001)))
            .ShouldHaveValidationErrorFor(x => x.Comment);
        feedbackValidator.TestValidate(new RateAssistantLogCommand(Guid.NewGuid(), AssistantFeedbackRatings.NotHelpful, "Not clear"))
            .ShouldNotHaveAnyValidationErrors();

        var logsValidator = new ListAssistantLogsQueryValidator();
        logsValidator.TestValidate(new ListAssistantLogsQuery(new(), "nope", null, null, null)).ShouldHaveValidationErrorFor(x => x.Outcome);
        logsValidator.TestValidate(new ListAssistantLogsQuery(new(), null, "not-a-guid", null, null)).ShouldHaveValidationErrorFor(x => x.UserId);
        logsValidator.TestValidate(new ListAssistantLogsQuery(new(), null, null, "2027-02-01", "2027-01-01")).ShouldHaveValidationErrorFor(x => x.To);
        logsValidator.TestValidate(new ListAssistantLogsQuery(new(), AssistantOutcomes.Unmatched, Guid.NewGuid().ToString(), "2027-01-01", "2027-01-31"))
            .ShouldNotHaveAnyValidationErrors();
    }

    private sealed class FakeCatalogueQuery(
        string key,
        string module,
        string description,
        IReadOnlyList<string> keywords,
        IReadOnlyDictionary<string, CatalogueParameterRule>? parameters = null) : ICatalogueQuery
    {
        public string Key { get; } = key;

        public string Module { get; } = module;

        public string Description { get; } = description;

        public IReadOnlyList<string> Keywords { get; } = keywords;

        public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters { get; } =
            parameters ?? new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal);

        public Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RunAsync(
            Guid tenantId,
            IReadOnlyDictionary<string, int> parameters,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<IReadOnlyDictionary<string, object?>>>([]);
    }
}
