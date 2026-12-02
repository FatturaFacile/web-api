<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Line of a settlement: the amount paid out of one accrued share.
 *
 * @property string $doctor_fee_settlement_id
 * @property string $doctor_fee_split_id
 * @property string $amount
 */
final class DoctorFeeSettlementItem extends BaseEnterpriseModel
{
    protected $table = 'doctor_fee_settlement_items';

    protected function casts(): array
    {
        return [
            'amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<DoctorFeeSplit, $this> */
    public function split(): BelongsTo
    {
        return $this->belongsTo(DoctorFeeSplit::class, 'doctor_fee_split_id');
    }
}
