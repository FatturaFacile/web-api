// <copyright file="ScriptedAiDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Orchestration;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A provider driver the tests script: it records the calls and answers with an echo (chat) or a keyword vector (embedding) unless a
/// test replaces the behaviour.
/// </summary>
public sealed class ScriptedAiDriver : IAiProviderDriver
{
    private static readonly string[] Keywords = ["invoice", "customer", "payroll"];

    private readonly Lock _gate = new();
    private readonly List<(ProviderEndpoint Endpoint, AiPrompt Prompt)> _chatCalls = [];
    private readonly List<(ProviderEndpoint Endpoint, IReadOnlyList<string> Texts)> _embedCalls = [];

    public IList<(ProviderEndpoint Endpoint, AiPrompt Prompt)> ChatCalls => _chatCalls;

    public IList<(ProviderEndpoint Endpoint, IReadOnlyList<string> Texts)> EmbedCalls => _embedCalls;

    public Func<ProviderEndpoint, AiPrompt, ProviderResponse> Chat { get; set; } = Echo;

    public Func<ProviderEndpoint, IReadOnlyList<string>, ProviderResponse> Embed { get; set; } = KeywordVectors;

    public static ProviderResponse Echo(ProviderEndpoint endpoint, AiPrompt prompt) =>
        new("echo: " + prompt.UserPrompt, 100, 50, []);

    public static ProviderResponse KeywordVectors(ProviderEndpoint endpoint, IReadOnlyList<string> texts) =>
        new(string.Empty, texts.Sum(t => t.Length) / 4, 0, [.. texts.Select(Vector)]);

    public static IReadOnlyList<double> Vector(string text) =>
        [.. Keywords.Select(keyword => text.Contains(keyword, StringComparison.OrdinalIgnoreCase) ? 1.0 : 0.0), 0.1];

    public void Reset()
    {
        lock (_gate)
        {
            ChatCalls.Clear();
            EmbedCalls.Clear();
            Chat = Echo;
            Embed = KeywordVectors;
        }
    }

    public Task<ProviderResponse> ChatAsync(ProviderEndpoint endpoint, AiPrompt prompt, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            ChatCalls.Add((endpoint, prompt));
        }

        return Task.FromResult(Chat(endpoint, prompt));
    }

    public Task<ProviderResponse> EmbedAsync(ProviderEndpoint endpoint, IReadOnlyList<string> texts, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            EmbedCalls.Add((endpoint, texts));
        }

        return Task.FromResult(Embed(endpoint, texts));
    }
}
