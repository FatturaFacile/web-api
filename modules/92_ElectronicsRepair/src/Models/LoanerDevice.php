<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\DeviceCondition;
use Modules\ElectronicsRepair\Domain\Enums\DeviceType;

/**
 * Courtesy smartphone or laptop lent to the customer while the repair lasts, tracked by IMEI / serial number.
 *
 * @property string $label
 * @property DeviceType $device_type
 * @property string $imei_or_serial
 * @property DeviceCondition $condition
 * @property string $deposit_amount
 * @property bool $is_active
 * @property string|null $current_ticket_id
 * @property Carbon|null $assigned_at
 * @property string|null $notes
 */
final class LoanerDevice extends BaseEnterpriseModel
{
    protected $table = 'erepair_loaner_devices';

    /**
     * Mirrors the column defaults so a freshly created loaner serializes without a reload.
     *
     * @var array<string, mixed>
     */
    protected $attributes = [
        'device_type' => 'SMARTPHONE',
        'condition' => 'GOOD',
        'deposit_amount' => 0,
        'is_active' => true,
    ];

    protected function casts(): array
    {
        return [
            'device_type' => DeviceType::class,
            'condition' => DeviceCondition::class,
            'deposit_amount' => 'decimal:2',
            'is_active' => 'boolean',
            'assigned_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<RepairTicket, $this>
     */
    public function currentTicket(): BelongsTo
    {
        return $this->belongsTo(RepairTicket::class, 'current_ticket_id');
    }

    public function isAvailable(): bool
    {
        return $this->is_active && $this->current_ticket_id === null;
    }
}
