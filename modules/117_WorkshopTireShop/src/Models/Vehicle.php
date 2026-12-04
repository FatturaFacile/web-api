<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;

/**
 * VehicleAsset: a customer vehicle of the workshop and tire shop (registry entry with its digital service book).
 *
 * @property string|null $customer_id
 * @property string $license_plate
 * @property string|null $vin_number
 * @property string|null $swiss_type_approval_code
 * @property CountryCode $country_code
 * @property VehicleClass $vehicle_class
 * @property string|null $make
 * @property string|null $model
 * @property string|null $version
 * @property string|null $engine_code
 * @property string|null $fuel_type
 * @property int|null $kw_power
 * @property CarbonInterface|null $first_registration_date
 * @property int|null $current_mileage_km
 * @property CarbonInterface|null $next_inspection_due_date
 * @property string|null $next_inspection_rule
 * @property list<string>|null $approved_tire_sizes_json
 * @property string|null $digital_service_book_notes
 * @property string|null $created_by
 */
final class Vehicle extends BaseEnterpriseModel
{
    protected $table = 'wts_vehicles';

    protected function casts(): array
    {
        return [
            'country_code' => CountryCode::class,
            'vehicle_class' => VehicleClass::class,
            'first_registration_date' => 'date',
            'next_inspection_due_date' => 'date',
            'approved_tire_sizes_json' => 'array',
            'current_mileage_km' => 'integer',
            'kw_power' => 'integer',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /** @return HasMany<ServiceHistoryEntry, $this> */
    public function history(): HasMany
    {
        return $this->hasMany(ServiceHistoryEntry::class, 'vehicle_id');
    }

    /** @return HasMany<TireDeposit, $this> */
    public function deposits(): HasMany
    {
        return $this->hasMany(TireDeposit::class, 'vehicle_id');
    }
}
