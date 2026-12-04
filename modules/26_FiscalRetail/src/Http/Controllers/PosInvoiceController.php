<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\PosSale;
use Illuminate\Http\JsonResponse;
use Modules\FiscalRetail\Http\Requests\PosInvoiceRequest;
use Modules\FiscalRetail\Services\PosInvoiceService;
use OpenApi\Attributes as OA;

/**
 * Invoice (electronic or simplified) issued from a till sale on request of the customer.
 */
final class PosInvoiceController extends Controller
{
    #[OA\Post(path: '/api/v1/fiscal-retail/pos/sales/{id}/invoice', operationId: 'invoiceRetailSale', description: 'Issues the invoice of a till sale for a customer. Calling it again returns the invoice already issued.', summary: 'Invoice a POS sale', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 201, description: 'Invoice issued'),
        new OA\Response(response: 404, description: 'Sale not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        new OA\Response(response: 422, description: 'Sale refunded or validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function store(PosInvoiceRequest $request, string $id, PosInvoiceService $invoices): JsonResponse
    {
        $sale = PosSale::query()->findOrFail($id);
        $this->authorize('update', $sale);

        $invoice = $invoices->invoice($sale, (string) $request->validated('contact_id'), (bool) $request->validated('simplified', false));

        return response()->json(['data' => [
            'invoice_id' => (string) $invoice->id,
            'invoice_number' => $invoice->invoice_number,
            'pos_sale_id' => (string) $sale->id,
        ]], 201);
    }
}
