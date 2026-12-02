<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\TransferPricing\Domain\Enums\JurisdictionAxis;
use Modules\TransferPricing\Domain\Enums\ProfitLevelIndicator;
use Modules\TransferPricing\Domain\Enums\ServiceCategory;
use Modules\TransferPricing\Domain\Enums\TpMethod;

/**
 * OECD arm's length interquartile range of a benchmark study. Global rows (null tenant) are the shared reference corridors, read-only for the tenants.
 *
 * @property ServiceCategory $service_category
 * @property TpMethod $tp_method
 * @property ProfitLevelIndicator $profit_level_indicator
 * @property int $fiscal_year
 * @property JurisdictionAxis $jurisdiction_axis
 * @property string $study_reference
 * @property int $sample_size
 * @property string $min_value
 * @property string $q1_value
 * @property string $median_value
 * @property string $q3_value
 * @property string $max_value
 * @property string|null $notes
 * @property bool $is_active
 */
final class BenchmarkCorridor extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tp_benchmark_corridors';

    protected function casts(): array
    {
        return [
            'service_category' => ServiceCategory::class,
            'tp_method' => TpMethod::class,
            'profit_level_indicator' => ProfitLevelIndicator::class,
            'jurisdiction_axis' => JurisdictionAxis::class,
            'fiscal_year' => 'integer',
            'sample_size' => 'integer',
            'min_value' => 'decimal:4',
            'q1_value' => 'decimal:4',
            'median_value' => 'decimal:4',
            'q3_value' => 'decimal:4',
            'max_value' => 'decimal:4',
            'is_active' => 'boolean',
        ];
    }

    public function isGlobal(): bool
    {
        return $this->tenant_id === null;
    }
}
