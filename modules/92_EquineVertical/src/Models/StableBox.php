<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\EquineVertical\Domain\Enums\BoxStatus;
use Modules\EquineVertical\Domain\Enums\BoxZone;

/**
 * Box or paddock of the stable.
 *
 * @property string $box_code
 * @property BoxZone $zone
 * @property BoxStatus $status
 * @property string|null $capacity_note
 */
final class StableBox extends BaseEnterpriseModel
{
    protected $table = 'equine_stable_boxes';

    protected function casts(): array
    {
        return [
            'zone' => BoxZone::class,
            'status' => BoxStatus::class,
        ];
    }

    /**
     * @return HasMany<PatientDossier, $this>
     */
    public function dossiers(): HasMany
    {
        return $this->hasMany(PatientDossier::class, 'stall_box_id');
    }
}
