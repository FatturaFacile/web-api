<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Models\MspKpiSnapshot;

/**
 * A daily snapshot of the executive indicators.
 *
 * @mixin MspKpiSnapshot
 */
final class KpiSnapshotResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'snapshot_date' => $this->snapshot_date->toDateString(),
            'mrr' => (float) $this->getRawOriginal('mrr'),
            'arr' => (float) $this->getRawOriginal('arr'),
            'active_customers' => $this->active_customers,
            'logo_churn_percent' => (float) $this->getRawOriginal('logo_churn_percent'),
            'net_revenue_churn_percent' => (float) $this->getRawOriginal('net_revenue_churn_percent'),
            'sla_compliance_percent' => (float) $this->getRawOriginal('sla_compliance_percent'),
            'burn_rate_hours_30d' => (float) $this->getRawOriginal('burn_rate_hours_30d'),
            'hours_balance_total' => (float) $this->getRawOriginal('hours_balance_total'),
        ];
    }
}
