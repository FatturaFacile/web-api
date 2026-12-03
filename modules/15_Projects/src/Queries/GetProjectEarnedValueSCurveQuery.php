<?php

declare(strict_types=1);

namespace Modules\Projects\Queries;

use Modules\Projects\Models\EarnedValueAndWipValuation;

final class GetProjectEarnedValueSCurveQuery
{
    /**
     * @return list<array<string, mixed>>
     */
    public function execute(string $tenantId, string $projectId): array
    {
        return EarnedValueAndWipValuation::query()
            ->where('tenant_id', $tenantId)
            ->where('project_id', $projectId)
            ->orderBy('as_of_date')
            ->get()
            ->map(static fn (EarnedValueAndWipValuation $v): array => [
                'as_of_date' => $v->as_of_date->toDateString(),
                'pv_bcws' => (float) $v->pv_bcws,
                'ev_bcwp' => (float) $v->ev_bcwp,
                'ac_acwp' => (float) $v->ac_acwp,
                'eac' => (float) $v->eac,
                'cpi' => (float) $v->cpi,
                'spi' => (float) $v->spi,
                'poc_pct' => (float) $v->poc_pct,
            ])
            ->values()
            ->all();
    }
}
