<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\FxHedgingTreasury\Domain\Enums\FinancingCategory;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourDirection;

/**
 * Annual ESTV / AFC safe harbour interest rate of the circular on advances and loans to and from related parties.
 *
 * @property int $fiscal_year
 * @property string $currency
 * @property SafeHarbourDirection $direction
 * @property FinancingCategory $category
 * @property string|null $min_lending_rate
 * @property string|null $max_borrowing_rate
 * @property string|null $circular_reference
 * @property string|null $notes
 */
final class EstvSafeHarbourRate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'fxh_estv_safe_harbour_rates';

    protected function casts(): array
    {
        return [
            'fiscal_year' => 'integer',
            'direction' => SafeHarbourDirection::class,
            'category' => FinancingCategory::class,
            'min_lending_rate' => 'decimal:4',
            'max_borrowing_rate' => 'decimal:4',
        ];
    }
}
