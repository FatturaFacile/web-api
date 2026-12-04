<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use App\Models\Tenant;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * The share of one run line charged to a member: its own demand, the value of that demand at its own cost and the amount allocated.
 *
 * @property string $run_id
 * @property string $run_line_id
 * @property string $member_tenant_id
 * @property float $demand_quantity
 * @property float $base_amount
 * @property float $amount
 */
final class ConsortiumAllocation extends BaseEnterpriseModel
{
    protected $table = 'purchasing_consortium_allocations';

    protected function casts(): array
    {
        return ['demand_quantity' => 'float', 'base_amount' => 'float', 'amount' => 'float'];
    }

    /**
     * @return BelongsTo<ConsortiumRunLine, $this>
     */
    public function line(): BelongsTo
    {
        return $this->belongsTo(ConsortiumRunLine::class, 'run_line_id');
    }

    /**
     * @return BelongsTo<ConsortiumRun, $this>
     */
    public function run(): BelongsTo
    {
        return $this->belongsTo(ConsortiumRun::class, 'run_id');
    }

    /**
     * @return BelongsTo<Tenant, $this>
     */
    public function memberTenant(): BelongsTo
    {
        return $this->belongsTo(Tenant::class, 'member_tenant_id');
    }
}
