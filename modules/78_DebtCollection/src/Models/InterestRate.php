<?php

declare(strict_types=1);

namespace Modules\DebtCollection\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Support\Carbon;

/**
 * A late-payment interest rate valid over a period; global rows are the statutory defaults.
 *
 * @property string $jurisdiction
 * @property string $kind
 * @property string $base_rate_percent
 * @property string $markup_percent
 * @property Carbon $effective_from
 * @property Carbon|null $effective_to
 * @property string|null $notes
 */
final class InterestRate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'dc_interest_rates';

    protected function casts(): array
    {
        // `date:Y-m-d` stores a bare date on every driver; a plain `date` cast writes a time part on SQLite, so the
        // exact-match lookup of the idempotent seeder (and any period lookup) would never find the stored row.
        return ['base_rate_percent' => 'decimal:4', 'markup_percent' => 'decimal:4', 'effective_from' => 'date:Y-m-d', 'effective_to' => 'date:Y-m-d'];
    }
}
