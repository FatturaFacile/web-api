<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\AiGovernance\Application\DTOs\AiExecutionRequest;
use Modules\AiGovernance\Application\DTOs\AiExecutionResponse;
use Modules\AiGovernance\Application\DTOs\BudgetContext;
use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Application\Services\Concerns\RunsInTenant;
use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\AuditStatus;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\HitlStatus;
use Modules\AiGovernance\Domain\Enums\RedactionMode;
use Modules\AiGovernance\Domain\Exceptions\AiDisabledException;
use Modules\AiGovernance\Domain\Exceptions\AiGovernanceRuleException;
use Modules\AiGovernance\Domain\Exceptions\AiOptOutException;
use Modules\AiGovernance\Domain\Exceptions\ProviderUnavailableException;
use Modules\AiGovernance\Domain\Exceptions\SovereigntyPolicyViolationException;
use Modules\AiGovernance\Domain\Exceptions\TokenBudgetExceededException;
use Modules\AiGovernance\Domain\Services\RedactionOptions;
use Modules\AiGovernance\Domain\Services\ReversiblePiiDetectorAndRedactor;
use Modules\AiGovernance\Infrastructure\Llm\LlmProviderFactory;
use Modules\AiGovernance\Models\AiAuditLog;
use Modules\AiGovernance\Models\TenantAiPolicy;
use Throwable;

/**
 * The single entry point of every FatturaFacile module (OCR, copilot, e-mail drafting, RAG, accounting assistant) to a language model:
 *
 *  1. the company switch and the opt-out of the user and of the persons the prompt is about;
 *  2. the sovereign route of the data class (fails closed);
 *  3. the multi level token budget (pre-flight);
 *  4. pseudonymisation of the prompt, the mapping goes to the ephemeral vault;
 *  5. the call to the provider adapter (with the compliant fallback);
 *  6. re-hydration of the answer and destruction of the vault entry;
 *  7. the human in the loop rule of the action category (EU AI Act art. 14, nLPD art. 21);
 *  8. the immutable audit record and the token ledger row, in one transaction.
 *
 * Every refusal is itself written to the transparency register before the exception reaches the caller.
 */
final class AiGatewayService
{
    use RunsInTenant;

    private const string SEPARATOR = "\n\u{0001}--ff-separator--\u{0001}\n";

    public function __construct(
        private readonly AiPolicyService $policies,
        private readonly OptOutService $optOuts,
        private readonly SovereignLlmRouter $router,
        private readonly TokenConsumptionBudgetService $budgets,
        private readonly ReversiblePiiDetectorAndRedactor $redactor,
        private readonly ReversiblePiiVault $vault,
        private readonly TenantNameDictionary $names,
        private readonly LlmProviderFactory $providers,
        private readonly AiAuditLogger $audit,
        private readonly HitlService $hitl,
    ) {}

    public function execute(AiExecutionRequest $request): AiExecutionResponse
    {
        return $this->inTenant($request->tenantId, fn (): AiExecutionResponse => $this->run($request));
    }

    /**
     * A module that is about to change data on the strength of an answer calls this first.
     */
    public function isApproved(string $tenantId, string $auditLogId): bool
    {
        return $this->hitl->isApproved($tenantId, $auditLogId);
    }

    /**
     * @throws AiGovernanceRuleException when the answer still waits for a human decision or was rejected
     */
    public function assertApproved(string $tenantId, string $auditLogId): void
    {
        if (! $this->isApproved($tenantId, $auditLogId)) {
            throw AiGovernanceRuleException::because('hitl_required', 409);
        }
    }

    private function run(AiExecutionRequest $request): AiExecutionResponse
    {
        $tenantId = $request->tenantId;
        $correlationId = $request->correlationId ?? (string) Str::uuid();
        $started = hrtime(true);
        $policy = $this->policies->forTenant($tenantId);
        $category = $this->category($request);
        $class = $category === ActionCategory::HR ? DataSensitivityClass::highest($request->sensitivity, DataSensitivityClass::RESTRICTED_HR_HEALTH_LEGAL) : $request->sensitivity;
        $base = ['user_id' => $request->userId, 'correlation_id' => $correlationId, 'feature' => $request->feature, 'class' => $class, 'action_category' => $category];

        // 1. Company switch and right to object.
        if (! $policy->is_ai_enabled) {
            $this->refuse($tenantId, $base, AuditStatus::BLOCKED_OPT_OUT, $started);

            throw new AiDisabledException;
        }

        try {
            $this->optOuts->assertAllowed($tenantId, $request->userId, $request->subjects);
        } catch (AiOptOutException $exception) {
            $this->refuse($tenantId, $base, AuditStatus::BLOCKED_OPT_OUT, $started);

            throw $exception;
        }

        // 2. Sovereign route (fails closed).
        try {
            $route = $this->router->resolve($policy, $class, $request->feature);
        } catch (SovereigntyPolicyViolationException $exception) {
            $this->refuse($tenantId, $base, AuditStatus::BLOCKED_SOVEREIGNTY_POLICY, $started);

            throw $exception;
        }

        // 3. Budget pre-flight.
        $budgetContext = new BudgetContext($tenantId, $request->feature, $request->userId, $request->departmentId);

        try {
            $this->budgets->assertWithinBudget($budgetContext, $this->estimateTokens($request->prompt.($request->systemPrompt ?? '')));
        } catch (TokenBudgetExceededException $exception) {
            $this->refuse($tenantId, $base + $this->routeFacts($route), AuditStatus::BLOCKED_BUDGET, $started);

            throw $exception;
        }

        // 4. Pseudonymisation; the mapping lives in the ephemeral vault only.
        $mode = $this->effectiveMode($policy, $class, $route);
        $redaction = $this->redactor->redact($request->systemPrompt !== null ? $request->systemPrompt.self::SEPARATOR.$request->prompt : $request->prompt, $this->options($policy, $tenantId, $mode));
        [$system, $prompt] = $this->split($redaction->redactedText, $request->systemPrompt !== null);
        [$originalSystem, $originalPrompt] = $this->split($redaction->original, $request->systemPrompt !== null);
        $sendRaw = $mode === RedactionMode::AUDIT_ONLY;
        $stored = $sendRaw ? [] : $redaction->mapping;

        if ($stored !== []) {
            $this->vault->put($tenantId, $correlationId, $stored, $policy->vault_ttl_seconds);
        }

        $llmRequest = new LlmRequest($sendRaw ? $originalPrompt : $prompt, $sendRaw ? $originalSystem : $system, min($request->maxTokens, $route->maxTokens), min($request->temperature, $route->temperatureCap));

        // 5. Provider call.
        try {
            [$completion, $used] = $this->call($route, $policy, $class, $llmRequest);
        } catch (Throwable $exception) {
            $this->vault->purge($tenantId, $correlationId);
            $this->refuse($tenantId, $base + $this->routeFacts($route) + ['pii_counts' => $redaction->counts, 'prompt_preview' => $prompt], AuditStatus::ERROR, $started);

            throw $exception instanceof ProviderUnavailableException ? $exception : new ProviderUnavailableException($route->provider->value, $exception::class);
        }

        // 6. Re-hydration and destruction of the vault entry.
        $mapping = $this->vault->pull($tenantId, $correlationId);
        $rehydrated = $mapping !== null && $this->mayRehydrate($tenantId, $request->userId);
        $content = $rehydrated ? $this->redactor->rehydrate($completion->content, (array) $mapping) : $completion->content;

        // 7. Human in the loop.
        $requiresHitl = $policy->requiresHitlFor($category);
        $latency = $this->elapsedMs($started);

        // 8. Immutable audit record and ledger row.
        $log = DB::transaction(function () use ($tenantId, $base, $used, $redaction, $prompt, $completion, $requiresHitl, $latency, $budgetContext, $policy): AiAuditLog {
            $log = $this->audit->record($tenantId, $base + $this->routeFacts($used) + [
                'pii_counts' => $redaction->counts,
                'prompt_preview' => $prompt,
                // The answer is checked again: a model can invent or echo personal data that was never in the prompt.
                'response_preview' => $this->redactor->redact($completion->content, $this->options($policy, $tenantId, RedactionMode::STRICT))->redactedText,
                'status' => $requiresHitl ? AuditStatus::PENDING_HITL_APPROVAL : AuditStatus::COMPLETED,
                'requires_hitl' => $requiresHitl,
                'hitl_status' => $requiresHitl ? HitlStatus::PENDING : HitlStatus::NOT_REQUIRED,
                'latency_ms' => $latency,
            ]);

            $this->budgets->record($budgetContext, $used, $completion, (string) $log->getKey());

            return $log;
        });

        return new AiExecutionResponse(
            content: $content,
            auditLogId: (string) $log->getKey(),
            correlationId: $correlationId,
            route: $used->describe(),
            inputTokens: $completion->inputTokens,
            outputTokens: $completion->outputTokens,
            piiEntitiesDetected: $redaction->entityCount(),
            rehydrated: $rehydrated,
            requiresHitl: $requiresHitl,
            hitlStatus: $requiresHitl ? HitlStatus::PENDING : HitlStatus::NOT_REQUIRED,
            latencyMs: $latency,
        );
    }

    /**
     * Primary route, then the fallback of the same rule when the primary is down. The fallback was checked against the same sovereignty rules.
     *
     * @return array{0: LlmCompletion, 1: ResolvedRoute}
     */
    private function call(ResolvedRoute $route, TenantAiPolicy $policy, DataSensitivityClass $class, LlmRequest $request): array
    {
        try {
            return [$this->providers->for($route->provider)->complete($request, $route), $route];
        } catch (ProviderUnavailableException $exception) {
            $fallback = $this->router->fallbackOf($route, $policy, $class);

            if ($fallback === null) {
                throw $exception;
            }

            return [$this->providers->for($fallback->provider)->complete($request, $fallback), $fallback];
        }
    }

    private function category(AiExecutionRequest $request): ActionCategory
    {
        return $request->actionCategory
            ?? ActionCategory::tryFrom((string) config('ai_governance.feature_action_category.'.$request->feature->value))
            ?? ActionCategory::NONE;
    }

    /**
     * Audit only observes: it is honoured for a class that may leave the building and only on a model of the company. Everything else is strict.
     */
    private function effectiveMode(TenantAiPolicy $policy, DataSensitivityClass $class, ResolvedRoute $route): RedactionMode
    {
        $mode = $policy->default_redaction_mode;

        if ($mode === RedactionMode::AUDIT_ONLY && ($class->requiresSovereignRoute() || ! $route->sovereignLocal)) {
            return RedactionMode::STRICT;
        }

        return $mode;
    }

    public function options(TenantAiPolicy $policy, string $tenantId, RedactionMode $mode): RedactionOptions
    {
        $names = $this->names->forTenant($tenantId);

        return new RedactionOptions($mode === RedactionMode::AUDIT_ONLY ? RedactionMode::STRICT : $mode, $policy->disabledPiiTypes(), $policy->customPatterns(), $names['persons'], $names['organizations']);
    }

    /**
     * @return array{0: string|null, 1: string}
     */
    private function split(string $text, bool $hasSystem): array
    {
        if (! $hasSystem) {
            return [null, $text];
        }

        $parts = explode(self::SEPARATOR, $text, 2);

        return [$parts[0], $parts[1] ?? ''];
    }

    /**
     * The user who asked sees the real values; a user outside the company never does. Background jobs (no user) are trusted internal code.
     */
    private function mayRehydrate(string $tenantId, ?string $userId): bool
    {
        return $userId === null || DB::table('tenant_user')->where('tenant_id', $tenantId)->where('user_id', $userId)->exists();
    }

    /**
     * @return array<string, mixed>
     */
    private function routeFacts(ResolvedRoute $route): array
    {
        return ['provider' => $route->provider->value, 'model' => $route->model, 'region' => $route->region->value, 'sovereign' => $route->isSovereign()];
    }

    /**
     * Writes the refusal in the register; a failure to write it never hides the reason of the refusal.
     *
     * @param  array<string, mixed>  $entry
     */
    private function refuse(string $tenantId, array $entry, AuditStatus $status, int $started): void
    {
        try {
            $this->audit->record($tenantId, $entry + ['status' => $status, 'latency_ms' => $this->elapsedMs($started)]);
        } catch (Throwable $exception) {
            report($exception);
        }
    }

    private function estimateTokens(string $text): int
    {
        return max(1, (int) ceil(strlen($text) / 4));
    }

    private function elapsedMs(int $started): int
    {
        return (int) round((hrtime(true) - $started) / 1_000_000);
    }
}
