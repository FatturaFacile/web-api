<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GrantsInnovation\Application\Commands\VerifyInboundInvoiceGrantComplianceCommand;
use Modules\GrantsInnovation\Application\Services\InvoiceComplianceService;
use Modules\GrantsInnovation\Http\Controllers\Concerns\InteractsWithGrants;
use Modules\GrantsInnovation\Http\Requests\CompleteRegularizationRequest;
use Modules\GrantsInnovation\Http\Requests\RegularizationRequest;
use Modules\GrantsInnovation\Http\Requests\ScanInvoiceRequest;
use Modules\GrantsInnovation\Http\Resources\InvoiceCheckResource;
use Modules\GrantsInnovation\Models\InvoiceComplianceCheck;
use OpenApi\Attributes as OA;

/**
 * FatturaPA compliance inspector: the scan of inbound invoices against the CUP and the statutory clause, and the electronic regularisation workflow.
 */
final class InvoiceCheckController extends Controller
{
    use ApiResponse;
    use InteractsWithGrants;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/grants/invoice-checks', operationId: 'grantsInvoiceChecksIndex', summary: 'Scanned supplier invoices (filters: project_id, dossier_id, compliance_status, open_only)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Checks')])]
    public function index(InvoiceComplianceService $service): JsonResponse
    {
        Gate::authorize('viewAny', InvoiceComplianceCheck::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), InvoiceCheckResource::class);
    }

    #[OA\Post(path: '/api/v1/grants/invoice-checks/scan', operationId: 'grantsInvoiceChecksScan', summary: 'Scan an inbound FatturaPA XML for the CUP (CodiceCUP) and the statutory clause (Causale, AltriDatiGestionali)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 201, description: 'Check')])]
    public function scan(ScanInvoiceRequest $request, VerifyInboundInvoiceGrantComplianceCommand $command): JsonResponse
    {
        Gate::authorize('create', InvoiceComplianceCheck::class);
        $data = $request->validated();
        $check = $command->handle((string) $data['project_id'], (string) $data['xml'], $data['dossier_id'] ?? null, $data['purchase_order_id'] ?? null, $data['inbound_invoice_id'] ?? null);

        return $this->createdResponse(new InvoiceCheckResource($check), $this->message('invoice_scanned'));
    }

    #[OA\Get(path: '/api/v1/grants/invoice-checks/{id}', operationId: 'grantsInvoiceChecksShow', summary: 'A scanned invoice with the matched XML fields and the XML snippet', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Check')])]
    public function show(string $id, InvoiceComplianceService $service): JsonResponse
    {
        $check = $service->find($id);
        Gate::authorize('view', $check);

        return $this->successResponse(new InvoiceCheckResource($check), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/grants/invoice-checks/{id}/regularization', operationId: 'grantsInvoiceChecksRegularize', summary: 'Generate the regularisation checklist and integration draft (TD20, supplier integration, credit and debit note)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Check')])]
    public function regularize(RegularizationRequest $request, string $id, InvoiceComplianceService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();

        return $this->successResponse(new InvoiceCheckResource($service->draftRegularization($id, (string) $data['document_type'], $data['notes'] ?? null)), $this->message('regularization_drafted'));
    }

    #[OA\Post(path: '/api/v1/grants/invoice-checks/{id}/regularization/complete', operationId: 'grantsInvoiceChecksRegularizationComplete', summary: 'Mark the regularisation as issued and registered', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Check')])]
    public function completeRegularization(CompleteRegularizationRequest $request, string $id, InvoiceComplianceService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new InvoiceCheckResource($service->completeRegularization($id, $this->userId(), $request->validated('notes'))), $this->message('regularization_completed'));
    }
}
