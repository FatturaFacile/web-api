<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\StoredFileHeaders;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Storage;
use Modules\SupplierPortal\Http\Controllers\Concerns\ResolvesPortalPrincipal;
use Modules\SupplierPortal\Http\Resources\DocumentSubmissionResource;
use Modules\SupplierPortal\Http\Resources\DossierRowResource;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Services\SupplierComplianceService;
use Modules\SupplierPortal\Services\SupplierDocumentService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * The compliance dossier as the supplier sees it: its own checklist with the status of every document, the countdown to
 * the expiry, the criticality and a warning when orders or payments are blocked. Never carries the internal notes of the
 * reviewers or the reasons of an override. Documents are sent with the existing POST /supplier-self-service/documents.
 */
final class PortalDossierController extends Controller
{
    use ResolvesPortalPrincipal;

    public function __construct(private readonly SupplierComplianceService $compliance, private readonly SupplierDocumentService $documents) {}

    #[OA\Get(path: '/api/v1/supplier-self-service/dossier', operationId: 'supplierPortalDossier', description: 'My compliance dossier: the checklist of documents required from the supplier with the status of each (APPROVED, PENDING_REVIEW, REJECTED, EXPIRED, MISSING), the days to expiry, the criticality, the legal reference and the reason of a rejection; and the warning that purchase orders and payments are blocked while a blocking document is missing, rejected or expired.', summary: 'My compliance dossier', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Dossier', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function show(Request $request): JsonResponse
    {
        $supplier = $this->portalSupplier($request);
        $summary = $this->compliance->summary($supplier);
        $rows = $this->compliance->dossier($supplier);

        return response()->json(['data' => [
            'supplier' => ['id' => (string) $supplier->id, 'company_name' => (string) $supplier->company_name, 'country' => $this->compliance->countryOf($supplier)],
            'summary' => [
                'completeness_percent' => $summary['completeness_percent'],
                'required_count' => $summary['required_count'],
                'approved_count' => $summary['approved_count'],
                'warning_count' => $summary['warning_count'],
            ],
            'blocked_orders_warning' => [
                'is_blocked' => $summary['is_blocked'],
                'has_active_override' => $summary['overrides'] !== [],
                'message_key' => $summary['is_blocked'] ? 'SUPPLIER_QUALIFICATION.PORTAL.BLOCKED_WARNING' : null,
                'documents' => array_map(static fn (array $issue): array => ['requirement_id' => $issue['requirement_id'], 'code' => $issue['code'], 'reason' => $issue['reason']], $summary['blocking_issues']),
            ],
            'rows' => array_map(static fn (array $row): array => (new DossierRowResource($row, false))->resolve(), $rows),
        ]]);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/dossier/requirements/{requirementId}/history', operationId: 'supplierPortalDossierHistory', description: 'Every document the supplier sent for a requirement, newest first, with the status and, for a rejection, the reason.', summary: 'History of a document type', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(name: 'requirementId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'History', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function history(Request $request, string $requirementId): JsonResponse
    {
        $supplier = $this->portalSupplier($request);
        DocumentRequirement::query()->findOrFail($requirementId);

        $items = $this->documents->history((string) $supplier->id, $requirementId)->map(static function (SupplierDocumentSubmission $submission): array {
            $data = (new DocumentSubmissionResource($submission))->resolve();
            unset($data['reviewer_notes'], $data['notes'], $data['supplier_name']);

            return $data;
        });

        return response()->json(['data' => $items->values()->all()]);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/dossier/documents/{id}/file', operationId: 'supplierPortalDossierDocumentFile', description: 'Streams one of the supplier\'s own documents inline (PDF and images) or as a download.', summary: 'My document file', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'The file', content: new OA\MediaType(mediaType: 'application/octet-stream', schema: new OA\Schema(type: 'string', format: 'binary'))),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function file(Request $request, string $id): StreamedResponse
    {
        $supplier = $this->portalSupplier($request);
        $submission = SupplierDocumentSubmission::query()->where('supplier_id', $supplier->id)->findOrFail($id);

        $disk = Storage::disk((string) config('supplier_portal.documents_disk'));
        abort_if($submission->file_path === null || ! $disk->exists($submission->file_path), 404);

        $name = (string) preg_replace('/[^A-Za-z0-9._-]/', '_', (string) ($submission->original_name ?? 'document'));
        $headers = StoredFileHeaders::for($submission->mime_type, $name, true);

        return $disk->response($submission->file_path, $name, ['Content-Type' => $headers['Content-Type'], 'Content-Disposition' => $headers['Content-Disposition'], 'X-Content-Type-Options' => $headers['X-Content-Type-Options']]);
    }
}
