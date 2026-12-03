<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\CollectionRemittances\Application\Queries\GetDirectDebitMandateDetailQuery;
use Modules\CollectionRemittances\Application\Queries\GetDirectDebitMandatesQuery;
use Modules\CollectionRemittances\Application\Services\MandateService;
use Modules\CollectionRemittances\Http\Controllers\Concerns\InteractsWithCollections;
use Modules\CollectionRemittances\Http\Requests\RevokeMandateRequest;
use Modules\CollectionRemittances\Http\Requests\SaveMandateRequest;
use Modules\CollectionRemittances\Http\Requests\UploadMandateDocumentRequest;
use Modules\CollectionRemittances\Http\Resources\MandateResource;
use Modules\CollectionRemittances\Models\DirectDebitMandate;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Archive of the direct debit mandates (SEPA SDD Core / B2B, LSV+, BDD): create, change, signed document, activation, suspension, revocation and the
 * printable mandate.
 */
final class MandateController extends Controller
{
    use ApiResponse;
    use InteractsWithCollections;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/collection-remittances/mandates', operationId: 'collectionMandatesIndex', summary: 'Direct debit mandates', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Mandates')])]
    public function index(Request $request, GetDirectDebitMandatesQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', DirectDebitMandate::class);

        return $this->paged($query($request->query(), $this->perPage()), MandateResource::class);
    }

    #[OA\Post(path: '/api/v1/collection-remittances/mandates', operationId: 'collectionMandatesStore', summary: 'Create a mandate (the UMR is generated when not given)', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 201, description: 'Mandate')])]
    public function store(SaveMandateRequest $request, MandateService $service): JsonResponse
    {
        Gate::authorize('create', DirectDebitMandate::class);

        return $this->successResponse(new MandateResource($service->create($request->validated(), $this->userId())), $this->message('mandate_saved'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/collection-remittances/mandates/{id}', operationId: 'collectionMandatesShow', summary: 'A mandate', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Mandate')])]
    public function show(string $id, GetDirectDebitMandateDetailQuery $query): JsonResponse
    {
        $mandate = $query($id);
        Gate::authorize('view', $mandate);

        return $this->successResponse(new MandateResource($mandate), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/collection-remittances/mandates/{id}', operationId: 'collectionMandatesUpdate', summary: 'Change a mandate that is not active', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Mandate')])]
    public function update(string $id, SaveMandateRequest $request, MandateService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MandateResource($service->update($id, $request->validated(), $this->userId())), $this->message('mandate_saved'));
    }

    #[OA\Post(path: '/api/v1/collection-remittances/mandates/{id}/document', operationId: 'collectionMandatesDocument', summary: 'Upload the signed mandate document', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Mandate')])]
    public function document(string $id, UploadMandateDocumentRequest $request, MandateService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MandateResource($service->uploadSignedDocument($id, $request->file('document'), $request->validated('signed_at'), $this->userId())), $this->message('mandate_document_saved'));
    }

    #[OA\Post(path: '/api/v1/collection-remittances/mandates/{id}/activate', operationId: 'collectionMandatesActivate', summary: 'Activate a mandate (needs the signed document)', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Mandate')])]
    public function activate(string $id, MandateService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MandateResource($service->activate($id, $this->userId())), $this->message('mandate_activated'));
    }

    #[OA\Post(path: '/api/v1/collection-remittances/mandates/{id}/suspend', operationId: 'collectionMandatesSuspend', summary: 'Suspend an active mandate', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Mandate')])]
    public function suspend(string $id, MandateService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MandateResource($service->suspend($id, $this->userId())), $this->message('mandate_suspended'));
    }

    #[OA\Post(path: '/api/v1/collection-remittances/mandates/{id}/revoke', operationId: 'collectionMandatesRevoke', summary: 'Revoke a mandate', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Mandate')])]
    public function revoke(string $id, RevokeMandateRequest $request, MandateService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MandateResource($service->revoke($id, (string) $request->validated('reason'), $this->userId())), $this->message('mandate_revoked'));
    }

    #[OA\Get(path: '/api/v1/collection-remittances/mandates/{id}/pdf', operationId: 'collectionMandatesPdf', summary: 'Printable SEPA / LSV+ mandate', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function pdf(string $id, MandateService $service): Response
    {
        Gate::authorize('view', $service->find($id));

        return response($service->pdf($id), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'attachment; filename="mandate-'.$id.'.pdf"']);
    }
}
