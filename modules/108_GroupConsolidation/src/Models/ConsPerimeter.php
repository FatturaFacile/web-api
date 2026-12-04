<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\GroupConsolidation\Domain\Enums\AccountingStandard;
use Modules\GroupConsolidation\Domain\Enums\PerimeterStatus;

/**
 * Consolidation perimeter of a fiscal year: holding company, presentation currency, accounting standard and life cycle status.
 */
final class ConsPerimeter extends BaseEnterpriseModel
{
    protected $table = 'cons_perimeters';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'accounting_standard' => AccountingStandard::class,
            'status' => PerimeterStatus::class,
            'period_start' => 'date',
            'period_end' => 'date',
            'fiscal_year' => 'integer',
            'fx_tolerance' => 'decimal:4',
            'in_transit_tolerance' => 'decimal:4',
            'executed_at' => 'datetime',
            'finalized_at' => 'datetime',
        ];
    }


    /** @return HasMany<ConsSubsidiaryNode, $this> */
    public function nodes(): HasMany
    {
        return $this->hasMany(ConsSubsidiaryNode::class, 'perimeter_id');
    }
}
