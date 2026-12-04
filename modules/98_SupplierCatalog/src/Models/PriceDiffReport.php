<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Procurement\Models\Supplier;

/**
 * Price changes found by one import against the previous state of the catalogue and the promoted products.
 *
 * @property string $import_id
 * @property string $supplier_id
 * @property float $threshold_percent
 * @property int $items_compared
 * @property int $items_changed
 * @property int $items_above_threshold
 * @property int $items_new
 * @property int $promoted_impacted
 * @property string $status
 * @property CarbonInterface|null $generated_at
 */
final class PriceDiffReport extends BaseEnterpriseModel
{
    protected $table = 'catalog_price_diff_reports';

    protected function casts(): array
    {
        return [
            'threshold_percent' => 'float',
            'items_compared' => 'integer',
            'items_changed' => 'integer',
            'items_above_threshold' => 'integer',
            'items_new' => 'integer',
            'promoted_impacted' => 'integer',
            'generated_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<CatalogImport, $this>
     */
    public function import(): BelongsTo
    {
        return $this->belongsTo(CatalogImport::class, 'import_id');
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }

    /**
     * @return HasMany<PriceDiffItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(PriceDiffItem::class, 'report_id');
    }
}
