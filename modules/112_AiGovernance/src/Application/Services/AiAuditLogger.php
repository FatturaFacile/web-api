<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Illuminate\Database\QueryException;
use Illuminate\Support\Facades\DB;
use Modules\AiGovernance\Application\Services\Concerns\RunsInTenant;
use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\AuditStatus;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\HitlStatus;
use Modules\AiGovernance\Domain\Services\AuditHashChain;
use Modules\AiGovernance\Models\AiAuditLog;

/**
 * Writes the transparency register: each record is chained to the previous one of the tenant (sequence + SHA-256) and carries only counts per kind
 * of personal data and redacted previews. verify() recomputes the whole chain.
 */
final class AiAuditLogger
{
    use RunsInTenant;

    /**
     * @param  array{
     *     user_id?: string|null, correlation_id: string, feature: FeatureCode, class: DataSensitivityClass, action_category?: ActionCategory,
     *     provider?: string|null, model?: string|null, region?: string|null, sovereign?: bool, pii_counts?: array<string, int>,
     *     prompt_preview?: string|null, response_preview?: string|null, status: AuditStatus, requires_hitl?: bool, hitl_status?: HitlStatus, latency_ms?: int
     * }  $entry
     */
    public function record(string $tenantId, array $entry): AiAuditLog
    {
        return $this->inTenant($tenantId, function () use ($tenantId, $entry): AiAuditLog {
            $attempts = 0;

            while (true) {
                try {
                    return DB::transaction(fn (): AiAuditLog => $this->append($tenantId, $entry));
                } catch (QueryException $exception) {
                    // Two writers took the same position of the chain: the unique index refuses the second, which tries again.
                    if (++$attempts >= 4) {
                        throw $exception;
                    }
                }
            }
        });
    }

    /**
     * @return array{valid: bool, checked: int, broken_at: int|null}
     */
    public function verify(string $tenantId): array
    {
        return $this->inTenant($tenantId, function () use ($tenantId): array {
            $previous = AuditHashChain::GENESIS;
            $expectedSequence = 1;
            $checked = 0;
            $broken = null;

            AiAuditLog::query()->where('tenant_id', $tenantId)->orderBy('chain_sequence')->chunk(500, function ($logs) use (&$previous, &$expectedSequence, &$checked, &$broken): bool {
                foreach ($logs as $log) {
                    $checked++;

                    if ($log->chain_sequence !== $expectedSequence || $log->previous_hash !== $previous || $log->expectedHash() !== $log->payload_hash) {
                        $broken = $log->chain_sequence;

                        return false;
                    }

                    $previous = $log->payload_hash;
                    $expectedSequence++;
                }

                return true;
            });

            return ['valid' => $broken === null, 'checked' => $checked, 'broken_at' => $broken];
        });
    }

    /**
     * @param  array<string, mixed>  $entry
     */
    private function append(string $tenantId, array $entry): AiAuditLog
    {
        $last = AiAuditLog::query()->where('tenant_id', $tenantId)->orderByDesc('chain_sequence')->lockForUpdate()->first();
        $counts = (array) ($entry['pii_counts'] ?? []);
        $status = $entry['status'];
        $limit = (int) config('ai_governance.preview_length', 400);

        $log = new AiAuditLog([
            'tenant_id' => $tenantId,
            'chain_sequence' => ($last?->chain_sequence ?? 0) + 1,
            'previous_hash' => $last?->payload_hash ?? AuditHashChain::GENESIS,
            'payload_hash' => AuditHashChain::GENESIS,
            'user_id' => $entry['user_id'] ?? null,
            'correlation_id' => $entry['correlation_id'],
            'feature_code' => $entry['feature']->value,
            'data_sensitivity_class' => $entry['class'],
            'action_category' => $entry['action_category'] ?? ActionCategory::NONE,
            'provider_used' => $entry['provider'] ?? null,
            'model_used' => $entry['model'] ?? null,
            'region_code' => $entry['region'] ?? null,
            'is_sovereign_route' => (bool) ($entry['sovereign'] ?? false),
            'pii_entities_detected_count' => array_sum($counts),
            'pii_entity_types_summary' => $counts,
            'prompt_sanitized_preview' => isset($entry['prompt_preview']) ? mb_substr((string) $entry['prompt_preview'], 0, $limit) : null,
            'response_sanitized_preview' => isset($entry['response_preview']) ? mb_substr((string) $entry['response_preview'], 0, $limit) : null,
            'status' => $status,
            'requires_hitl' => (bool) ($entry['requires_hitl'] ?? false),
            'hitl_status' => $entry['hitl_status'] ?? HitlStatus::NOT_REQUIRED,
            'latency_ms' => (int) ($entry['latency_ms'] ?? 0),
        ]);

        // Second precision: the hash is recomputed from the stored value.
        $log->created_at = now()->startOfSecond();
        $log->payload_hash = $log->expectedHash();
        $log->save();

        return $log;
    }
}
