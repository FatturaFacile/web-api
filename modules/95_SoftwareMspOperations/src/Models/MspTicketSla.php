<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\PenaltyType;
use Modules\SoftwareMspOperations\Domain\Enums\SlaPhase;
use Modules\SoftwareMspOperations\Domain\Enums\TargetOutcome;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;

/**
 * SLA timers of a ticket: the targets frozen when the clock started, the response / resolution moments, the pauses and the outcome of each target.
 *
 * @property bool $uses_business_hours
 * @property int $warning_percent
 * @property int $frt_target_minutes
 * @property int $resolution_target_minutes
 * @property PenaltyType $frt_penalty_type
 * @property string $frt_penalty_value
 * @property PenaltyType $resolution_penalty_type
 * @property string $resolution_penalty_value
 * @property TicketPriority|null $priority
 * @property Carbon $started_at
 * @property Carbon|null $first_response_at
 * @property Carbon|null $resolved_at
 * @property array<string, mixed>|null $pauses
 * @property SlaPhase $phase
 * @property TargetOutcome $frt_outcome
 * @property TargetOutcome $resolution_outcome
 * @property int $frt_elapsed_minutes
 * @property int $resolution_elapsed_minutes
 * @property Carbon|null $frt_warning_sent_at
 * @property Carbon|null $resolution_warning_sent_at
 * @property Carbon|null $frt_breached_at
 * @property Carbon|null $frt_breach_notified_at
 * @property Carbon|null $resolution_breach_notified_at
 * @property Carbon|null $resolution_breached_at
 */
final class MspTicketSla extends BaseEnterpriseModel
{
    protected $table = 'msp_ticket_slas';

    protected function casts(): array
    {
        return [
            'uses_business_hours' => 'boolean',
            'warning_percent' => 'integer',
            'frt_target_minutes' => 'integer',
            'resolution_target_minutes' => 'integer',
            'frt_penalty_type' => PenaltyType::class,
            'frt_penalty_value' => 'decimal:2',
            'resolution_penalty_type' => PenaltyType::class,
            'resolution_penalty_value' => 'decimal:2',
            'priority' => TicketPriority::class,
            'started_at' => 'datetime',
            'first_response_at' => 'datetime',
            'resolved_at' => 'datetime',
            'pauses' => 'array',
            'phase' => SlaPhase::class,
            'frt_outcome' => TargetOutcome::class,
            'resolution_outcome' => TargetOutcome::class,
            'frt_elapsed_minutes' => 'integer',
            'resolution_elapsed_minutes' => 'integer',
            'frt_warning_sent_at' => 'datetime',
            'resolution_warning_sent_at' => 'datetime',
            'frt_breached_at' => 'datetime',
            'frt_breach_notified_at' => 'datetime',
            'resolution_breach_notified_at' => 'datetime',
            'resolution_breached_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<MspContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(MspContract::class, 'msp_contract_id');
    }

    /**
     * @return BelongsTo<SlaPolicyMatrix, $this>
     */
    public function matrix(): BelongsTo
    {
        return $this->belongsTo(SlaPolicyMatrix::class, 'sla_policy_matrix_id');
    }
}
