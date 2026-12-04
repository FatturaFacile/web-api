<?php

declare(strict_types=1);

namespace Modules\CpqConfigurator\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A production order planned from a configured instance: the BOM and the routing of the instance travel with it, no
 * re-entry. The sales order or quote that triggered it is kept as a reference.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $instance_id
 * @property string $production_order_id
 * @property string|null $sales_order_id
 * @property string|null $quote_id
 * @property string $quantity
 * @property Carbon $planned_start_date
 * @property Carbon $planned_end_date
 * @property string|null $notes
 * @property string|null $created_by
 */
final class CpqProductionHandoff extends BaseEnterpriseModel
{
    protected $table = 'cpq_production_handoffs';

    protected function casts(): array
    {
        return [
            'quantity' => 'decimal:4',
            'planned_start_date' => 'date',
            'planned_end_date' => 'date',
        ];
    }

    /**
     * @return BelongsTo<CpqConfiguredInstance, $this>
     */
    public function instance(): BelongsTo
    {
        return $this->belongsTo(CpqConfiguredInstance::class, 'instance_id');
    }
}
