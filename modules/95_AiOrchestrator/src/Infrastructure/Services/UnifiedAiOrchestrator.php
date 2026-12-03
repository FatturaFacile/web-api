<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Services;

use Modules\AiOrchestrator\Domain\Contracts\IAiPrivacyGuardrailMiddleware;
use Modules\AiOrchestrator\Domain\Contracts\IUnifiedAiOrchestrator;
use Modules\AiOrchestrator\Domain\Enums\InvocationStatus;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Domain\Exceptions\DataResidencyViolationException;
use Modules\AiOrchestrator\Domain\Exceptions\ProviderFailedException;
use Modules\AiOrchestrator\Domain\Exceptions\ProviderTransientException;
use Modules\AiOrchestrator\Domain\Exceptions\TenantAiBudgetExceededException;
use Modules\AiOrchestrator\Domain\Services\CostEstimator;
use Modules\AiOrchestrator\Domain\Services\PiiRedactionVault;
use Modules\AiOrchestrator\Domain\ValueObjects\AiOrchestrationResult;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderResponse;
use Modules\AiOrchestrator\Models\TenantAiProviderRouting;

/**
 * Routes a task of a company to a model, in this order:
 *
 *  1. the active routing policy of the capability (none: error);
 *  2. data residency: a primary provider the mode does not allow stops the call (BlockedResidency); a fallback it does not allow is dropped;
 *  3. monthly budget: when the spend reached the cap and the primary is a cloud provider, the call degrades to a local model
 *     (DegradedLocal) if the policy allows it and a local endpoint exists, otherwise it stops with TenantAiBudgetExceededException;
 *  4. privacy: a cloud target gets the prompt after the PII guardrail (when the policy asks for it), and the answer is restored;
 *  5. cache of deterministic answers, then the call; a transient failure (429, 502, 503, 504, timeout) moves to the fallback.
 *
 * Every outcome, blocked ones included, is written to the telemetry.
 */
final readonly class UnifiedAiOrchestrator implements IUnifiedAiOrchestrator
{
    private const int STREAM_CHUNK_TOKENS = 12;

    public function __construct(
        private TenantRunner $tenants,
        private RoutingPolicyRepository $policies,
        private AiDriverRegistry $drivers,
        private IAiPrivacyGuardrailMiddleware $guardrail,
        private BudgetGuard $budget,
        private AiSemanticCache $cache,
        private TelemetryRecorder $telemetry,
        private CostEstimator $costs,
    ) {}

    public function generateText(string $tenantId, ?string $userId, TaskCapability $capability, AiPrompt $prompt): AiOrchestrationResult
    {
        if ($capability->isEmbedding()) {
            throw AiOrchestratorException::because('capability_not_supported', ['capability' => $capability->value]);
        }

        if ($capability->needsVision() && $prompt->images === []) {
            throw AiOrchestratorException::because('vision_input_required');
        }

        return $this->tenants->run($tenantId, fn (): AiOrchestrationResult => $this->execute($tenantId, $userId, $capability, $prompt, null));
    }

    public function analyzeVisionDocument(string $tenantId, ?string $userId, AiPrompt $prompt): AiOrchestrationResult
    {
        return $this->generateText($tenantId, $userId, TaskCapability::DocumentVisionOcr, $prompt);
    }

    public function generateEmbeddings(string $tenantId, ?string $userId, array $texts): AiOrchestrationResult
    {
        $texts = array_values(array_filter($texts, static fn (string $text): bool => trim($text) !== ''));

        if ($texts === []) {
            throw AiOrchestratorException::because('embedding_input_required');
        }

        return $this->tenants->run($tenantId, fn (): AiOrchestrationResult => $this->execute($tenantId, $userId, TaskCapability::TextEmbeddingsRag, new AiPrompt(''), $texts));
    }

    public function streamChat(string $tenantId, ?string $userId, TaskCapability $capability, AiPrompt $prompt): iterable
    {
        $result = $this->generateText($tenantId, $userId, $capability, $prompt);
        $tokens = preg_split('/(\s+)/u', $result->content, -1, PREG_SPLIT_DELIM_CAPTURE | PREG_SPLIT_NO_EMPTY) ?: [];

        foreach (array_chunk($tokens, self::STREAM_CHUNK_TOKENS * 2) as $chunk) {
            yield implode('', $chunk);
        }
    }

    /**
     * @param  list<string>|null  $texts  the texts to embed, null for a chat or vision call
     */
    private function execute(string $tenantId, ?string $userId, TaskCapability $capability, AiPrompt $prompt, ?array $texts): AiOrchestrationResult
    {
        $policy = $this->policies->active($tenantId, $capability)
            ?? throw AiOrchestratorException::because('routing_policy_missing', ['capability' => $capability->value], 404);

        $primary = $this->policies->primaryEndpoint($policy);
        $mode = $policy->data_residency_mode;

        if (! $mode->allows($primary->provider, $policy->endpoint_base_url)) {
            $this->recordStopped($tenantId, $userId, $capability, $primary, $policy, InvocationStatus::BlockedResidency, 'residency_blocked');

            throw DataResidencyViolationException::forProvider($primary->provider->value, $mode->value);
        }

        /** @var list<array{0: ProviderEndpoint, 1: bool}> $attempts */
        $attempts = [[$primary, false]];
        $fallback = $this->policies->fallbackEndpoint($policy);

        if ($fallback !== null && $mode->allows($fallback->provider, $policy->fallback_endpoint_base_url)) {
            $attempts[] = [$fallback, true];
        }

        $degraded = false;
        $exceeded = $this->anyCloud($attempts) && $this->budget->isExceeded($tenantId, $policy->budget_currency, $policy->monthly_token_budget_cap_amount);

        if ($exceeded && $primary->provider->isCloud()) {
            $local = $policy->degrade_to_local_on_budget_exceeded ? $this->policies->localEndpointFor($tenantId, $capability, $policy) : null;

            if ($local === null) {
                $this->recordStopped($tenantId, $userId, $capability, $primary, $policy, InvocationStatus::BlockedBudget, 'budget_exceeded');

                throw TenantAiBudgetExceededException::forSpend(
                    number_format($this->budget->monthSpend($tenantId, $policy->budget_currency), 2, '.', ''),
                    (string) $policy->monthly_token_budget_cap_amount,
                    $policy->budget_currency->value,
                );
            }

            $attempts = [[$local, false]];
            $degraded = true;
        } elseif ($exceeded) {
            // A local primary costs nothing: it keeps serving, the cloud fallback is what the budget closes.
            $attempts = array_values(array_filter($attempts, static fn (array $attempt): bool => $attempt[0]->provider->isLocal()));
        }

        $lastTransient = null;

        foreach ($attempts as [$endpoint, $isFallback]) {
            try {
                return $this->attempt($tenantId, $userId, $capability, $policy, $endpoint, $prompt, $texts, $isFallback, $degraded);
            } catch (ProviderTransientException $exception) {
                $lastTransient = [$exception, $endpoint];
            } catch (ProviderFailedException $exception) {
                $this->recordStopped($tenantId, $userId, $capability, $endpoint, $policy, InvocationStatus::Failed, $exception->errorCode());

                throw $exception;
            }
        }

        // Every candidate failed with a transient error.
        [$exception, $endpoint] = $lastTransient ?? [ProviderTransientException::because503($primary->provider->value, 'no_candidate'), $primary];
        $this->recordStopped($tenantId, $userId, $capability, $endpoint, $policy, InvocationStatus::Failed, $exception->errorCode());

        throw $exception;
    }

    /**
     * @param  list<string>|null  $texts
     */
    private function attempt(
        string $tenantId,
        ?string $userId,
        TaskCapability $capability,
        TenantAiProviderRouting $policy,
        ProviderEndpoint $endpoint,
        AiPrompt $prompt,
        ?array $texts,
        bool $isFallback,
        bool $degraded,
    ): AiOrchestrationResult {
        $vault = new PiiRedactionVault;
        $scrub = $endpoint->provider->isCloud() && $policy->enable_pii_scrubbing_before_cloud_call;
        $outgoing = $scrub ? $this->scrubPrompt($prompt, $vault) : $prompt;
        $driver = $this->drivers->driver($endpoint->provider);
        $currency = $policy->budget_currency;
        $status = $degraded ? InvocationStatus::DegradedLocal : ($isFallback ? InvocationStatus::FallbackSuccess : InvocationStatus::Success);

        $cacheKey = $texts === null && $this->cache->cacheable($prompt) ? $this->cache->key($tenantId, $capability, $endpoint, $outgoing) : null;
        $cached = $cacheKey === null ? null : $this->cache->get($cacheKey);

        if ($cached !== null) {
            $content = $this->guardrail->rehydrate($cached['content'], $vault);
            $this->telemetry->record($tenantId, $userId, $capability, $endpoint->provider, $endpoint->model, $status, $currency, 0, 0, '0', 0, $vault->redactedCount(), $isFallback, true);

            return new AiOrchestrationResult($content, $endpoint->provider, $endpoint->model, 0, 0, '0.000000', $currency->value, 0, $vault->redactedCount(), true, $status, $isFallback);
        }

        $started = hrtime(true);

        /** @var ProviderResponse $response */
        $response = $texts === null
            ? $driver->chat($endpoint, $outgoing)
            : $driver->embed($endpoint, $scrub ? array_map(fn (string $text): string => $this->guardrail->redact($text, $vault), $texts) : $texts);

        $latency = (int) round((hrtime(true) - $started) / 1_000_000);
        $cost = $this->costs->estimate($endpoint->provider, $endpoint->model, $response->inputTokens, $response->outputTokens, $currency);
        $content = $this->guardrail->rehydrate($response->content, $vault);

        if ($cacheKey !== null) {
            $this->cache->put($cacheKey, $response->content, $response->inputTokens, $response->outputTokens);
        }

        $this->telemetry->record($tenantId, $userId, $capability, $endpoint->provider, $endpoint->model, $status, $currency, $response->inputTokens, $response->outputTokens, $cost, $latency, $vault->redactedCount(), $isFallback);

        return new AiOrchestrationResult(
            $content,
            $endpoint->provider,
            $endpoint->model,
            $response->inputTokens,
            $response->outputTokens,
            $cost,
            $currency->value,
            $latency,
            $vault->redactedCount(),
            false,
            $status,
            $isFallback,
            $response->embeddings,
        );
    }

    private function scrubPrompt(AiPrompt $prompt, PiiRedactionVault $vault): AiPrompt
    {
        $redact = fn (string $text): string => $this->guardrail->redact($text, $vault, $prompt->entities);

        return $prompt->with(
            $redact($prompt->userPrompt),
            $prompt->system === null ? null : $redact($prompt->system),
            array_map(static fn (array $turn): array => ['role' => $turn['role'], 'content' => $redact($turn['content'])], $prompt->history),
        );
    }

    /**
     * @param  list<array{0: ProviderEndpoint, 1: bool}>  $attempts
     */
    private function anyCloud(array $attempts): bool
    {
        foreach ($attempts as [$endpoint]) {
            if ($endpoint->provider->isCloud()) {
                return true;
            }
        }

        return false;
    }

    private function recordStopped(
        string $tenantId,
        ?string $userId,
        TaskCapability $capability,
        ProviderEndpoint $endpoint,
        TenantAiProviderRouting $policy,
        InvocationStatus $status,
        string $errorCode,
    ): void {
        $this->telemetry->record($tenantId, $userId, $capability, $endpoint->provider, $endpoint->model, $status, $policy->budget_currency, errorCode: $errorCode);
    }
}
