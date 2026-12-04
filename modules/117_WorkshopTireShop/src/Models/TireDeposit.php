<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Enums\RimType;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\Enums\WheelPosition;

/**
 * TireStorageDeposit: a set of four tires (with or without rims) kept in the tire hotel of the workshop.
 *
 * @property string $deposit_code
 * @property string $vehicle_id
 * @property string|null $customer_id
 * @property SeasonType $season_type
 * @property string|null $tire_brand
 * @property string|null $tire_model
 * @property string $tire_size
 * @property string|null $dot_code
 * @property string|null $tread_depth_fl_mm
 * @property string|null $tread_depth_fr_mm
 * @property string|null $tread_depth_rl_mm
 * @property string|null $tread_depth_rr_mm
 * @property bool $with_rims
 * @property RimType $rim_type
 * @property string|null $rim_condition_notes
 * @property string|null $warehouse_location_bin_id
 * @property string|null $bin_barcode
 * @property string|null $storage_fee_tariff_id
 * @property DepositStatus $status
 * @property CarbonInterface $checked_in_at
 * @property CarbonInterface|null $picking_requested_at
 * @property CarbonInterface|null $picking_due_at
 * @property string|null $picking_work_order_id
 * @property CarbonInterface|null $prepared_at
 * @property CarbonInterface|null $checked_out_at
 * @property list<array<string, mixed>>|null $warnings_json
 * @property string|null $notes
 * @property string|null $created_by
 */
final class TireDeposit extends BaseEnterpriseModel
{
    protected $table = 'wts_tire_deposits';

    protected function casts(): array
    {
        return [
            'season_type' => SeasonType::class,
            'rim_type' => RimType::class,
            'status' => DepositStatus::class,
            'with_rims' => 'boolean',
            'checked_in_at' => 'datetime',
            'picking_requested_at' => 'datetime',
            'picking_due_at' => 'datetime',
            'prepared_at' => 'datetime',
            'checked_out_at' => 'datetime',
            'warnings_json' => 'array',
            'tread_depth_fl_mm' => 'decimal:1',
            'tread_depth_fr_mm' => 'decimal:1',
            'tread_depth_rl_mm' => 'decimal:1',
            'tread_depth_rr_mm' => 'decimal:1',
        ];
    }

    /** @return BelongsTo<Vehicle, $this> */
    public function vehicle(): BelongsTo
    {
        return $this->belongsTo(Vehicle::class, 'vehicle_id');
    }

    /** @return BelongsTo<Contact, $this> */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /** @return BelongsTo<StorageTariff, $this> */
    public function tariff(): BelongsTo
    {
        return $this->belongsTo(StorageTariff::class, 'storage_fee_tariff_id');
    }

    /**
     * Tread depths by wheel position value (fl, fr, rl, rr) as floats; null for a wheel without a reading.
     *
     * @return array<string, float|null>
     */
    public function treadDepths(): array
    {
        $depths = [];

        foreach (WheelPosition::cases() as $position) {
            $value = $this->{$position->treadColumn()};
            $depths[$position->value] = $value === null ? null : (float) $value;
        }

        return $depths;
    }
}
