<?php

declare(strict_types=1);

namespace Modules\Intrastat\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\Intrastat\Http\Requests\TransmitDeclarationRequest;
use Modules\Intrastat\Http\Resources\TransmissionResource;
use Modules\Intrastat\Models\IntrastatDeclaration;
use Modules\Intrastat\Models\IntrastatTransmission;
use Modules\Intrastat\Services\IntrastatTransmissionService;
use Modules\Intrastat\Transmission\Exceptions\IntrastatTransmissionException;
use OpenApi\Attributes as OA;

/**
 * Telematic delivery of a validated INTRA list to the customs service (ADM) through the configured channel.
 */
final class TransmissionController extends Controller
{
    use ApiResponse;

    #[OA\Post(path: '/api/v1/intrastat/declarations/{id}/transmit', operationId: 'transmitIntrastatDeclaration', description: 'Write the telematic file of a validated list and deliver it through the sandbox channel or the ADM channel (https or sftp, from the configuration). A channel that returns a protocol marks the list as submitted; an SFTP drop leaves it validated until the protocol is recorded with the submit action. Every attempt is recorded.', summary: 'Transmit an INTRA list', security: [['bearerAuth' => []]], tags: ['Intrastat'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 201, description: 'The recorded attempt'),
        new OA\Response(response: 401, description: 'Unauthenticated'),
        new OA\Response(response: 403, description: 'Forbidden'),
        new OA\Response(response: 404, description: 'Not found'),
        new OA\Response(response: 422, description: 'The list is not ready'),
        new OA\Response(response: 502, description: 'The channel failed'),
    ])]
    public function transmit(TransmitDeclarationRequest $request, string $id, IntrastatTransmissionService $service): JsonResponse
    {
        $declaration = IntrastatDeclaration::query()->with('lines')->findOrFail($id);
        $this->authorize('update', $declaration);

        /** @var array{file_channel: string, user_code?: string|null, customs_section_code: string, sender_code?: string|null, site_progressive?: int|string|null, transmission_date?: string|null, sequence?: string|null, transmission_channel?: string|null} $validated */
        $validated = $request->validated();

        try {
            $attempt = $service->transmit($declaration, $validated, $validated['transmission_channel'] ?? null, (string) $request->user()?->getKey());
        } catch (IntrastatTransmissionException $exception) {
            return $this->problemDetailsResponse(
                'INTRA list not transmitted', $exception->getMessage(),
                $exception->getCode() === Response::HTTP_UNPROCESSABLE_ENTITY ? Response::HTTP_UNPROCESSABLE_ENTITY : Response::HTTP_BAD_GATEWAY,
            );
        }

        return $this->createdResponse((new TransmissionResource($attempt))->resolve(), 'The INTRA list was transmitted');
    }

    #[OA\Get(path: '/api/v1/intrastat/declarations/{id}/transmissions', operationId: 'listIntrastatTransmissions', description: 'Attempts to transmit the list, newest first.', summary: 'List the transmissions of an INTRA list', security: [['bearerAuth' => []]], tags: ['Intrastat'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'The attempts'),
        new OA\Response(response: 404, description: 'Not found'),
    ])]
    public function index(string $id): JsonResponse
    {
        $declaration = IntrastatDeclaration::query()->findOrFail($id);
        $this->authorize('view', $declaration);

        return $this->successResponse(TransmissionResource::collection(IntrastatTransmission::query()->where('declaration_id', $declaration->id)->orderByDesc('attempted_at')->get())->resolve());
    }
}
