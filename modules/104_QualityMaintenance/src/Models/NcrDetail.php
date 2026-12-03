<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Quality\Models\QmsNonconformity;

/**
 * Quality-maintenance details of a non-conformity of the quality module (QmsNonconformity stays the master record). extended_status refines the base status: see NcrService.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $ncr_id
 * @property string|null $product_id
 * @property string|null $lot_number
 * @property string $quantity_affected
 * @property string $quantity_defective
 * @property string|null $defect_code
 * @property string|null $containment_disposition
 * @property Carbon|null $containment_applied_at
 * @property string $estimated_cost
 * @property string $actual_cost
 * @property Carbon|null $due_date
 * @property string $extended_status
 * @property string|null $inspection_id
 */
final class NcrDetail extends BaseEnterpriseModel
{
    public const array ExtendedStatuses = ['draft', 'open', 'under_investigation', 'containment_applied', 'capa_in_progress', 'verification', 'closed', 'cancelled'];

    public const array Dispositions = ['quarantine', 'rework', 'scrap', 'use_as_is', 'return_to_supplier'];

    protected $table = 'qmc_ncr_details';

    protected function casts(): array
    {
        return [
            'quantity_affected' => 'decimal:6',
            'quantity_defective' => 'decimal:6',
            'estimated_cost' => 'decimal:2',
            'actual_cost' => 'decimal:2',
            'containment_applied_at' => 'datetime',
            'due_date' => 'date',
        ];
    }

    /**
     * @return BelongsTo<QmsNonconformity, $this>
     */
    public function ncr(): BelongsTo
    {
        return $this->belongsTo(QmsNonconformity::class, 'ncr_id');
    }
}
