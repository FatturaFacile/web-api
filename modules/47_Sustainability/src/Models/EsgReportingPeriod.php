<?php

declare(strict_types=1);

namespace Modules\Sustainability\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A reporting period (normally a financial year) with the denominators of the intensity ratios. A closed period locks
 * the activity data and the KPI values dated inside it.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $name
 * @property Carbon $starts_on
 * @property Carbon $ends_on
 * @property string $status
 * @property string|null $revenue
 * @property string $currency
 * @property string|null $employees_fte
 * @property Carbon|null $closed_at
 * @property string|null $closed_by
 * @property string|null $legal_entity_id
 * @property int|null $year
 * @property string $standard
 * @property string|null $verified_by
 * @property Carbon|null $verified_at
 * @property Carbon|null $published_at
 * @property string|null $notes
 */
final class EsgReportingPeriod extends BaseEnterpriseModel
{
    public const string Open = 'open';

    public const string Closed = 'closed';

    public const string Verified = 'verified';

    public const string Published = 'published';

    /** @var list<string> */
    public const array Statuses = [self::Open, self::Verified, self::Published, self::Closed];

    /** Statuses that freeze the activity data of the period. */
    public const array LockedStatuses = [self::Published, self::Closed];

    public const string StandardEfragVsme = 'EFRAG_VSME';

    public const string StandardCsrdEsrs = 'EU_CSRD_ESRS';

    public const string StandardSwissCo = 'CH_CO_964a_TCFD';

    /** @var list<string> */
    public const array Standards = [self::StandardEfragVsme, self::StandardCsrdEsrs, self::StandardSwissCo];

    protected $table = 'esg_reporting_periods';

    protected function casts(): array
    {
        return [
            'starts_on' => 'date',
            'ends_on' => 'date',
            'closed_at' => 'datetime',
            'verified_at' => 'datetime',
            'published_at' => 'datetime',
            'year' => 'integer',
            'revenue' => 'decimal:2',
            'employees_fte' => 'decimal:2',
        ];
    }

    public function isOpen(): bool
    {
        return $this->status === self::Open;
    }
}
