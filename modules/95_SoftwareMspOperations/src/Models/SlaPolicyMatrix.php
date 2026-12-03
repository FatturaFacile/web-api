<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * SLA matrix: first response and resolution targets per priority P1-P4, the business hours calendar, the statuses that stop the clock and the penalty cap.
 *
 * @property bool $uses_business_hours
 * @property int $warning_percent
 * @property array<string, mixed>|null $pause_statuses
 * @property string|null $penalty_cap_percent
 * @property bool $is_default
 * @property bool $is_active
 */
final class SlaPolicyMatrix extends BaseEnterpriseModel
{
    protected $table = 'sla_policy_matrices';

    protected function casts(): array
    {
        return [
            'uses_business_hours' => 'boolean',
            'warning_percent' => 'integer',
            'pause_statuses' => 'array',
            'penalty_cap_percent' => 'decimal:2',
            'is_default' => 'boolean',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<SlaPolicyTier, $this>
     */
    public function tiers(): HasMany
    {
        return $this->hasMany(SlaPolicyTier::class, 'sla_policy_matrix_id');
    }
}
