<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Concerns\HasUuidV7;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Model;
use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\AuditStatus;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\HitlStatus;
use Modules\AiGovernance\Domain\Exceptions\ImmutableAuditLogException;
use Modules\AiGovernance\Domain\Services\AuditHashChain;

/**
 * Transparency register of the AI executions (EU AI Act, nLPD): append only and hash chained per tenant. The content of a record never changes
 * and a record is never removed; only the human review fields can still be written, once, by the review workflow. The register holds counts per
 * kind of personal data and redacted previews, never the personal data themselves.
 *
 * @property string $id
 * @property string $tenant_id
 * @property int $chain_sequence
 * @property string $previous_hash
 * @property string $payload_hash
 * @property string|null $user_id
 * @property string $correlation_id
 * @property string $feature_code
 * @property DataSensitivityClass $data_sensitivity_class
 * @property ActionCategory $action_category
 * @property string|null $provider_used
 * @property string|null $model_used
 * @property string|null $region_code
 * @property bool $is_sovereign_route
 * @property int $pii_entities_detected_count
 * @property array<string, int>|null $pii_entity_types_summary
 * @property string|null $prompt_sanitized_preview
 * @property string|null $response_sanitized_preview
 * @property AuditStatus $status
 * @property bool $requires_hitl
 * @property HitlStatus $hitl_status
 * @property string|null $hitl_reviewed_by
 * @property CarbonInterface|null $hitl_reviewed_at
 * @property string|null $hitl_notes
 * @property int $latency_ms
 * @property CarbonInterface|null $created_at
 */
final class AiAuditLog extends Model
{
    use BelongsToTenant;
    use HasUuidV7;

    /** Columns the review workflow may still write. */
    private const array REVIEW_COLUMNS = ['status', 'hitl_status', 'hitl_reviewed_by', 'hitl_reviewed_at', 'hitl_notes', 'updated_at'];

    protected $table = 'ai_audit_logs';

    protected $keyType = 'string';

    public $incrementing = false;

    protected $guarded = ['id'];

    protected static function booted(): void
    {
        static::updating(static function (self $log): void {
            if (array_diff(array_keys($log->getDirty()), self::REVIEW_COLUMNS) !== []) {
                throw new ImmutableAuditLogException;
            }

            // A decision is taken once.
            if ($log->isDirty('hitl_status') && $log->getOriginal('hitl_status') !== HitlStatus::PENDING->value) {
                throw new ImmutableAuditLogException;
            }
        });
        static::deleting(static function (): never {
            throw new ImmutableAuditLogException;
        });
    }

    protected function casts(): array
    {
        return [
            'chain_sequence' => 'integer',
            'data_sensitivity_class' => DataSensitivityClass::class,
            'action_category' => ActionCategory::class,
            'is_sovereign_route' => 'boolean',
            'pii_entities_detected_count' => 'integer',
            'pii_entity_types_summary' => 'array',
            'status' => AuditStatus::class,
            'requires_hitl' => 'boolean',
            'hitl_status' => HitlStatus::class,
            'hitl_reviewed_at' => 'datetime',
            'latency_ms' => 'integer',
            'created_at' => 'datetime',
            'updated_at' => 'datetime',
        ];
    }

    /**
     * The hash this record must carry: the SHA-256 of its immutable content chained to the previous hash.
     */
    public function expectedHash(): string
    {
        $record = [];

        foreach (AuditHashChain::HASHED_FIELDS as $field) {
            $record[$field] = $field === 'created_at'
                ? $this->created_at?->format('Y-m-d H:i:s')
                : $this->getAttribute($field);
        }

        return AuditHashChain::hash($record, $this->previous_hash);
    }
}
