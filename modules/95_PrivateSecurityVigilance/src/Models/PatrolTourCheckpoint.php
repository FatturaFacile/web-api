<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * NFC checkpoint of a patrol tour.
 *
 * @property string $patrol_tour_id
 * @property int $sequence_order
 * @property string $checkpoint_name
 * @property string $nfc_tag_uid
 * @property string|null $qr_fallback_code
 * @property float|null $latitude
 * @property float|null $longitude
 * @property int $geofence_radius_meters
 * @property int $expected_offset_minutes
 * @property bool $mandatory_photo
 * @property string|null $instructions
 */
final class PatrolTourCheckpoint extends BaseEnterpriseModel
{
    protected $table = 'psv_patrol_tour_checkpoints';

    protected function casts(): array
    {
        return [
            'sequence_order' => 'integer',
            'latitude' => 'float',
            'longitude' => 'float',
            'geofence_radius_meters' => 'integer',
            'expected_offset_minutes' => 'integer',
            'mandatory_photo' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<PatrolTour, $this>
     */
    public function tour(): BelongsTo
    {
        return $this->belongsTo(PatrolTour::class, 'patrol_tour_id');
    }
}
