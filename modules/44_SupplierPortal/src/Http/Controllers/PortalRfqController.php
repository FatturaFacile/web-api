<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Domain\Procurement\Rfq\Models\RfqAttachment;
use App\Http\Controllers\Controller;
use App\Http\Resources\Procurement\Rfq\SupplierBidResource;
use App\Infrastructure\Procurement\Rfq\Services\RfqAttachmentStorageService;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Http\Requests\PortalBidRequest;
use Modules\SupplierPortal\Services\PortalBidService;
use Modules\SupplierPortal\Services\SupplierActivityLogger;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Tender documents and quotes of a request for quotation, from the portal.
 */
final class PortalRfqController extends Controller
{
    public function __construct(private readonly PortalBidService $bids, private readonly SupplierActivityLogger $activity) {}

    #[OA\Get(path: '/api/v1/supplier-self-service/rfqs/{id}/attachments', operationId: 'supplierPortalRfqAttachments', description: 'The tender documents (technical specifications, drawings, terms) the buyer shares with the invited suppliers.', summary: 'Tender documents of a request', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Documents', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function attachments(Request $request, string $id): JsonResponse
    {
        return response()->json(['data' => $this->bids->attachments($this->supplier($request), $id)->map(static fn (RfqAttachment $attachment): array => [
            'id' => (string) $attachment->id,
            'file_name' => (string) $attachment->file_name,
            'mime_type' => (string) $attachment->mime_type,
            'size_bytes' => (int) $attachment->file_size_bytes,
        ])->values()]);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/rfqs/{id}/attachments/{attachmentId}/download', operationId: 'supplierPortalDownloadRfqAttachment', description: 'Downloads a tender document; the download is logged.', summary: 'Download a tender document', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId'), new OA\Parameter(name: 'attachmentId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'File'),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function download(Request $request, string $id, string $attachmentId, RfqAttachmentStorageService $storage): StreamedResponse
    {
        $attachment = $this->bids->attachment($this->supplier($request), $id, $attachmentId);
        $this->activity->supplier($request, 'rfq_attachment_downloaded', 'rfq_attachment', (string) $attachment->id, [], ['rfq_id' => $id, 'file_name' => $attachment->file_name]);

        return $storage->streamRfqAttachment($attachment);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/rfqs/{id}/bid', operationId: 'supplierPortalSubmitBid', description: 'Saves a draft, submits or revises the quote until the deadline: unit price, discount, tax, lead time, promised date, minimum order quantity and notes per line (or no bid), payment terms, incoterms, shipping, validity and currency, plus an optional commercial or technical attachment (multipart). Scoring is recomputed; the quotes of the other suppliers are never shown.', summary: 'Submit or revise a quote', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Quote saved', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function bid(PortalBidRequest $request, string $id): SupplierBidResource
    {
        $bid = $this->bids->submit($this->supplier($request), $id, $request->validated(), $request->file('quote_attachment'), (string) ($request->ip() ?? '127.0.0.1'), (string) ($request->userAgent() ?? 'unknown'));
        $action = (string) ($request->validated('action') ?? 'submit');
        $this->activity->supplier($request, $action === 'draft' ? 'quote_draft_saved' : 'quote_submitted', 'rfq', $id, [], ['bid_id' => (string) $bid->id, 'status' => (string) $bid->status, 'lines' => $bid->lines->count()]);

        return new SupplierBidResource($bid);
    }

    private function supplier(Request $request): Supplier
    {
        return $request->attributes->get('portalSupplier');
    }
}
