<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Row of the goodwill (or badwill) schedule of an entity for a fiscal year.
 */
final class ConsGoodwillSchedule extends BaseEnterpriseModel
{
    protected $table = 'cons_goodwill_schedules';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'fiscal_year' => 'integer',
            'initial_difference' => 'decimal:4',
            'fair_value_stepup' => 'decimal:4',
            'opening' => 'decimal:4',
            'amortization' => 'decimal:4',
            'impairment' => 'decimal:4',
            'accumulated_amortization' => 'decimal:4',
            'net_book_value' => 'decimal:4',
        ];
    }
}
