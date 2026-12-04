<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Gate;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Http\Requests\SyncTrustListsRequest;
use Modules\ElectronicSignature\Http\Requests\ValidateSignatureFileRequest;
use Modules\ElectronicSignature\Models\SignatureTrustAnchor;
use Modules\ElectronicSignature\Services\Validation\SignatureFileValidatorService;
use Modules\ElectronicSignature\Services\Validation\TrustListService;
use OpenApi\Attributes as OA;

/**
 * The cryptographic validator of signed files (PAdES, CAdES, XAdES) and the trusted lists it checks the certificates against
 * (EU List of Trusted Lists, Swiss ZertES list).
 */
final class SignatureValidatorController extends Controller
{
    use ApiResponse;

    public function __construct(
        private readonly SignatureFileValidatorService $validator,
        private readonly TrustListService $trustLists,
    ) {}

    #[OA\Post(path: '/api/v1/signatures/validator', operationId: 'signaturesValidateFile', summary: 'Validate the signatures of a PDF, P7M or XML file', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Electronic Signatures'], responses: [new OA\Response(response: 200, description: 'Verification report')])]
    public function validateFile(ValidateSignatureFileRequest $request): JsonResponse
    {
        /** @var UploadedFile $file */
        $file = $request->file('file');

        return $this->successResponse(
            $this->validator->validate((string) file_get_contents((string) $file->getRealPath()), $file->getClientOriginalName()),
            'signatures.message.validated',
        );
    }

    #[OA\Get(path: '/api/v1/signatures/trust-lists', operationId: 'signaturesTrustLists', summary: 'State of the trusted lists used by the validator', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Electronic Signatures'], responses: [new OA\Response(response: 200, description: 'Trusted lists')])]
    public function trustLists(): JsonResponse
    {
        Gate::authorize('signatures.view');

        return $this->successResponse($this->trustLists->status());
    }

    #[OA\Post(path: '/api/v1/signatures/trust-lists/sync', operationId: 'signaturesSyncTrustLists', summary: 'Refresh the trusted lists', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Electronic Signatures'], responses: [new OA\Response(response: 200, description: 'Trusted lists after the refresh')])]
    public function syncTrustLists(SyncTrustListsRequest $request): JsonResponse
    {
        $sources = $request->filled('source') ? [(string) $request->validated('source')] : SignatureTrustAnchor::Sources;

        foreach ($sources as $source) {
            try {
                $this->trustLists->sync($source);
            } catch (SignatureException $exception) {
                // A refresh of all lists skips the one that is not configured; a request for that list reports it.
                if ($request->filled('source')) {
                    throw $exception;
                }
            }
        }

        return $this->successResponse($this->trustLists->status(), 'signatures.message.trustListsSynced');
    }
}
