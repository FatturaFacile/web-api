<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\OrderAttachmentShareRequest;
use Modules\SupplierPortal\Http\Requests\OrderAttachmentUploadRequest;
use Modules\SupplierPortal\Http\Resources\OrderAttachmentShareResource;
use Modules\SupplierPortal\Models\OrderAttachmentShare;
use Modules\SupplierPortal\Services\OrderAttachmentService;
use OpenApi\Attributes as OA;

/**
 * The technical files of a purchase order that the buyer shares with the supplier: upload a file and share it, share a file
 * already attached to the order, stop sharing.
 */
final class OrderAttachmentController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly OrderAttachmentService $attachments) {}

    #[OA\Get(path: '/api/v1/supplier-portal/purchase-orders/{id}/attachments', operationId: 'listSupplierPortalOrderAttachments', description: 'The files shared with the supplier on a purchase order, for the whole order or for one line.', summary: 'Files shared on an order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Files', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpOrderAttachment'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function index(string $id): AnonymousResourceCollection
    {
        $this->authorize('viewAny', OrderAttachmentShare::class);

        return OrderAttachmentShareResource::collection($this->attachments->listForOrder($this->tenantId(), $id));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/purchase-orders/{id}/attachments', operationId: 'uploadSupplierPortalOrderAttachment', description: 'Uploads a technical file (PDF, image, DXF, DWG, STEP, IGES, ZIP, text; up to 20 MB) on the purchase order, stored on the private disk of the company, and shares it with the supplier, optionally for one order line.', summary: 'Upload and share a technical file', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(ref: '#/components/schemas/SpOrderAttachmentUploadRequest'))), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 201, description: 'File shared', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderAttachment')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function store(OrderAttachmentUploadRequest $request, string $id): JsonResponse
    {
        $this->authorize('create', OrderAttachmentShare::class);
        $share = $this->attachments->upload($this->tenantId(), $id, $request->file('file'), $request->safe()->only(['kind', 'title', 'purchase_order_line_id']), $this->userId());

        return (new OrderAttachmentShareResource($share))->response()->setStatusCode(201);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/purchase-orders/{id}/attachments/share', operationId: 'shareSupplierPortalOrderAttachment', description: 'Shares with the supplier a file already attached to the purchase order (through the platform attachments). Error code: ATTACHMENT_NOT_ON_ORDER.', summary: 'Share an existing attachment', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SpOrderAttachmentShareRequest')), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 201, description: 'File shared', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderAttachment')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function share(OrderAttachmentShareRequest $request, string $id): JsonResponse
    {
        $this->authorize('create', OrderAttachmentShare::class);
        $validated = $request->validated();
        $share = $this->attachments->share($this->tenantId(), $id, (string) $validated['attachment_id'], $request->safe()->only(['kind', 'title', 'purchase_order_line_id']), $this->userId());

        return (new OrderAttachmentShareResource($share))->response()->setStatusCode(201);
    }

    #[OA\Delete(path: '/api/v1/supplier-portal/order-attachment-shares/{id}', operationId: 'unshareSupplierPortalOrderAttachment', description: 'Stops sharing a file with the supplier. The attachment of the order is not deleted.', summary: 'Stop sharing a file', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 204, description: 'Not shared any more'),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function destroy(string $id): JsonResponse
    {
        $this->authorize('create', OrderAttachmentShare::class);
        $this->attachments->unshare($this->tenantId(), $id);

        return response()->json(null, 204);
    }
}
