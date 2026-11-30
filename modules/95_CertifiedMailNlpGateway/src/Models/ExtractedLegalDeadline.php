<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CertifiedMailNlpGateway\Domain\Enums\OffsetUnit;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;

/**
 * A statutory or peremptory term extracted from an act: where it comes from, how it was computed from the date of delivery and who has to act.
 *
 * @property string $certified_message_id
 * @property string $clause_excerpt
 * @property string $rule_code
 * @property int|null $offset_value
 * @property OffsetUnit $offset_unit
 * @property CarbonInterface $start_date
 * @property string $calendar_jurisdiction
 * @property CarbonInterface|null $raw_due_date
 * @property CarbonInterface $due_at
 * @property bool $calendar_adjusted
 * @property bool $is_immediate
 * @property UrgencyLevel $urgency_level
 * @property string $status
 * @property string|null $task_id
 * @property string|null $acknowledged_by
 * @property CarbonInterface|null $acknowledged_at
 * @property string|null $resolved_by
 * @property CarbonInterface|null $resolved_at
 * @property string|null $resolution_note
 * @property int $escalation_level
 * @property CarbonInterface|null $escalated_at
 * @property array<int, string>|null $escalated_to_user_ids
 */
final class ExtractedLegalDeadline extends BaseEnterpriseModel
{
    public const string OPEN = 'open';

    public const string RESOLVED = 'resolved';

    protected $table = 'extracted_legal_deadlines';

    protected function casts(): array
    {
        return [
            'offset_unit' => OffsetUnit::class,
            'urgency_level' => UrgencyLevel::class,
            'offset_value' => 'integer',
            'start_date' => 'date',
            'raw_due_date' => 'date',
            'due_at' => 'datetime',
            'calendar_adjusted' => 'boolean',
            'is_immediate' => 'boolean',
            'acknowledged_at' => 'datetime',
            'resolved_at' => 'datetime',
            'escalated_at' => 'datetime',
            'escalation_level' => 'integer',
            'escalated_to_user_ids' => 'array',
        ];
    }

    /** @return BelongsTo<CertifiedMessage, $this> */
    public function message(): BelongsTo
    {
        return $this->belongsTo(CertifiedMessage::class, 'certified_message_id');
    }

    public function isOpen(): bool
    {
        return $this->status === self::OPEN;
    }
}
