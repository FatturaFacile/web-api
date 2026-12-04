<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Services;

/**
 * Tamper evidence of the AI transparency register: every record carries the SHA-256 of its immutable content chained to the hash of the previous
 * record of the tenant. The review fields (status, hitl_*) are not part of the hash: a human decision is added later by design.
 */
final class AuditHashChain
{
    public const string GENESIS = '0000000000000000000000000000000000000000000000000000000000000000';

    /** Fields covered by the hash, in a fixed order. */
    public const array HASHED_FIELDS = [
        'tenant_id', 'chain_sequence', 'correlation_id', 'user_id', 'feature_code', 'data_sensitivity_class', 'provider_used', 'model_used',
        'region_code', 'is_sovereign_route', 'pii_entities_detected_count', 'pii_entity_types_summary', 'prompt_sanitized_preview',
        'response_sanitized_preview', 'requires_hitl', 'latency_ms', 'created_at',
    ];

    /**
     * @param  array<string, mixed>  $record  the hashed fields of the record (missing ones count as null)
     */
    public static function hash(array $record, string $previousHash): string
    {
        $payload = [];

        foreach (self::HASHED_FIELDS as $field) {
            $value = $record[$field] ?? null;

            if (is_array($value)) {
                ksort($value);
            }

            $payload[$field] = is_bool($value) ? (int) $value : $value;
        }

        return hash('sha256', $previousHash.'|'.json_encode($payload, JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR));
    }
}
