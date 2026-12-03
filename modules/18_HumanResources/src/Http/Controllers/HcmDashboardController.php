<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Controllers;

use App\Http\Controllers\Controller;
use Modules\HumanResources\Http\Requests\HcmDashboardRequest;
use Modules\HumanResources\Http\Resources\HcmDashboardResource;
use Modules\HumanResources\Services\Dashboard\HcmDashboardService;
use OpenApi\Attributes as OA;

/**
 * The HCM dashboard of the active company.
 */
final class HcmDashboardController extends Controller
{
    public function __construct(private readonly HcmDashboardService $dashboard) {}

    /**
     * The HCM dashboard.
     */
    #[OA\Get(
        path: '/api/v1/hr/hcm-dashboard',
        operationId: 'getHrHcmDashboard',
        description: 'Headcount (total, active, probation, on leave, suspended, terminated in the last 12 months, by employment type and top departments), what expires within the window (contracts, probations, work permits, safety certificates, PPE replacements, medical visits), the leave requests waiting for approval and the readiness of the payroll month (default the previous month). Computed on request, never cached.',
        summary: 'HCM dashboard',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Human Resources'],
        parameters: [
            new OA\Parameter(name: 'days', in: 'query', required: false, schema: new OA\Schema(type: 'integer', minimum: 1, maximum: 365, default: 60)),
            new OA\Parameter(name: 'year', in: 'query', required: false, schema: new OA\Schema(type: 'integer')),
            new OA\Parameter(name: 'month', in: 'query', required: false, schema: new OA\Schema(type: 'integer', minimum: 1, maximum: 12)),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Dashboard', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/HrUnprocessable', response: 422),
        ]
    )]
    public function show(HcmDashboardRequest $request): HcmDashboardResource
    {
        $validated = $request->validated();

        return new HcmDashboardResource($this->dashboard->build(
            $request->days(),
            isset($validated['year']) ? (int) $validated['year'] : null,
            isset($validated['month']) ? (int) $validated['month'] : null,
        ));
    }
}
