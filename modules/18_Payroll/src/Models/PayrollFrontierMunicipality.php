<?php

declare(strict_types=1);

namespace Modules\Payroll\Models;

use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\SoftDeletes;

/**
 * An Italian municipality with its position against the 20 km border zone of the agreement. Generic rows (no tenant) hold
 * the official list; a company can add the ones it needs. `verified` tells that the row was compared with the list.
 *
 * @property string $istat_code
 * @property string $name
 * @property string|null $province
 * @property string|null $distance_km
 * @property bool $in_border_zone
 * @property bool $verified
 */
final class PayrollFrontierMunicipality extends PayrollRecord
{
    use AllowsGlobalRecords, SoftDeletes;

    protected $table = 'payroll_frontier_municipalities';

    protected function casts(): array
    {
        return ['distance_km' => 'decimal:1', 'in_border_zone' => 'boolean', 'verified' => 'boolean'];
    }
}
