<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\Warehouse;

/**
 * A carrier appointment on a dock: the slot, the cargo, the carrier and the vehicle, the self-booking link (only the SHA-256 of the token is stored) and the signed gate QR code.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $warehouse_id
 * @property string|null $loading_dock_id
 * @property string $booking_reference
 * @property string $direction
 * @property Carbon|null $appointment_date
 * @property Carbon|null $scheduled_start_at
 * @property Carbon|null $scheduled_end_at
 * @property int $calculated_duration_minutes
 * @property string $reference_type
 * @property string|null $reference_id
 * @property string|null $reference_number
 * @property int $pallet_count
 * @property int $parcel_count
 * @property string|null $cargo_notes
 * @property bool $requires_cold_chain
 * @property array<int, string>|null $special_equipment_needed
 * @property string|null $carrier_company_name
 * @property string|null $tractor_plate
 * @property string|null $trailer_plate
 * @property string|null $driver_name
 * @property string|null $driver_phone
 * @property string|null $driver_email
 * @property string $driver_language
 * @property string|null $booking_token
 * @property Carbon|null $token_expires_at
 * @property string|null $qr_access_code
 * @property string $status
 * @property string|null $cancellation_reason
 * @property bool $adr_has_dangerous_goods
 * @property float $adr_total_points
 * @property bool $adr_requires_full_adr
 * @property bool $adr_blocked
 * @property array<string, mixed>|null $adr_assessment
 * @property Carbon|null $adr_checked_at
 * @property list<array{product_id: string, quantity: float|int|string}>|null $adr_items
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 */
final class DockAppointment extends BaseEnterpriseModel
{
    protected $table = 'dock_appointments';

    /** @var list<string> */
    protected $hidden = ['booking_token'];

    protected function casts(): array
    {
        return [
            'appointment_date' => 'date',
            'scheduled_start_at' => 'datetime',
            'scheduled_end_at' => 'datetime',
            'calculated_duration_minutes' => 'integer',
            'pallet_count' => 'integer',
            'parcel_count' => 'integer',
            'requires_cold_chain' => 'boolean',
            'special_equipment_needed' => 'array',
            'token_expires_at' => 'datetime',
            'adr_has_dangerous_goods' => 'boolean',
            'adr_total_points' => 'float',
            'adr_requires_full_adr' => 'boolean',
            'adr_blocked' => 'boolean',
            'adr_assessment' => 'array',
            'adr_checked_at' => 'datetime',
            'adr_items' => 'array',
        ];
    }

    /**
     * @return BelongsTo<LoadingDock, $this>
     */
    public function dock(): BelongsTo
    {
        return $this->belongsTo(LoadingDock::class, 'loading_dock_id');
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }

    /**
     * @return HasOne<YardMovement, $this>
     */
    public function yardMovement(): HasOne
    {
        return $this->hasOne(YardMovement::class, 'dock_appointment_id');
    }

    /**
     * @return HasOne<DwellTimeLog, $this>
     */
    public function dwellLog(): HasOne
    {
        return $this->hasOne(DwellTimeLog::class, 'dock_appointment_id');
    }

    /**
     * @return HasMany<DwellTimeMilestone, $this>
     */
    public function milestones(): HasMany
    {
        return $this->hasMany(DwellTimeMilestone::class, 'dock_appointment_id')->orderBy('sequence');
    }
}
