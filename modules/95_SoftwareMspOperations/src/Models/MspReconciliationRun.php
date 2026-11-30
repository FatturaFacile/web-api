<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\CloudVendor;

/**
 * Run of the comparison between a distributor bill and the billed subscriptions.
 *
 * @property CloudVendor $vendor
 * @property string $min_margin_percent
 * @property Carbon|null $ran_at
 * @property array<string, mixed>|null $summary
 */
final class MspReconciliationRun extends BaseEnterpriseModel
{
    protected $table = 'msp_reconciliation_runs';

    protected function casts(): array
    {
        return [
            'vendor' => CloudVendor::class,
            'min_margin_percent' => 'decimal:2',
            'ran_at' => 'datetime',
            'summary' => 'array',
        ];
    }

    /**
     * @return BelongsTo<MspDistributorInvoice, $this>
     */
    public function invoice(): BelongsTo
    {
        return $this->belongsTo(MspDistributorInvoice::class, 'distributor_invoice_id');
    }

    /**
     * @return HasMany<MspReconciliationFinding, $this>
     */
    public function findings(): HasMany
    {
        return $this->hasMany(MspReconciliationFinding::class, 'msp_reconciliation_run_id');
    }
}
