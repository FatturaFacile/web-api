<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Http\Requests\PortalInvoiceRequest;
use Modules\SupplierPortal\Services\PortalInvoiceService;
use Modules\SupplierPortal\Services\SupplierActivityLogger;
use OpenApi\Attributes as OA;

/**
 * Invoices on the portal: sending an invoice (PDF or XML e-invoice) and following it up to the payment.
 */
final class PortalInvoiceController extends Controller
{
    public function __construct(private readonly PortalInvoiceService $invoices, private readonly SupplierActivityLogger $activity) {}

    #[OA\Post(path: '/api/v1/supplier-self-service/invoices', operationId: 'supplierPortalSubmitInvoice', description: 'Sends an invoice as PDF or XML e-invoice with its number, dates and amounts, optionally against a purchase order or a shipping notice. It lands in the payables of the buyer as a received invoice; a number and date already received from the supplier are refused. Multipart.', summary: 'Send an invoice', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(type: 'object'))), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 201, description: 'Invoice received', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function store(PortalInvoiceRequest $request): JsonResponse
    {
        $supplier = $this->supplier($request);
        $invoice = $this->invoices->submit($supplier, $request->safe()->except('file'), $request->file('file'));
        $this->activity->supplier($request, 'invoice_submitted', 'invoice', (string) $invoice->id, [], ['invoice_number' => $invoice->invoice_number, 'total_amount' => (string) $invoice->total_amount]);

        return response()->json(['data' => $this->invoices->detail($supplier, (string) $invoice->id)], 201);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/invoices/{id}', operationId: 'supplierPortalInvoice', description: 'One invoice with the timeline received, approval, approved for payment and paid, its payments with value date and payment reference and, when it is tied to an order, the read only three-way matching view (result and totals of the match, quantities ordered, received and invoiced per order line with discrepancy flags).', summary: 'My invoice with its timeline', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Invoice', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(Request $request, string $id): JsonResponse
    {
        return response()->json(['data' => $this->invoices->detail($this->supplier($request), $id)]);
    }

    private function supplier(Request $request): Supplier
    {
        return $request->attributes->get('portalSupplier');
    }
}
