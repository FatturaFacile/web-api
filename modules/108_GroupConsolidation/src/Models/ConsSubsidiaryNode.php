<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;

/**
 * Node of the ownership tree of the group: holding, sub-holding or subsidiary, internal or external.
 */
final class ConsSubsidiaryNode extends BaseEnterpriseModel
{
    protected $table = 'cons_subsidiary_nodes';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'is_external' => 'boolean',
            'direct_ownership_pct' => 'decimal:4',
            'effective_ownership_pct' => 'decimal:4',
            'nci_pct' => 'decimal:4',
            'consolidation_method' => ConsolidationMethod::class,
            'acquisition_date' => 'date',
            'acquisition_cost' => 'decimal:4',
            'net_equity_at_acquisition' => 'decimal:4',
            'fair_value_stepup' => 'decimal:4',
            'goodwill_policy' => GoodwillPolicy::class,
            'goodwill_amortization_years' => 'integer',
            'tax_rate_pct' => 'decimal:4',
        ];
    }


    /** @return BelongsTo<ConsPerimeter, $this> */
    public function perimeter(): BelongsTo
    {
        return $this->belongsTo(ConsPerimeter::class, 'perimeter_id');
    }

    /** @return HasOne<ConsReportingPackage, $this> */
    public function package(): HasOne
    {
        return $this->hasOne(ConsReportingPackage::class, 'node_id');
    }
}
