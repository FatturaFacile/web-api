<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Http\Requests\RecordGraphometricSignatureRequest;
use Modules\ElectronicSignature\Models\SignatureEnvelope;
use Modules\ElectronicSignature\Models\SignatureRecipient;
use Modules\ElectronicSignature\Services\GraphometricEvidenceService;
use OpenApi\Attributes as OA;

/**
 * Signature written on a tablet in presence of an operator (graphometric advanced signature).
 */
final class GraphometricSignatureController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly GraphometricEvidenceService $graphometric) {}

    #[OA\Post(path: '/api/v1/signatures/envelopes/{id}/recipients/{recipientId}/graphometric', operationId: 'signaturesRecordGraphometric', summary: 'Record a graphometric signature captured on a tablet', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Electronic Signatures'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'recipientId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Signature recorded')])]
    public function store(RecordGraphometricSignatureRequest $request, string $id, string $recipientId): JsonResponse
    {
        $envelope = SignatureEnvelope::query()->find($id) ?? throw new SignatureException('envelope_not_found', 404);
        $recipient = SignatureRecipient::query()->where('envelope_id', $envelope->id)->find($recipientId) ?? throw new SignatureException('recipient_not_found', 404);
        $data = $request->validated();
        $userId = $request->user()?->getAuthIdentifier();

        $result = $this->graphometric->record(
            $recipient,
            [
                'strokes' => $data['strokes'],
                'canvas' => ['width' => (int) $data['canvas']['width'], 'height' => (int) $data['canvas']['height']],
                'device' => $data['device'] ?? null,
                'image' => $data['image'] ?? null,
                'consent_terms' => $request->boolean('consent_terms'),
                'consent_legal' => $request->boolean('consent_legal'),
                'identity' => $data['identity'] ?? null,
            ],
            $userId === null ? null : (string) $userId,
            $request->ip(),
            $request->userAgent(),
        );

        return $this->successResponse($result, 'signatures.message.graphometricRecorded');
    }
}
