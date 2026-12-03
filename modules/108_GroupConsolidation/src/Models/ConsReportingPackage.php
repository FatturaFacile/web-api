<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\GroupConsolidation\Domain\Enums\PackageSource;

/**
 * Trial balance of an entity for the period, extracted from its ledger or imported (CSV, Excel, JSON).
 */
final class ConsReportingPackage extends BaseEnterpriseModel
{
    protected $table = 'cons_reporting_packages';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'source' => PackageSource::class,
            'lines_count' => 'integer',
            'total_debit' => 'decimal:4',
            'total_credit' => 'decimal:4',
            'is_balanced' => 'boolean',
            'imported_at' => 'datetime',
        ];
    }


    /** @return HasMany<ConsReportingPackageLine, $this> */
    public function lines(): HasMany
    {
        return $this->hasMany(ConsReportingPackageLine::class, 'package_id')->orderBy('line_no');
    }
}
