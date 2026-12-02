<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SoftwareMspOperations\Application\Services\DistributorService;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\FixFindingRequest;
use Modules\SoftwareMspOperations\Http\Requests\ImportDistributorInvoiceRequest;
use Modules\SoftwareMspOperations\Http\Requests\MapDistributorLineRequest;
use Modules\SoftwareMspOperations\Http\Requests\RunReconciliationRequest;
use Modules\SoftwareMspOperations\Http\Resources\DistributorInvoiceResource;
use Modules\SoftwareMspOperations\Http\Resources\DistributorLineResource;
use Modules\SoftwareMspOperations\Http\Resources\FindingResource;
use Modules\SoftwareMspOperations\Http\Resources\ReconciliationRunResource;
use Modules\SoftwareMspOperations\Models\MspDistributorInvoice;
use OpenApi\Attributes as OA;

/**
 * Distributor bills and their reconciliation with the billed customer subscriptions: unbilled customers and seats, over-billing and margin leaks.
 */
final class DistributorController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/msp/distributor-invoices', operationId: 'mspDistributorInvoicesIndex', summary: 'Distributor bills', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Bills')])]
    public function index(DistributorService $distributors): JsonResponse
    {
        Gate::authorize('viewAny', MspDistributorInvoice::class);
        $page = $distributors->searchInvoices($this->filters(), $this->perPage());

        return $this->listed(DistributorInvoiceResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Post(path: '/api/v1/msp/distributor-invoices', operationId: 'mspDistributorInvoicesStore', summary: 'Enter or import a distributor bill', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Bill')])]
    public function store(ImportDistributorInvoiceRequest $request, DistributorService $distributors): JsonResponse
    {
        Gate::authorize('create', MspDistributorInvoice::class);

        return $this->createdResponse(new DistributorInvoiceResource($distributors->import($request->validated(), $this->userId())), $this->message('distributor_invoice_saved'));
    }

    #[OA\Get(path: '/api/v1/msp/distributor-invoices/{id}', operationId: 'mspDistributorInvoicesShow', summary: 'One distributor bill with its lines', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Bill')])]
    public function show(string $id, DistributorService $distributors): JsonResponse
    {
        Gate::authorize('viewAny', MspDistributorInvoice::class);

        return $this->successResponse(new DistributorInvoiceResource($distributors->findInvoice($id)), $this->message('loaded'));
    }

    #[OA\Delete(path: '/api/v1/msp/distributor-invoices/{id}', operationId: 'mspDistributorInvoicesDestroy', summary: 'Delete a distributor bill', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, DistributorService $distributors): JsonResponse
    {
        Gate::authorize('delete', $distributors->findInvoice($id));
        $distributors->deleteInvoice($id, $this->userId());

        return $this->successResponse(null, $this->message('distributor_invoice_deleted'));
    }

    #[OA\Put(path: '/api/v1/msp/distributor-lines/{id}', operationId: 'mspDistributorLinesMap', summary: 'Map a distributor bill line to a customer', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Line')])]
    public function mapLine(string $id, MapDistributorLineRequest $request, DistributorService $distributors): JsonResponse
    {
        Gate::authorize('update', MspDistributorInvoice::query()->whereHas('lines', static fn ($query) => $query->whereKey($id))->firstOrFail());
        $data = $request->validated();

        return $this->successResponse(new DistributorLineResource($distributors->mapLine($id, (string) $data['customer_id'], $data['cloud_subscription_id'] ?? null, $this->userId())), $this->message('line_mapped'));
    }

    #[OA\Post(path: '/api/v1/msp/reconciliation/runs', operationId: 'mspReconciliationRun', summary: 'Reconcile a distributor bill with the billed subscriptions', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Run with findings')])]
    public function run(RunReconciliationRequest $request, DistributorService $distributors): JsonResponse
    {
        Gate::authorize('create', MspDistributorInvoice::class);
        $data = $request->validated();
        $margin = isset($data['min_margin_percent']) ? (string) $data['min_margin_percent'] : null;

        return $this->createdResponse(new ReconciliationRunResource($distributors->run((string) $data['distributor_invoice_id'], $margin, $this->userId())), $this->message('reconciliation_done'));
    }

    #[OA\Get(path: '/api/v1/msp/reconciliation/runs', operationId: 'mspReconciliationRunsIndex', summary: 'Reconciliation runs', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Runs')])]
    public function runs(DistributorService $distributors): JsonResponse
    {
        Gate::authorize('viewAny', MspDistributorInvoice::class);

        return $this->listed(ReconciliationRunResource::collection($distributors->runs())->resolve());
    }

    #[OA\Get(path: '/api/v1/msp/reconciliation/runs/{id}', operationId: 'mspReconciliationRunsShow', summary: 'One reconciliation run with its findings', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Run')])]
    public function showRun(string $id, DistributorService $distributors): JsonResponse
    {
        Gate::authorize('viewAny', MspDistributorInvoice::class);

        return $this->successResponse(new ReconciliationRunResource($distributors->findRun($id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/msp/reconciliation/findings/{id}/fix', operationId: 'mspReconciliationFindingFix', summary: 'Quick fix of a finding', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Finding')])]
    public function fix(string $id, FixFindingRequest $request, DistributorService $distributors): JsonResponse
    {
        Gate::authorize('create', MspDistributorInvoice::class);
        $data = $request->validated();

        return $this->successResponse(new FindingResource($distributors->fix($id, (string) $data['action'], isset($data['unit_price']) ? (string) $data['unit_price'] : null, $this->userId())), $this->message('finding_fixed'));
    }
}
