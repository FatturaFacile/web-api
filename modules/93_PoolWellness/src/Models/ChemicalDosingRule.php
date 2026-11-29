<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\PoolWellness\Domain\Enums\CalculationMode;
use Modules\PoolWellness\Domain\Enums\ChemicalCode;
use Modules\PoolWellness\Domain\Enums\DosingTarget;

/**
 * Dosing rule of a chemical: global reference rows (tenant_id null) and company rows linked to the ERP warehouse product with its active concentration.
 *
 * @property string $code
 * @property ChemicalCode $chemical_code
 * @property string|null $product_id
 * @property string|null $product_name
 * @property string $concentration_percent
 * @property DosingTarget $target
 * @property CalculationMode $calculation_mode
 * @property string $amount_per_m3
 * @property string $per_delta
 * @property string $unit
 * @property int $priority
 * @property bool $is_active
 */
final class ChemicalDosingRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'pool_chemical_dosing_rules';

    protected function casts(): array
    {
        return [
            'chemical_code' => ChemicalCode::class,
            'target' => DosingTarget::class,
            'calculation_mode' => CalculationMode::class,
            'concentration_percent' => 'decimal:2',
            'amount_per_m3' => 'decimal:4',
            'per_delta' => 'decimal:4',
            'priority' => 'integer',
            'is_active' => 'boolean',
        ];
    }
}
