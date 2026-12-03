<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Proactive alert about a guarantee or a facility (expiry, renewal notice, release request, facility utilization).
 *
 * @property string|null $bank_guarantee_id
 * @property string|null $company_id
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $credit_facility_line_id
 * @property string $alert_type
 * @property string $dedupe_key
 * @property string $severity info|warning|critical
 * @property CarbonInterface $due_date
 * @property array<string, mixed>|null $params
 * @property string $status open|acknowledged|resolved
 * @property CarbonInterface|null $acknowledged_at
 * @property string|null $acknowledged_by
 */
final class BankGuaranteeAlert extends BaseEnterpriseModel
{
    public const string OPEN = 'open';

    public const string ACKNOWLEDGED = 'acknowledged';

    public const string RESOLVED = 'resolved';

    public const string EXPIRY_APPROACHING = 'expiry_approaching';

    public const string EXPIRED_NOT_RELEASED = 'expired_not_released';

    public const string RENEWAL_NOTICE_DEADLINE = 'renewal_notice_deadline';

    public const string RELEASE_REQUEST_DUE = 'release_request_due';

    public const string FACILITY_UTILIZATION_HIGH = 'facility_utilization_high';

    public const string FACILITY_EXCEEDED = 'facility_exceeded';

    protected $table = 'bank_guarantee_alerts';

    protected function casts(): array
    {
        return [
            'due_date' => 'date',
            'params' => 'array',
            'acknowledged_at' => 'datetime',
        ];
    }
}
