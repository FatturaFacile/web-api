<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\ReturnableTransportItems\Domain\Enums\SanitationCycleType;
use Modules\ReturnableTransportItems\Domain\Enums\SanitationStatus;

/**
 * Mod 234 (issue #480), table rti_sanitation_cycles.
 *
 * @property string $rti_serialized_unit_id
 * @property SanitationCycleType $cycle_type
 * @property SanitationStatus $status
 * @property string|null $previous_product_id
 * @property string|null $previous_hazard_or_allergen
 * @property CarbonInterface|null $started_at
 * @property CarbonInterface|null $completed_at
 * @property string|null $certificate_number
 * @property string|null $performed_by
 * @property CarbonInterface|null $next_inspection_valid_until
 */
final class RtiSanitationCycle extends BaseEnterpriseModel
{
    protected $table = 'rti_sanitation_cycles';

    protected function casts(): array
    {
        return [
            'cycle_type' => SanitationCycleType::class,
            'status' => SanitationStatus::class,
            'started_at' => 'datetime',
            'completed_at' => 'datetime',
            'next_inspection_valid_until' => 'date',
        ];
    }

    /**
     * @return BelongsTo<RtiSerializedUnit, $this>
     */
    public function unit(): BelongsTo
    {
        return $this->belongsTo(RtiSerializedUnit::class, 'rti_serialized_unit_id');
    }
}
