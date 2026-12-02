<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * Daily snapshot of the executive MSP indicators (MRR, ARR, churn, SLA compliance, hours burn rate).
 *
 * @property Carbon $snapshot_date
 * @property string $mrr
 * @property string $arr
 * @property int $active_customers
 * @property string $logo_churn_percent
 * @property string $net_revenue_churn_percent
 * @property string $sla_compliance_percent
 * @property string $burn_rate_hours_30d
 * @property string $hours_balance_total
 * @property array<string, mixed>|null $details
 */
final class MspKpiSnapshot extends BaseEnterpriseModel
{
    protected $table = 'msp_kpi_snapshots';

    protected function casts(): array
    {
        return [
            'snapshot_date' => 'date:Y-m-d',
            'mrr' => 'decimal:2',
            'arr' => 'decimal:2',
            'active_customers' => 'integer',
            'logo_churn_percent' => 'decimal:2',
            'net_revenue_churn_percent' => 'decimal:2',
            'sla_compliance_percent' => 'decimal:2',
            'burn_rate_hours_30d' => 'decimal:2',
            'hours_balance_total' => 'decimal:4',
            'details' => 'array',
        ];
    }
}
