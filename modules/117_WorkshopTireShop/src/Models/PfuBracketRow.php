<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\WorkshopTireShop\Domain\Enums\VatRegime;

/**
 * PFU contribution bracket (Italy, D.M. 82/2011) by tire weight. Rows without a company are the global reference rows (read only).
 *
 * @property string $code
 * @property string $min_weight_kg
 * @property string $max_weight_kg
 * @property string $contribution_amount
 * @property string $currency
 * @property CarbonInterface $valid_from
 * @property CarbonInterface|null $valid_to
 * @property VatRegime $vat_regime
 * @property bool $is_indicative
 * @property string|null $reference_note
 */
final class PfuBracketRow extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'wts_pfu_brackets';

    protected function casts(): array
    {
        return [
            'min_weight_kg' => 'decimal:2',
            'max_weight_kg' => 'decimal:2',
            'contribution_amount' => 'decimal:2',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'vat_regime' => VatRegime::class,
            'is_indicative' => 'boolean',
        ];
    }
}
