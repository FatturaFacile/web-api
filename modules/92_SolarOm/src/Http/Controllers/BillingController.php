<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\SolarOm\Application\Handlers\BillingHandler;
use Modules\SolarOm\Http\Controllers\Concerns\ResolvesSolarOmContext;
use Modules\SolarOm\Http\Requests\InvoiceRequest;
use Modules\SolarOm\Models\OmInvoice;
use OpenApi\Attributes as OA;

/**
 * One-click billing of the O&M fee, the SLA settlement, the washing campaigns and the compliance services.
 */
final class BillingController extends Controller
{
    use ApiResponse;
    use ResolvesSolarOmContext;

    public function __construct(private readonly BillingHandler $billing) {}

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/invoices', operationId: 'solarOmInvoices', summary: 'Documents generated for a plant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Documents')])]
    public function index(string $id): JsonResponse
    {
        $this->authorizeRead();
        $plant = $this->plant($id);

        return $this->successResponse(OmInvoice::query()->where('plant_id', $plant->id)->orderByDesc('created_at')->get()->map(static fn (OmInvoice $invoice): array => [
            'id' => (string) $invoice->id,
            'source_type' => $invoice->source_type,
            'source_id' => $invoice->source_id,
            'period_from' => $invoice->period_from?->toDateString(),
            'period_to' => $invoice->period_to?->toDateString(),
            'kind' => $invoice->kind,
            'amount' => $invoice->amount,
            'currency' => $invoice->currency,
            'jurisdiction' => $invoice->jurisdiction,
            'invoice_id' => $invoice->invoice_id,
        ])->values());
    }

    #[OA\Post(path: '/api/v1/solar-om/plants/{id}/invoices', operationId: 'solarOmInvoicesCreate', summary: 'Generate the FatturaPA / QR-bill document of a service', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Generated')])]
    public function store(InvoiceRequest $request, string $id): JsonResponse
    {
        return $this->successResponse($this->billing->invoice($id, $request->validated(), $this->userId($request)), $this->message('invoice_created'), 201);
    }
}
