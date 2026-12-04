<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\Sustainability\Http\Controllers\Concerns\InteractsWithSustainability;
use Modules\Sustainability\Http\Requests\UtilityBillImportRequest;
use Modules\Sustainability\Http\Resources\EmissionEntryResource;
use Modules\Sustainability\Http\Resources\ReportingPeriodResource;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Services\CarbonFootprintService;
use Modules\Sustainability\Services\PeriodEmissionsSyncService;
use Modules\Sustainability\Services\ReportingPeriodService;
use Modules\Sustainability\Services\SocialGovernanceService;
use Modules\Sustainability\Services\UtilityBillImportService;
use OpenApi\Attributes as OA;

/**
 * The ESG and carbon cockpit of a reporting period: the carbon footprint, the automatic GHG calculation from the ERP data,
 * the utility bill import and the sign-off workflow (Open -> Verified -> Published).
 */
final class CockpitController extends Controller
{
    use InteractsWithSustainability;

    public function __construct(
        private readonly CarbonFootprintService $footprint,
        private readonly PeriodEmissionsSyncService $sync,
        private readonly UtilityBillImportService $bills,
        private readonly ReportingPeriodService $periods,
        private readonly SocialGovernanceService $socialGovernance,
    ) {}

    #[OA\Get(path: '/api/v1/sustainability/periods/{id}/footprint', operationId: 'getEsgCarbonFootprint', description: 'Carbon footprint of the period: totals in kgCO2e and tCO2e, Scope 1/2/3 split, Scope 2 location-based against market-based, GHG category breakdown, intensity per revenue and per FTE, verification coverage, year-on-year change and trend.', summary: 'Carbon footprint by scope and category', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Carbon footprint', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
    ])]
    public function footprint(string $id): JsonResponse
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('view', $period);

        return response()->json(['data' => $this->footprint->report($period)]);
    }

    #[OA\Post(path: '/api/v1/sustainability/periods/{id}/auto-calculate', operationId: 'autoCalculateEsgEmissions', description: 'Idempotent recalculation of the GHG emissions of an open period from the fleet, utility, expense, shipment and purchase data of the ERP. Verified and manual entries are kept; unverified automatic entries are refreshed or removed when their source disappeared.', summary: 'Auto-calculate the GHG emissions of a period', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Calculation summary', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function autoCalculate(string $id): JsonResponse
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('update', $period);

        return response()->json(['data' => $this->sync->sync($period, $this->userId())]);
    }

    #[OA\Post(path: '/api/v1/sustainability/periods/{id}/utility-bills', operationId: 'importEsgUtilityBill', description: 'Import the metadata of an OCR-read utility bill (kWh, Smc, litres, billing period, POD/PDR, green tariff or guarantee of origin) as traceable emission entries. Importing the same bill again replaces its unverified entries.', summary: 'Import an OCR utility bill', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 201, description: 'Emission entries of the bill', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function importUtilityBill(UtilityBillImportRequest $request, string $id): JsonResponse
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('update', $period);
        $records = $this->bills->import($period, $request->validated(), $this->userId());

        return EmissionEntryResource::collection(collect($records)->each->load('emissionFactor'))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/sustainability/periods/{id}/verify', operationId: 'verifyEsgReportingPeriod', description: 'Sign off the figures of an open period (Open to Verified). Automatic recalculation is refused afterwards.', summary: 'Verify a reporting period', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Period verified', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SustainabilityPeriod')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function verify(string $id): ReportingPeriodResource
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('approve', $period);

        $verified = $this->periods->verify($period, $this->userId());
        $this->socialGovernance->verifyLatest($verified, $this->userId());

        return new ReportingPeriodResource($verified);
    }

    #[OA\Post(path: '/api/v1/sustainability/periods/{id}/publish', operationId: 'publishEsgReportingPeriod', description: 'Publish the disclosure of a verified period (Verified to Published). A published period is locked.', summary: 'Publish a reporting period', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Period published', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SustainabilityPeriod')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function publish(string $id): ReportingPeriodResource
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('approve', $period);

        return new ReportingPeriodResource($this->periods->publish($period));
    }
}
