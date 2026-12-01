<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\SoftwareMspOperations\Domain\Enums\PenaltyType;

/**
 * Targets and penalty of one priority class of an SLA matrix.
 *
 * @property int $frt_minutes
 * @property int $resolution_minutes
 * @property PenaltyType $penalty_type
 * @property string $penalty_value
 */
final class SlaPolicyTier extends BaseEnterpriseModel
{
    protected $table = 'sla_policy_tiers';

    protected function casts(): array
    {
        return [
            'frt_minutes' => 'integer',
            'resolution_minutes' => 'integer',
            'penalty_type' => PenaltyType::class,
            'penalty_value' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<SlaPolicyMatrix, $this>
     */
    public function matrix(): BelongsTo
    {
        return $this->belongsTo(SlaPolicyMatrix::class, 'sla_policy_matrix_id');
    }
}
