<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithPortalSupplier;
use Modules\SupplierPortal\Http\Requests\ConfirmOrderRequest;
use Modules\SupplierPortal\Http\Resources\OrderAttachmentShareResource;
use Modules\SupplierPortal\Http\Resources\OrderWorkspaceResource;
use Modules\SupplierPortal\Services\OrderAttachmentService;
use Modules\SupplierPortal\Services\OrderConfirmationService;
use Modules\SupplierPortal\Services\OrderWorkspaceService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * The order workspace of a supplier on its portal: the order with open quantities and what the supplier can do next,
 * confirmation as it is, and the technical files the buyer shared. Always limited to the orders of the supplier that the
 * personal token identifies.
 */
final class PortalOrderWorkspaceController extends Controller
{
    use InteractsWithPortalSupplier;

    public function __construct(
        private readonly OrderWorkspaceService $workspaces,
        private readonly OrderConfirmationService $confirmations,
        private readonly OrderAttachmentService $attachments,
    ) {}

    #[OA\Get(path: '/api/v1/supplier-self-service/purchase-orders/{id}/workspace', operationId: 'supplierPortalOrderWorkspace', description: 'A purchase order of the supplier for collaboration: per line the ordered, received, open, announced (on shipping notices) and still announceable quantities, what was confirmed, whether lot and expiry are required on a shipping notice, and what the supplier can do next (confirm, propose a change, announce a shipment).', summary: 'Order workspace', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Workspace', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderWorkspace')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(Request $request, string $id): OrderWorkspaceResource
    {
        return new OrderWorkspaceResource($this->workspaces->workspace($this->portalSupplier($request), $id));
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/purchase-orders/{id}/confirm', operationId: 'supplierPortalConfirmOrder', description: 'Confirms the order exactly as it was sent. Writes the supplier confirmation of the procurement module (promised dates reach MRP and the linked sales order). Refused when the order is not waiting for the confirmation, is already confirmed, or a change proposal is open. Error codes: ORDER_ALREADY_CONFIRMED, ORDER_NOT_CONFIRMABLE, CONFIRM_BLOCKED_BY_PROPOSAL.', summary: 'Confirm the order as it is', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(ref: '#/components/schemas/SpConfirmOrderRequest')), tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Confirmed: the refreshed workspace', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderWorkspace')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function confirm(ConfirmOrderRequest $request, string $id): OrderWorkspaceResource
    {
        $supplier = $this->portalSupplier($request);
        $this->confirmations->confirm($supplier, $id, $request->validated());

        return new OrderWorkspaceResource($this->workspaces->workspace($supplier, $id));
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/purchase-orders/{id}/attachments', operationId: 'supplierPortalOrderAttachments', description: 'The technical files (drawings, specifications, certificates) the buyer shared on the order, for the whole order or for one of its lines.', summary: 'Technical files of an order', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Files', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpOrderAttachment'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function attachments(Request $request, string $id): AnonymousResourceCollection
    {
        return OrderAttachmentShareResource::collection($this->attachments->listForSupplier($this->portalSupplier($request), $id));
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/purchase-orders/{id}/attachments/{shareId}/download', operationId: 'supplierPortalOrderAttachmentDownload', description: 'Downloads a shared file. Only the files shared on an order of the supplier can be downloaded; any other identifier answers 404.', summary: 'Download a technical file', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalId'),
        new OA\Parameter(name: 'shareId', description: 'Identifier of the shared file', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'Binary file', content: new OA\MediaType(mediaType: 'application/octet-stream')),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function download(Request $request, string $id, string $shareId): StreamedResponse
    {
        return $this->attachments->download($this->portalSupplier($request), $id, $shareId);
    }
}
