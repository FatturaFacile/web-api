<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A line of a billing run, copied from one source record (a goods receipt line or a certified work statement) with the
 * quantity, price and VAT it was billed at.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $run_id
 * @property int $line_number
 * @property string $source_kind
 * @property string $source_id
 * @property string|null $source_header_id
 * @property string|null $source_reference
 * @property string $description
 * @property string $quantity
 * @property string|null $uom
 * @property string $unit_price
 * @property string $net_amount
 * @property string $vat_rate
 * @property string|null $vat_nature
 * @property Carbon|null $performance_date
 */
final class SelfBillingRunLine extends BaseEnterpriseModel
{
    protected $table = 'sp_self_billing_run_lines';

    protected function casts(): array
    {
        return [
            'line_number' => 'integer',
            'quantity' => 'decimal:4',
            'unit_price' => 'decimal:4',
            'net_amount' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'performance_date' => 'date',
        ];
    }

    /**
     * @return BelongsTo<SelfBillingRun, $this>
     */
    public function run(): BelongsTo
    {
        return $this->belongsTo(SelfBillingRun::class, 'run_id');
    }
}
