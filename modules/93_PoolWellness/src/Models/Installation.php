<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Illuminate\Support\Carbon;
use Modules\PoolWellness\Domain\Enums\CirculationType;
use Modules\PoolWellness\Domain\Enums\DisinfectionSystem;
use Modules\PoolWellness\Domain\Enums\FilterMedia;
use Modules\PoolWellness\Domain\Enums\InstallationType;
use Modules\PoolWellness\Domain\Enums\LiningType;
use Modules\PoolWellness\Domain\Enums\StandardProfile;

/**
 * Pool, fountain, wellness area or water treatment plant: the technical registry entry with its basin, filtration, disinfection and normative profile.
 *
 * @property string $code
 * @property string $name
 * @property InstallationType $installation_type
 * @property string|null $customer_id
 * @property string|null $address_line
 * @property string|null $postal_code
 * @property string|null $municipality
 * @property string|null $province_or_canton
 * @property string $country
 * @property string|null $zone
 * @property string|null $latitude
 * @property string|null $longitude
 * @property string|null $default_technician_id
 * @property string|null $crew_label
 * @property string $volume_cubic_meters
 * @property string|null $surface_square_meters
 * @property string|null $min_depth_m
 * @property string|null $max_depth_m
 * @property string|null $target_water_temperature_celsius
 * @property LiningType|null $lining_type
 * @property CirculationType|null $circulation_type
 * @property list<string>|null $spa_features
 * @property int|null $filter_diameter_mm
 * @property FilterMedia|null $filter_media
 * @property Carbon|null $filter_media_replacement_due
 * @property string|null $pump_flow_rate_m3h
 * @property DisinfectionSystem|null $disinfection_system
 * @property bool $has_heat_pump
 * @property bool $has_winter_cover
 * @property bool $has_dosing_control_unit
 * @property array<string, mixed>|null $dosing_controller_metadata
 * @property StandardProfile $standard_profile
 * @property bool $is_active
 * @property string|null $notes
 */
final class Installation extends BaseEnterpriseModel
{
    protected $table = 'pool_installations';

    protected function casts(): array
    {
        return [
            'installation_type' => InstallationType::class,
            'lining_type' => LiningType::class,
            'circulation_type' => CirculationType::class,
            'filter_media' => FilterMedia::class,
            'disinfection_system' => DisinfectionSystem::class,
            'standard_profile' => StandardProfile::class,
            'spa_features' => 'array',
            'dosing_controller_metadata' => 'array',
            'volume_cubic_meters' => 'decimal:2',
            'surface_square_meters' => 'decimal:2',
            'min_depth_m' => 'decimal:2',
            'max_depth_m' => 'decimal:2',
            'target_water_temperature_celsius' => 'decimal:1',
            'pump_flow_rate_m3h' => 'decimal:2',
            'latitude' => 'decimal:7',
            'longitude' => 'decimal:7',
            'filter_diameter_mm' => 'integer',
            'filter_media_replacement_due' => 'date:Y-m-d',
            'has_heat_pump' => 'boolean',
            'has_winter_cover' => 'boolean',
            'has_dosing_control_unit' => 'boolean',
            'is_active' => 'boolean',
        ];
    }

    /**
     * Hours the pump needs to turn the whole volume over once.
     */
    public function turnoverHours(): ?float
    {
        $flow = (float) $this->pump_flow_rate_m3h;

        return $flow > 0 ? round((float) $this->volume_cubic_meters / $flow, 2) : null;
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /**
     * @return HasMany<TechnicalRoomAsset, $this>
     */
    public function assets(): HasMany
    {
        return $this->hasMany(TechnicalRoomAsset::class, 'installation_id');
    }

    /**
     * @return HasMany<SeasonalContract, $this>
     */
    public function contracts(): HasMany
    {
        return $this->hasMany(SeasonalContract::class, 'installation_id');
    }

    /**
     * @return HasOne<WaterChemistryLog, $this>
     */
    public function latestLog(): HasOne
    {
        return $this->hasOne(WaterChemistryLog::class, 'installation_id')->latestOfMany('logged_at');
    }
}
