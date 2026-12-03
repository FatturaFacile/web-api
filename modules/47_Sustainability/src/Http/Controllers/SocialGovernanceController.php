<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\Sustainability\Http\Controllers\Concerns\InteractsWithSustainability;
use Modules\Sustainability\Http\Requests\SocialGovernanceOverrideRequest;
use Modules\Sustainability\Http\Resources\SocialGovernanceResource;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Services\SocialGovernanceService;
use OpenApi\Attributes as OA;

/**
 * The social (S) and governance (G) metrics of a reporting period, synced from the HR, health and safety and compliance modules.
 */
final class SocialGovernanceController extends Controller
{
    use InteractsWithSustainability;

    public function __construct(private readonly SocialGovernanceService $metrics) {}

    #[OA\Get(path: '/api/v1/sustainability/periods/{id}/social-governance', operationId: 'getEsgSocialGovernance', description: 'The latest social and governance snapshot of the period: headcount and FTE, gender distribution, gender pay gap, turnover, training hours, injury frequency and severity rates, Model 231 / ICS compliance and whistleblowing status. The data is null until a sync ran.', summary: 'Social and governance metrics of a period', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 200, description: 'Latest snapshot or null', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object', nullable: true)])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
    ])]
    public function show(string $id): JsonResponse
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('view', $period);
        $snapshot = $this->metrics->latest($period);

        return response()->json(['data' => $snapshot === null ? null : (new SocialGovernanceResource($snapshot))->resolve()]);
    }

    #[OA\Post(path: '/api/v1/sustainability/periods/{id}/social-governance/sync', operationId: 'syncEsgSocialGovernance', description: 'Pull the HR, health and safety, training and compliance metrics into a new snapshot. Modules without records yield empty metrics, never an error.', summary: 'Sync the social and governance metrics', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 201, description: 'New snapshot', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function sync(string $id): JsonResponse
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('update', $period);

        return (new SocialGovernanceResource($this->metrics->sync($period, $this->userId())))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/sustainability/periods/{id}/social-governance/override', operationId: 'overrideEsgSocialGovernance', description: 'Add a snapshot with manually corrected metrics and the reason of the correction.', summary: 'Override the social and governance metrics', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Sustainability'], parameters: [new OA\Parameter(ref: '#/components/parameters/SustainabilityId')], responses: [
        new OA\Response(response: 201, description: 'New snapshot', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SustainabilityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SustainabilityForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SustainabilityNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SustainabilityUnprocessable', response: 422),
    ])]
    public function override(SocialGovernanceOverrideRequest $request, string $id): JsonResponse
    {
        $period = EsgReportingPeriod::query()->findOrFail($id);
        $this->authorize('update', $period);

        return (new SocialGovernanceResource($this->metrics->override($period, $request->validated(), $this->userId())))->response()->setStatusCode(Response::HTTP_CREATED);
    }
}
