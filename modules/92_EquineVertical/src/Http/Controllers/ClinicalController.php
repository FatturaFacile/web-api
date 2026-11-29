<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EquineVertical\Application\Commands\CompletePrePurchaseExamPpeCommand;
use Modules\EquineVertical\Application\Commands\RecordEquineClinicalVisitCommand;
use Modules\EquineVertical\Application\Handlers\ClinicalHandler;
use Modules\EquineVertical\Application\Queries\ClinicalQueries;
use Modules\EquineVertical\Http\Controllers\Concerns\InteractsWithEquine;
use Modules\EquineVertical\Http\Requests\CompletePpeRequest;
use Modules\EquineVertical\Http\Requests\RecordVisitRequest;
use Modules\EquineVertical\Http\Requests\SavePpeRequest;
use Modules\EquineVertical\Http\Resources\PpeResource;
use Modules\EquineVertical\Http\Resources\VisitResource;
use Modules\EquineVertical\Models\ClinicalVisit;
use OpenApi\Attributes as OA;

/**
 * Clinical visits and the 5 stage pre-purchase examination (PPE) with its signed legal report.
 */
final class ClinicalController extends Controller
{
    use ApiResponse;
    use InteractsWithEquine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/equine/visits', operationId: 'equineVisitsIndex', summary: 'Clinical visits (filter by dossier_id, visit_type)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Visits')])]
    public function index(ClinicalQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ClinicalVisit::class);

        return $this->paged($queries->visits($this->filters(), $this->perPage()), VisitResource::class);
    }

    #[OA\Post(path: '/api/v1/equine/visits', operationId: 'equineVisitsStore', summary: 'Record a clinical visit (AAEP lameness per limb, hospitalization)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Visit')])]
    public function store(RecordVisitRequest $request, ClinicalHandler $handler): JsonResponse
    {
        Gate::authorize('create', ClinicalVisit::class);
        $visit = $handler->recordVisit(RecordEquineClinicalVisitCommand::fromArray($request->validated(), $this->userId()));

        return $this->createdResponse(new VisitResource($visit), $this->message('visit_saved'));
    }

    #[OA\Get(path: '/api/v1/equine/visits/{id}', operationId: 'equineVisitsShow', summary: 'One clinical visit', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Visit')])]
    public function show(string $id, ClinicalQueries $queries): JsonResponse
    {
        $visit = $queries->visit($id);
        Gate::authorize('view', $visit);

        return $this->successResponse(new VisitResource($visit), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/equine/visits/{id}/ppe', operationId: 'equinePpeSave', summary: 'Save the stages of the pre-purchase examination entered so far', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Pre-purchase examination')])]
    public function savePpe(SavePpeRequest $request, string $id, ClinicalHandler $handler, ClinicalQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->visit($id));

        return $this->successResponse(new PpeResource($handler->savePpe($id, $request->validated())), $this->message('ppe_saved'));
    }

    #[OA\Post(path: '/api/v1/equine/ppe/{id}/complete', operationId: 'equinePpeComplete', summary: 'Complete and sign the pre-purchase examination (all 5 stages required)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Signed examination')])]
    public function completePpe(CompletePpeRequest $request, string $id, ClinicalHandler $handler, ClinicalQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->ppe($id));
        $data = $request->validated();
        $ppe = $handler->completePpe(new CompletePrePurchaseExamPpeCommand($id, $data['suitability'], $data['final_assessment'], $data['signed_by']));

        return $this->successResponse(new PpeResource($ppe), $this->message('ppe_signed'));
    }

    #[OA\Get(path: '/api/v1/equine/ppe/{id}', operationId: 'equinePpeShow', summary: 'One pre-purchase examination with its stages', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Pre-purchase examination')])]
    public function showPpe(string $id, ClinicalQueries $queries): JsonResponse
    {
        $ppe = $queries->ppe($id);
        Gate::authorize('view', $ppe);

        return $this->successResponse(new PpeResource($ppe), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/equine/ppe/{id}/report', operationId: 'equinePpeReport', summary: 'Legal report of a pre-purchase examination: signed (with its SHA-256) or a draft preview', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Report')])]
    public function report(string $id, ClinicalQueries $queries, ClinicalHandler $handler): JsonResponse
    {
        $ppe = $queries->ppe($id);
        Gate::authorize('view', $ppe);

        return $this->successResponse($handler->report($ppe), $this->message('loaded'));
    }
}
