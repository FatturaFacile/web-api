<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Internal transfer invoice between two separate VAT activities of the same company (Art. 36 co. 5 DPR 633/72, TD27): output VAT on the transferring
 * activity, deductible input VAT (after the pro-rata of the receiving activity) on the receiving one. It never counts as external revenue.
 *
 * @property string $from_activity_id
 * @property string $to_activity_id
 * @property string|null $branch_id
 * @property string|null $sequence_id
 * @property string $document_number
 * @property CarbonInterface $transfer_date
 * @property string $description
 * @property float $taxable_amount
 * @property float $vat_rate
 * @property float $vat_amount
 * @property float $deduction_percentage
 * @property float $deductible_vat
 * @property string|null $sales_register_entry_id
 * @property string|null $purchase_register_entry_id
 * @property string|null $created_by
 */
final class Art36InternalTransfer extends BaseEnterpriseModel
{
    protected $table = 'art36_internal_transfers';

    protected function casts(): array
    {
        return [
            'transfer_date' => 'date:Y-m-d',
            'taxable_amount' => 'float',
            'vat_rate' => 'float',
            'vat_amount' => 'float',
            'deduction_percentage' => 'float',
            'deductible_vat' => 'float',
        ];
    }

    /**
     * @return BelongsTo<SeparateVatActivityArt36, $this>
     */
    public function fromActivity(): BelongsTo
    {
        return $this->belongsTo(SeparateVatActivityArt36::class, 'from_activity_id');
    }

    /**
     * @return BelongsTo<SeparateVatActivityArt36, $this>
     */
    public function toActivity(): BelongsTo
    {
        return $this->belongsTo(SeparateVatActivityArt36::class, 'to_activity_id');
    }
}
