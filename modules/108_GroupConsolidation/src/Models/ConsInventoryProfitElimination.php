<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\GroupConsolidation\Domain\Enums\LotKind;
use Modules\GroupConsolidation\Domain\Enums\LotSource;

/**
 * Intercompany inventory lot or fixed asset transfer with the unrealized profit and the deferred tax asset.
 */
final class ConsInventoryProfitElimination extends BaseEnterpriseModel
{
    protected $table = 'cons_inventory_profit_eliminations';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'kind' => LotKind::class,
            'source' => LotSource::class,
            'original_quantity' => 'decimal:4',
            'remaining_quantity' => 'decimal:4',
            'unit_transfer_price' => 'decimal:4',
            'remaining_value' => 'decimal:4',
            'seller_carrying_value' => 'decimal:4',
            'seller_margin_pct' => 'decimal:4',
            'useful_life_years' => 'integer',
            'years_elapsed' => 'decimal:2',
            'buyer_tax_rate_pct' => 'decimal:4',
            'upi_amount' => 'decimal:4',
            'dta_amount' => 'decimal:4',
            'depreciation_adjustment' => 'decimal:4',
        ];
    }
}
