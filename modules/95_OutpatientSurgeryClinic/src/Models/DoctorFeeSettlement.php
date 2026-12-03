<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * Payout statement of a doctor: the collected fees liquidated together.
 *
 * @property string $clinic_staff_member_id
 * @property string $statement_number
 * @property string $total_amount
 * @property string $currency
 * @property string $status
 * @property CarbonInterface $settled_on
 * @property string|null $settled_by
 */
final class DoctorFeeSettlement extends BaseEnterpriseModel
{
    protected $table = 'doctor_fee_settlements';

    protected function casts(): array
    {
        return [
            'total_amount' => 'decimal:2',
            'settled_on' => 'date',
        ];
    }

    /** @return BelongsTo<ClinicStaffMember, $this> */
    public function staffMember(): BelongsTo
    {
        return $this->belongsTo(ClinicStaffMember::class, 'clinic_staff_member_id');
    }

    /** @return HasMany<DoctorFeeSettlementItem, $this> */
    public function items(): HasMany
    {
        return $this->hasMany(DoctorFeeSettlementItem::class, 'doctor_fee_settlement_id');
    }
}
