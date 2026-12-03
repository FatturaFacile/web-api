<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\DebtAndLeasing\Domain\Enums\ReferenceBenchmark;

/**
 * A benchmark fixing (SARON, EURIBOR 3M/6M, TEGM) of one day, so variable-rate recalculations and usury checks are
 * deterministic and auditable.
 *
 * @property ReferenceBenchmark $benchmark
 * @property string|null $company_id
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string $category
 * @property CarbonInterface $fixing_date
 * @property string $rate_percent
 * @property string|null $source
 */
final class ReferenceInterestRate extends BaseEnterpriseModel
{
    /** Market fixings are shared by every company: the seeded rows have no tenant, a company can add or override its own. */
    use AllowsGlobalRecords;

    protected $table = 'reference_interest_rates';

    protected function casts(): array
    {
        return [
            'benchmark' => ReferenceBenchmark::class,
            'fixing_date' => 'date',
            'rate_percent' => 'decimal:6',
        ];
    }
}
