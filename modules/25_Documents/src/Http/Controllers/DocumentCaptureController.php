<?php

declare(strict_types=1);

namespace Modules\Documents\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Documents\Exceptions\DuplicateDocumentException;
use Modules\Documents\Http\Requests\CaptureDocumentRequest;
use Modules\Documents\Http\Resources\DocumentResource;
use Modules\Documents\Services\DocumentAccess;
use Modules\Documents\Services\DocumentCapture;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Receipt capture of the mobile app: photo in, preprocessed document in the vault, OCR queued.
 */
final class DocumentCaptureController extends Controller
{
    use ApiResponse;

    /**
     * Inject the collaborators.
     */
    public function __construct(private readonly DocumentCapture $capture, private readonly DocumentAccess $access) {}

    /**
     * Capture a receipt.
     */
    #[OA\Post(
        path: '/api/v1/dms/documents/capture',
        operationId: 'captureDmsDocument',
        description: 'Ingests a photo taken with the mobile camera (`source=mobile_camera`). The server honours the EXIF orientation, applies the rotation, deskew angle and perspective corners detected by the app, optionally enhances the contrast, strips every EXIF block and stores the result in the encrypted vault with the capture metadata. OCR is queued immediately. A file with the same hash answers 409 unless `allow_duplicate` is set; a full vault answers 413.',
        summary: 'Capture a receipt',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(type: 'object', properties: [
            new OA\Property(property: 'file', type: 'string', format: 'binary'),
            new OA\Property(property: 'title', type: 'string'),
            new OA\Property(property: 'document_type', type: 'string'),
            new OA\Property(property: 'linkable_type', type: 'string'),
            new OA\Property(property: 'linkable_id', type: 'string', format: 'uuid'),
            new OA\Property(property: 'capture', type: 'object', description: 'rotation, deskew_angle, auto_enhance, client_corrected, corners (4 x/y points), device, app_version, captured_at'),
        ]))),
        tags: ['Document Management'],
        responses: [
            new OA\Response(response: 201, description: 'Receipt stored', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', ref: '#/components/schemas/DmsDocumentResource')])),
            new OA\Response(response: 409, description: 'Duplicate file', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 413, description: 'Vault quota exceeded', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function store(CaptureDocumentRequest $request): JsonResponse
    {
        if ($request->boolean('is_confidential')) {
            $this->access->assertCanClassify($request->user());
        }

        try {
            $document = $this->capture->capture($request->file('file'), $request->validated(), $request->user());
        } catch (DuplicateDocumentException $exception) {
            return $this->problemDetailsResponse(
                title: 'Duplicate document',
                detail: $exception->getMessage(),
                status: Response::HTTP_CONFLICT,
                invalidParams: ['existing_document_id' => $exception->existingDocumentId, 'sha256' => $exception->hash],
            );
        }

        return $this->successResponse(new DocumentResource($document->load(['tags', 'versions'])), 'Receipt captured', Response::HTTP_CREATED);
    }
}
