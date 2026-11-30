<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One autoclave cycle of an instrument kit.
 *
 * @property string $sterile_instrument_kit_id
 * @property string $autoclave_ref
 * @property string $cycle_type
 * @property CarbonInterface $started_at
 * @property CarbonInterface|null $completed_at
 * @property bool|null $passed
 */
final class KitSterilizationCycle extends BaseEnterpriseModel
{
    protected $table = 'kit_sterilization_cycles';

    protected function casts(): array
    {
        return [
            'temperature_celsius' => 'decimal:1',
            'duration_minutes' => 'integer',
            'started_at' => 'datetime',
            'completed_at' => 'datetime',
            'passed' => 'boolean',
        ];
    }

    /** @return BelongsTo<SterileInstrumentKit, $this> */
    public function kit(): BelongsTo
    {
        return $this->belongsTo(SterileInstrumentKit::class, 'sterile_instrument_kit_id');
    }
}
