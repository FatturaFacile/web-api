<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\SoftwareMspOperations\Application\Services\KpiService;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\ActionRequest;
use Modules\SoftwareMspOperations\Http\Resources\AssetResource;
use Modules\SoftwareMspOperations\Http\Resources\ContractResource;
use Modules\SoftwareMspOperations\Http\Resources\KpiSnapshotResource;
use Modules\SoftwareMspOperations\Models\MspContract;
use OpenApi\Attributes as OA;

/**
 * Executive MSP dashboard: MRR, ARR, churn, SLA compliance, prepaid-hours balances and burn rate, expiring warranties; and the daily KPI history.
 */
final class DashboardController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/msp/dashboard', operationId: 'mspDashboard', summary: 'Executive MSP dashboard', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(KpiService $kpis): JsonResponse
    {
        Gate::authorize('viewAny', MspContract::class);
        $data = $kpis->dashboard();
        $kpi = $data['kpis'];

        return $this->successResponse([
            'currency' => $kpi['currency'],
            'kpis' => [
                'mrr' => (float) $kpi['mrr'],
                'arr' => (float) $kpi['arr'],
                'active_customers' => $kpi['active_customers'],
                'logo_churn_percent' => (float) $kpi['logo_churn_percent'],
                'net_revenue_churn_percent' => (float) $kpi['net_revenue_churn_percent'],
                'sla_compliance_percent' => (float) $kpi['sla_compliance_percent'],
                'burn_rate_hours_30d' => (float) $kpi['burn_rate_hours_30d'],
                'hours_balance_total' => (float) $kpi['hours_balance_total'],
                'active_contracts' => $kpi['active_contracts'],
                'low_balance_contracts' => $kpi['low_balance_contracts']->count(),
                'open_sla_breaches' => $kpi['open_sla_breaches'],
                'unbilled_leakage' => (float) $kpi['unbilled_leakage'],
            ],
            'trend' => $data['trend']->map(static fn ($snapshot): array => ['date' => $snapshot->snapshot_date?->toDateString(), 'mrr' => (float) $snapshot->getRawOriginal('mrr'), 'arr' => (float) $snapshot->getRawOriginal('arr'), 'sla_compliance_percent' => (float) $snapshot->getRawOriginal('sla_compliance_percent')])->all(),
            'low_balance_contracts' => ContractResource::collection($kpi['low_balance_contracts'])->resolve(),
            'expiring_assets' => AssetResource::collection($data['expiring_assets'])->resolve(),
            'hours_balances' => ContractResource::collection($data['hours_balances'])->resolve(),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/msp/kpis/history', operationId: 'mspKpiHistory', summary: 'Daily KPI snapshots', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Snapshots')])]
    public function history(Request $request, KpiService $kpis): JsonResponse
    {
        Gate::authorize('viewAny', MspContract::class);

        return $this->listed(KpiSnapshotResource::collection($kpis->history($request->query('from') !== null ? (string) $request->query('from') : null, $request->query('to') !== null ? (string) $request->query('to') : null))->resolve());
    }

    #[OA\Post(path: '/api/v1/msp/kpis/snapshot', operationId: 'mspKpiSnapshot', summary: 'Take the KPI snapshot of today', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Snapshot')])]
    public function snapshot(ActionRequest $request, KpiService $kpis): JsonResponse
    {
        Gate::authorize('create', MspContract::class);

        return $this->createdResponse(new KpiSnapshotResource($kpis->snapshot(null, $this->userId())), $this->message('snapshot_saved'));
    }
}
