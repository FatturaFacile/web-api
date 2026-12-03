<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\CloudVendor;

/**
 * Bill of a cloud distributor, entered or imported, to be reconciled with the subscriptions billed to the customers.
 *
 * @property CloudVendor $vendor
 * @property Carbon|null $period_start
 * @property Carbon|null $period_end
 * @property string $total_cost
 */
final class MspDistributorInvoice extends BaseEnterpriseModel
{
    protected $table = 'msp_distributor_invoices';

    protected function casts(): array
    {
        return [
            'vendor' => CloudVendor::class,
            'period_start' => 'date',
            'period_end' => 'date',
            'total_cost' => 'decimal:2',
        ];
    }

    /**
     * @return HasMany<MspDistributorInvoiceLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(MspDistributorInvoiceLine::class, 'distributor_invoice_id');
    }

    /**
     * @return HasMany<MspReconciliationRun, $this>
     */
    public function runs(): HasMany
    {
        return $this->hasMany(MspReconciliationRun::class, 'distributor_invoice_id');
    }
}
