<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Services;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\BudgetCurrency;
use Modules\AiOrchestrator\Domain\Enums\InvocationStatus;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Models\AiInvocationTelemetry;

/**
 * Writes the telemetry row of an invocation. Blocked and failed calls are recorded too (zero tokens, the error code), so the console
 * shows what the budget and the residency rules stopped.
 */
final class TelemetryRecorder
{
    public function record(
        string $tenantId,
        ?string $userId,
        TaskCapability $capability,
        AiProvider $provider,
        string $model,
        InvocationStatus $status,
        BudgetCurrency $currency,
        int $inputTokens = 0,
        int $outputTokens = 0,
        string $cost = '0',
        int $latencyMs = 0,
        int $piiRedacted = 0,
        bool $fallback = false,
        bool $cacheHit = false,
        ?string $errorCode = null,
    ): AiInvocationTelemetry {
        return AiInvocationTelemetry::query()->create([
            'tenant_id' => $tenantId,
            'user_id' => $userId,
            'task_capability' => $capability->value,
            'provider_used' => $provider->value,
            'model_used' => $model,
            'is_fallback' => $fallback,
            'is_cache_hit' => $cacheHit,
            'input_tokens' => $inputTokens,
            'output_tokens' => $outputTokens,
            'estimated_cost' => $cost,
            'currency' => $currency->value,
            'latency_ms' => $latencyMs,
            'pii_redacted_count' => $piiRedacted,
            'status' => $status->value,
            'error_code' => $errorCode,
        ]);
    }
}
