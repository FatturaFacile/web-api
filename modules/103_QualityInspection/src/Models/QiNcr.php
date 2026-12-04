<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;
use Illuminate\Support\Carbon;

/**
 * A non-conformance report (NCR): what failed, how severe it is, where the goods are (quarantine), the technical disposition decided,
 * the documents the disposition generated in other modules and the cost of poor quality (COPQ).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $number
 * @property string $title
 * @property string|null $description
 * @property string $source_type
 * @property string $severity
 * @property string $status
 * @property string $disposition
 * @property string|null $disposition_notes
 * @property Carbon|null $dispositioned_at
 * @property string|null $dispositioned_by
 * @property string|null $inspection_id
 * @property string|null $product_id
 * @property string|null $lot_id
 * @property string|null $lot_code
 * @property string|null $serial_number
 * @property string|null $supplier_id
 * @property string|null $customer_id
 * @property string $quantity
 * @property string|null $unit
 * @property string|null $origin_location_id
 * @property string|null $quarantine_location_id
 * @property bool $is_quarantined
 * @property bool $concession_granted
 * @property string $currency
 * @property string $unit_cost
 * @property string $scrap_cost
 * @property string $rework_labor_cost
 * @property string $rework_material_cost
 * @property string $admin_cost
 * @property string $return_cost
 * @property string $total_copq
 * @property string|null $rework_order_id
 * @property string|null $scrap_writeoff_id
 * @property string|null $supplier_return_id
 * @property array<string, mixed>|null $linked_documents
 * @property string|null $opened_by
 * @property Carbon|null $opened_at
 * @property Carbon|null $closed_at
 */
final class QiNcr extends BaseEnterpriseModel
{
    /** @var list<string> Cost columns that add up to the total COPQ. */
    public const array CostColumns = ['scrap_cost', 'rework_labor_cost', 'rework_material_cost', 'admin_cost', 'return_cost'];

    protected $table = 'qi_ncrs';

    protected function casts(): array
    {
        return [
            'is_quarantined' => 'boolean',
            'concession_granted' => 'boolean',
            'linked_documents' => 'array',
            'dispositioned_at' => 'datetime',
            'opened_at' => 'datetime',
            'closed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<QiInspection, $this>
     */
    public function inspection(): BelongsTo
    {
        return $this->belongsTo(QiInspection::class, 'inspection_id');
    }

    /**
     * @return BelongsToMany<QiEightD, $this, QiEightDNcrLink, 'pivot'>
     */
    public function investigations(): BelongsToMany
    {
        return $this->belongsToMany(QiEightD::class, 'qi_eight_d_ncr', 'ncr_id', 'eight_d_id')->using(QiEightDNcrLink::class)->withTimestamps();
    }

    public function computeTotalCopq(): string
    {
        $total = 0.0;

        foreach (self::CostColumns as $column) {
            $total += (float) $this->{$column};
        }

        return number_format($total, 2, '.', '');
    }
}
