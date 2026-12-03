<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Presentation\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Modules\DigitalPreservation\Application\Handlers\SwissIntegrityAuditHandler;
use Modules\DigitalPreservation\Application\Handlers\SwissProcedureDossierHandler;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationProcedureDossier;
use Modules\DigitalPreservation\Presentation\Http\Requests\StoreProcedureDossierRequest;
use Modules\DigitalPreservation\Presentation\Http\Resources\PeriodicCheckResource;
use Modules\DigitalPreservation\Presentation\Http\Resources\ProcedureDossierResource;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Swiss GeBüV/Olico rule set: procedure documentation dossier, periodic checks, integrity audit report and manifest.
 */
final class SwissGebuevController extends PreservationApiController
{
    #[OA\Get(path: '/api/v1/preservation/gebuev/dossiers', operationId: 'listPreservationProcedureDossiers', description: 'All versions of the GeBüV procedure documentation dossier, newest first, and the version in force.', summary: 'List procedure dossiers', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Digital Preservation'], responses: [
        new OA\Response(response: 200, description: 'The dossier versions', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function dossiers(SwissProcedureDossierHandler $handler): JsonResponse
    {
        return $this->successResponse([
            'active' => ($active = $handler->active()) === null ? null : (new ProcedureDossierResource($active))->resolve(),
            'versions' => ProcedureDossierResource::collection($handler->history())->resolve(),
        ]);
    }

    #[OA\Post(path: '/api/v1/preservation/gebuev/dossiers', operationId: 'registerPreservationProcedureDossier', description: 'Registers a new draft version of the procedure documentation dossier (organisation, responsibilities, process, technology, security, periodic checks).', summary: 'Register a procedure dossier version', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Digital Preservation'], responses: [
        new OA\Response(response: 201, description: 'The draft dossier', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 422, description: 'Invalid input', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function storeDossier(StoreProcedureDossierRequest $request, SwissProcedureDossierHandler $handler): JsonResponse
    {
        /** @var array{title: string, organisation_description: string, responsibilities: string, process_description: string, technical_description: string, security_measures: string, periodic_check_policy: string, valid_from: string} $data */
        $data = $request->validated();

        return $this->successResponse((new ProcedureDossierResource($handler->register($data)))->resolve(), 'Dossier registered', Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/preservation/gebuev/dossiers/{id}/approve', operationId: 'approvePreservationProcedureDossier', description: 'Approves a draft dossier version; the previously approved version is superseded and the content becomes immutable.', summary: 'Approve a procedure dossier', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Digital Preservation'], parameters: [
        new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'The approved dossier', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 422, description: 'Not a draft', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function approveDossier(string $id, SwissProcedureDossierHandler $handler): JsonResponse
    {
        $this->authorize('manage', PreservationProcedureDossier::findOrFail($id));

        return $this->guarded(fn (): JsonResponse => $this->successResponse(
            (new ProcedureDossierResource($handler->approve($id, (string) auth()->id())))->resolve(), 'Dossier approved',
        ));
    }

    #[OA\Post(path: '/api/v1/preservation/batches/{id}/periodic-checks', operationId: 'runPreservationPeriodicChecks', description: 'Runs the GeBüV availability, readability and integrity checks of a sealed CH/DUAL batch and records the results.', summary: 'Run the periodic checks of a batch', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Digital Preservation'], parameters: [
        new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 201, description: 'The three check results', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 422, description: 'Rule violation', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function runChecks(string $id, SwissIntegrityAuditHandler $handler): JsonResponse
    {
        $this->authorize('manage', PreservationBatch::findOrFail($id));

        return $this->guarded(fn (): JsonResponse => $this->successResponse(
            PeriodicCheckResource::collection($handler->runChecks($id, (string) auth()->id()))->resolve(), 'Checks completed', Response::HTTP_CREATED,
        ));
    }

    #[OA\Get(path: '/api/v1/preservation/batches/{id}/periodic-checks', operationId: 'listPreservationPeriodicChecks', description: 'History of the periodic checks of a batch, newest first.', summary: 'List the periodic checks of a batch', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Digital Preservation'], parameters: [
        new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [new OA\Response(response: 200, description: 'The checks', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))])]
    public function checks(string $id, SwissIntegrityAuditHandler $handler): JsonResponse
    {
        $this->authorize('view', PreservationBatch::findOrFail($id));

        return $this->successResponse(PeriodicCheckResource::collection($handler->history($id))->resolve());
    }

    #[OA\Get(path: '/api/v1/preservation/batches/{id}/integrity-audit-report', operationId: 'getPreservationIntegrityAuditReport', description: 'GeBüV integrity audit report of a sealed CH/DUAL batch: retention, procedure documentation, periodic checks, live verification and manifest hash.', summary: 'Integrity audit report of a batch', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Digital Preservation'], parameters: [
        new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'The report', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 422, description: 'Rule violation', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function report(string $id, SwissIntegrityAuditHandler $handler): JsonResponse
    {
        $this->authorize('view', PreservationBatch::findOrFail($id));

        return $this->guarded(fn (): JsonResponse => $this->successResponse($handler->report($id)));
    }

    #[OA\Get(path: '/api/v1/preservation/batches/{id}/gebuev-manifest', operationId: 'getPreservationGebuevManifest', description: 'GeBüV manifest data set (Art. 7) of a sealed CH/DUAL batch.', summary: 'GeBüV manifest of a batch', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Digital Preservation'], parameters: [
        new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'The manifest', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 422, description: 'Rule violation', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function manifest(string $id, SwissIntegrityAuditHandler $handler): JsonResponse
    {
        $this->authorize('view', PreservationBatch::findOrFail($id));

        return $this->guarded(fn (): JsonResponse => $this->successResponse($handler->manifest($id)));
    }
}
