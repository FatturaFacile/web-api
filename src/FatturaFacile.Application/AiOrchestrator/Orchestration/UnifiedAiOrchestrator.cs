// <copyright file="UnifiedAiOrchestrator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Globalization;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Privacy;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// Routes a task of a company to a model (Laravel "UnifiedAiOrchestrator"), in this order: the active routing policy of the
/// capability (none: 404); the data residency mode (a primary provider it does not allow stops the call, a fallback it does not allow
/// is dropped); the monthly budget (when it is spent and the primary is hosted, the call degrades to a local model if the policy allows
/// it, otherwise it stops with 402); the privacy guardrail before a hosted call, with the answer restored afterwards; the call, which
/// moves to the fallback on a transient failure. Every outcome, the stopped ones included, is written to the telemetry. The answer
/// cache of the Laravel service is not ported.
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="driver">The provider driver.</param>
/// <param name="endpoints">The endpoint resolver.</param>
/// <param name="budget">The budget guard.</param>
/// <param name="telemetry">The telemetry recorder.</param>
public sealed class UnifiedAiOrchestrator(
    IRepository<TenantAiProviderRouting> policies,
    IAiProviderDriver driver,
    RoutingEndpoints endpoints,
    BudgetGuard budget,
    TelemetryRecorder telemetry)
    : IUnifiedAiOrchestrator
{
    /// <inheritdoc/>
    public Task<AiOrchestrationResult> GenerateTextAsync(string capability, AiPrompt prompt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(capability);
        ArgumentNullException.ThrowIfNull(prompt);
        EnsureChatInput(capability, prompt);
        return ExecuteAsync(capability, prompt, texts: null, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<AiOrchestrationResult> GenerateEmbeddingsAsync(IReadOnlyList<string> texts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(texts);
        var kept = texts.Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
        return kept.Count == 0
            ? throw AiOrchestratorErrors.EmbeddingInput()
            : ExecuteAsync(TaskCapabilities.TextEmbeddingsRag, new AiPrompt(string.Empty), kept, cancellationToken);
    }

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static void EnsureChatInput(string capability, AiPrompt prompt)
    {
        if (TaskCapabilities.IsEmbedding(capability))
        {
            throw AiOrchestratorErrors.NotSupported(capability, "chat");
        }

        if (TaskCapabilities.NeedsVision(capability) && prompt.Attachments.Count == 0)
        {
            throw AiOrchestratorErrors.VisionInput();
        }
    }

    private static string StatusOf(bool degraded, bool isFallback) => (degraded, isFallback) switch
    {
        (true, _) => InvocationStatuses.DegradedLocal,
        (false, true) => InvocationStatuses.FallbackSuccess,
        _ => InvocationStatuses.Success,
    };

    private static IReadOnlyList<string> ScrubTexts(IReadOnlyList<string> texts, PiiRedactionVault vault, bool scrub) =>
        scrub ? [.. texts.Select(text => AiPrivacyGuardrail.Redact(text, vault))] : texts;

    private static AiPrompt Scrub(AiPrompt prompt, PiiRedactionVault vault)
    {
        string Redact(string text) => AiPrivacyGuardrail.Redact(text, vault, prompt.KnownEntities);
        return prompt.WithText(
            Redact(prompt.UserPrompt),
            prompt.System is null ? null : Redact(prompt.System),
            [.. prompt.Turns.Select(turn => new AiTurn(turn.Role, Redact(turn.Content)))]);
    }

    private async Task<AiOrchestrationResult> ExecuteAsync(string capability, AiPrompt prompt, IReadOnlyList<string>? texts, CancellationToken cancellationToken)
    {
        var active = await policies.ListAsync(p => p.IsActive, cancellationToken).ConfigureAwait(false);
        var policy = active.FirstOrDefault(p => string.Equals(p.TaskCapability, capability, StringComparison.Ordinal))
            ?? throw AiOrchestratorErrors.PolicyMissing(capability);
        var primary = endpoints.Primary(policy);
        var mode = policy.DataResidencyMode;
        if (!DataResidencyModes.Allows(mode, primary.Provider, policy.EndpointBaseUrl))
        {
            await StoppedAsync(capability, primary, policy, InvocationStatuses.BlockedResidency, "residency_blocked", cancellationToken).ConfigureAwait(false);
            throw AiOrchestratorErrors.Residency(primary.Provider, mode);
        }

        var attempts = new List<(ProviderEndpoint Endpoint, bool IsFallback)> { (primary, false) };
        var fallback = endpoints.Fallback(policy);
        if (fallback is not null && DataResidencyModes.Allows(mode, fallback.Provider, policy.FallbackEndpointBaseUrl))
        {
            attempts.Add((fallback, true));
        }

        var degraded = false;
        var exceeded = attempts.Exists(a => OrchestratorProviders.IsCloud(a.Endpoint.Provider))
            && await budget.IsExceededAsync(policy.BudgetCurrency, policy.MonthlyTokenBudgetCapAmount, cancellationToken).ConfigureAwait(false);
        if (exceeded && OrchestratorProviders.IsCloud(primary.Provider))
        {
            var local = policy.DegradeToLocalOnBudgetExceeded ? endpoints.LocalFor(capability, policy, active) : null;
            if (local is null)
            {
                await StoppedAsync(capability, primary, policy, InvocationStatuses.BlockedBudget, "budget_exceeded", cancellationToken).ConfigureAwait(false);
                var spent = await budget.MonthSpendAsync(policy.BudgetCurrency, cancellationToken).ConfigureAwait(false);
                throw AiOrchestratorErrors.Budget(Amount(spent), Amount(policy.MonthlyTokenBudgetCapAmount ?? 0m), policy.BudgetCurrency);
            }

            attempts = [(local, false)];
            degraded = true;
        }
        else if (exceeded)
        {
            // A local primary costs nothing: it keeps serving, the hosted fallback is what the budget closes.
            attempts = [.. attempts.Where(a => OrchestratorProviders.IsLocal(a.Endpoint.Provider))];
        }

        var call = new Call(capability, policy, prompt, texts, degraded);
        return await RunAsync(call, attempts, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AiOrchestrationResult> RunAsync(Call call, List<(ProviderEndpoint Endpoint, bool IsFallback)> attempts, CancellationToken cancellationToken)
    {
        ServiceUnavailableException? lastTransient = null;
        var lastEndpoint = attempts[0].Endpoint;
        foreach (var (endpoint, isFallback) in attempts)
        {
            try
            {
                return await AttemptAsync(call, endpoint, isFallback, cancellationToken).ConfigureAwait(false);
            }
            catch (ServiceUnavailableException transient)
            {
                lastTransient = transient;
                lastEndpoint = endpoint;
            }
            catch (UpstreamFailureException failure)
            {
                await StoppedAsync(call.Capability, endpoint, call.Policy, InvocationStatuses.Failed, failure.Code, cancellationToken).ConfigureAwait(false);
                throw;
            }
        }

        // The loop only ends here when every candidate failed with a transient error, so there is at least one.
        var exception = lastTransient!;
        await StoppedAsync(call.Capability, lastEndpoint, call.Policy, InvocationStatuses.Failed, exception.Code, cancellationToken).ConfigureAwait(false);
        throw exception;
    }

    private async Task<AiOrchestrationResult> AttemptAsync(Call call, ProviderEndpoint endpoint, bool isFallback, CancellationToken cancellationToken)
    {
        var (capability, policy, prompt, texts, degraded) = call;
        var vault = new PiiRedactionVault();
        var scrub = OrchestratorProviders.IsCloud(endpoint.Provider) && policy.EnablePiiScrubbingBeforeCloudCall;
        var status = StatusOf(degraded, isFallback);
        var watch = Stopwatch.StartNew();
        var outgoing = scrub ? Scrub(prompt, vault) : prompt;
        var response = texts is null
            ? await driver.ChatAsync(endpoint, outgoing, cancellationToken).ConfigureAwait(false)
            : await driver.EmbedAsync(endpoint, ScrubTexts(texts, vault, scrub), cancellationToken).ConfigureAwait(false);
        watch.Stop();
        var latency = (int)watch.ElapsedMilliseconds;
        var cost = CostEstimator.Estimate(endpoint.Provider, endpoint.Model, response.InputTokens, response.OutputTokens, policy.BudgetCurrency);
        await telemetry.RecordAsync(
            new InvocationRecord(capability, endpoint.Provider, endpoint.Model, status, policy.BudgetCurrency)
            {
                InputTokens = response.InputTokens,
                OutputTokens = response.OutputTokens,
                Cost = cost,
                LatencyMs = latency,
                PiiRedacted = vault.RedactedCount,
                Fallback = isFallback,
            },
            cancellationToken).ConfigureAwait(false);
        return new AiOrchestrationResult(
            AiPrivacyGuardrail.Rehydrate(response.Content, vault),
            endpoint.Provider,
            endpoint.Model,
            response.InputTokens,
            response.OutputTokens,
            CostEstimator.Format(cost),
            policy.BudgetCurrency,
            latency,
            vault.RedactedCount,
            CacheHit: false,
            status,
            isFallback,
            response.Embeddings);
    }

    private Task StoppedAsync(string capability, ProviderEndpoint endpoint, TenantAiProviderRouting policy, string status, string errorCode, CancellationToken cancellationToken) =>
        telemetry.RecordAsync(new InvocationRecord(capability, endpoint.Provider, endpoint.Model, status, policy.BudgetCurrency) { ErrorCode = errorCode }, cancellationToken);

    private sealed record Call(string Capability, TenantAiProviderRouting Policy, AiPrompt Prompt, IReadOnlyList<string>? Texts, bool Degraded);
}
