<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\NotaryVertical\Application\Services\DossierService;
use Modules\NotaryVertical\Application\Services\MuiService;
use Modules\NotaryVertical\Http\Controllers\Concerns\InteractsWithNotary;
use Modules\NotaryVertical\Http\Requests\MuiRegisterRequest;
use Modules\NotaryVertical\Http\Requests\MuiRejectRequest;
use Modules\NotaryVertical\Http\Requests\MuiTranscribeRequest;
use Modules\NotaryVertical\Http\Requests\MuiVolturaRequest;
use Modules\NotaryVertical\Http\Resources\MuiResource;
use OpenApi\Attributes as OA;

/**
 * Electronic fulfilment (MUI / Grundbuch notification): liquidation and XML generation, transmission, registration, transcription and rejection.
 */
final class MuiController extends Controller
{
    use ApiResponse;
    use InteractsWithNotary;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/notary/dossiers/{id}/mui', operationId: 'notaryMuiGenerate', summary: 'Liquidate the taxes and generate the MUI XML of a stipulated dossier', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 201, description: 'Submission')])]
    public function generate(string $id, MuiService $service, DossierService $dossiers): JsonResponse
    {
        Gate::authorize('update', $dossiers->find($id));

        return $this->createdResponse(new MuiResource($service->generate($id)), $this->message('mui_generated'));
    }

    #[OA\Get(path: '/api/v1/notary/mui/{id}', operationId: 'notaryMuiShow', summary: 'One MUI submission', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Submission')])]
    public function show(string $id, MuiService $service): JsonResponse
    {
        $submission = $service->find($id);
        Gate::authorize('view', $submission);

        return $this->successResponse(new MuiResource($submission), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/notary/mui/{id}/xml', operationId: 'notaryMuiXml', summary: 'XML payload of the submission', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'XML')])]
    public function xml(string $id, MuiService $service): Response
    {
        $submission = $service->find($id);
        Gate::authorize('view', $submission);

        return response((string) $submission->xml_payload, 200, ['Content-Type' => 'application/xml; charset=UTF-8']);
    }

    #[OA\Post(path: '/api/v1/notary/mui/{id}/transmit', operationId: 'notaryMuiTransmit', summary: 'Mark the submission as transmitted', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Submission')])]
    public function transmit(string $id, MuiService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MuiResource($service->transmit($id)), $this->message('mui_transmitted'));
    }

    #[OA\Post(path: '/api/v1/notary/mui/{id}/register', operationId: 'notaryMuiRegister', summary: 'Record the registration details (estremi di registrazione)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Submission')])]
    public function register(MuiRegisterRequest $request, string $id, MuiService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MuiResource($service->register($id, $request->validated())), $this->message('mui_registered'));
    }

    #[OA\Post(path: '/api/v1/notary/mui/{id}/transcribe', operationId: 'notaryMuiTranscribe', summary: 'Record the transcription and whether it is free of prejudicial formalities', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Submission')])]
    public function transcribe(MuiTranscribeRequest $request, string $id, MuiService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MuiResource($service->transcribe($id, $request->validated())), $this->message('mui_transcribed'));
    }

    #[OA\Post(path: '/api/v1/notary/mui/{id}/reject', operationId: 'notaryMuiReject', summary: 'Record a rejection of the authority', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Submission')])]
    public function reject(MuiRejectRequest $request, string $id, MuiService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MuiResource($service->reject($id, (string) $request->validated('reason'))), $this->message('mui_rejected'));
    }

    #[OA\Post(path: '/api/v1/notary/mui/{id}/voltura', operationId: 'notaryMuiVoltura', summary: 'Record the cadastral transfer (voltura catastale) reference', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Submission')])]
    public function voltura(MuiVolturaRequest $request, string $id, MuiService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new MuiResource($service->voltura($id, (string) $request->validated('reference'))), $this->message('mui_voltura'));
    }
}
