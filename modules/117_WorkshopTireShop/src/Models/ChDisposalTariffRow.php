<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\WorkshopTireShop\Domain\Enums\TireCategory;
use Modules\WorkshopTireShop\Domain\Enums\VatRegime;

/**
 * Swiss advance disposal fee (vRG) by tire category. Rows without a company are the global reference rows (read only).
 *
 * @property string $code
 * @property TireCategory $tire_category
 * @property string $amount_per_unit
 * @property string $currency
 * @property CarbonInterface $valid_from
 * @property CarbonInterface|null $valid_to
 * @property VatRegime $vat_regime
 * @property bool $is_indicative
 * @property string|null $reference_note
 */
final class ChDisposalTariffRow extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'wts_ch_disposal_tariffs';

    protected function casts(): array
    {
        return [
            'tire_category' => TireCategory::class,
            'amount_per_unit' => 'decimal:2',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'vat_regime' => VatRegime::class,
            'is_indicative' => 'boolean',
        ];
    }
}
