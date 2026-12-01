<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;

/**
 * Sterile instrument kit (kit ferri) with its sterility state.
 *
 * @property string $code
 * @property string $name
 * @property int $instrument_count
 * @property KitStatus $status
 * @property CarbonInterface|null $last_sterilized_at
 * @property CarbonInterface|null $sterile_until
 */
final class SterileInstrumentKit extends BaseEnterpriseModel
{
    protected $table = 'sterile_instrument_kits';

    protected function casts(): array
    {
        return [
            'status' => KitStatus::class,
            'instrument_count' => 'integer',
            'last_sterilized_at' => 'datetime',
            'sterile_until' => 'datetime',
        ];
    }

    /** @return HasMany<KitSterilizationCycle, $this> */
    public function cycles(): HasMany
    {
        return $this->hasMany(KitSterilizationCycle::class, 'sterile_instrument_kit_id');
    }
}
