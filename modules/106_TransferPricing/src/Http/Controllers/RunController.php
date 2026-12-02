<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\TransferPricing\Application\Services\AllocationRunService;
use Modules\TransferPricing\Http\Controllers\Concerns\InteractsWithTransferPricing;
use Modules\TransferPricing\Http\Requests\ActionRequest;
use Modules\TransferPricing\Http\Requests\ReclassifyRequest;
use Modules\TransferPricing\Http\Requests\ReverseRunRequest;
use Modules\TransferPricing\Http\Requests\RunRequest;
use Modules\TransferPricing\Http\Resources\DossierResource;
use Modules\TransferPricing\Http\Resources\RunInvoiceResource;
use Modules\TransferPricing\Http\Resources\RunLineResource;
use Modules\TransferPricing\Http\Resources\RunResource;
use Modules\TransferPricing\Models\AllocationRun;
use OpenApi\Attributes as OA;

/**
 * Intercompany allocation runs (management fee engine): preview, simulation, reclassification, approval with mirrored invoices, reversal.
 */
final class RunController extends Controller
{
    use ApiResponse;
    use InteractsWithTransferPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/transfer-pricing/runs', operationId: 'transferPricingRunsIndex', summary: 'List the allocation runs', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Runs')])]
    public function index(AllocationRunService $service): JsonResponse
    {
        Gate::authorize('viewAny', AllocationRun::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), RunResource::class);
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/runs/preview', operationId: 'transferPricingRunsPreview', summary: 'Preview a cost plus run: cost base waterfall, driver distribution, mark-up and mirrored invoices (nothing is stored)', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function preview(RunRequest $request, AllocationRunService $service): JsonResponse
    {
        Gate::authorize('create', AllocationRun::class);

        return $this->successResponse($service->preview($request->validated()), $this->message('simulated'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/runs', operationId: 'transferPricingRunsStore', summary: 'Simulate and store a cost plus run with its audit lines', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 201, description: 'Run')])]
    public function store(RunRequest $request, AllocationRunService $service): JsonResponse
    {
        Gate::authorize('create', AllocationRun::class);
        $run = $service->create($request->validated(), $this->userId());

        return $this->createdResponse($this->payload($run, $service), $this->message('run_created'));
    }

    #[OA\Get(path: '/api/v1/transfer-pricing/runs/{id}', operationId: 'transferPricingRunsShow', summary: 'An allocation run with its distribution, invoices and dossier', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Run')])]
    public function show(string $id, AllocationRunService $service): JsonResponse
    {
        $run = $service->find($id);
        Gate::authorize('view', $run);

        return $this->successResponse($this->payload($run, $service), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/transfer-pricing/runs/{id}/lines', operationId: 'transferPricingRunsLines', summary: 'Audit lines of a run', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Lines')])]
    public function lines(string $id, AllocationRunService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->paged($service->lines($id, $this->filters(), $this->perPage(50)), RunLineResource::class);
    }

    #[OA\Put(path: '/api/v1/transfer-pricing/runs/{id}/lines/reclassify', operationId: 'transferPricingRunsReclassify', summary: 'Reclassify a cost of the run with an audit note', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Run')])]
    public function reclassify(ReclassifyRequest $request, string $id, AllocationRunService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();
        $run = $service->reclassify($id, (string) $data['source_reference_id'], (string) $data['classification'], (string) $data['note'], $this->userId());

        return $this->successResponse($this->payload($run, $service), $this->message('run_recalculated'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/runs/{id}/recalculate', operationId: 'transferPricingRunsRecalculate', summary: 'Recalculate a simulated run from the ledger', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Run')])]
    public function recalculate(ActionRequest $request, string $id, AllocationRunService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse($this->payload($service->recalculate($id, $this->userId()), $service), $this->message('run_recalculated'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/runs/{id}/approve', operationId: 'transferPricingRunsApprove', summary: 'Approve a run: mirrored active and passive invoices and the locked benefit test dossier', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Run')])]
    public function approve(ActionRequest $request, string $id, AllocationRunService $service): JsonResponse
    {
        Gate::authorize('approve', $service->find($id));

        return $this->successResponse($this->payload($service->approve($id, $this->requiredUserId()), $service), $this->message('run_approved'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/runs/{id}/reverse', operationId: 'transferPricingRunsReverse', summary: 'Reverse a run (credit notes when it was invoiced)', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Run')])]
    public function reverse(ReverseRunRequest $request, string $id, AllocationRunService $service): JsonResponse
    {
        Gate::authorize('approve', $service->find($id));

        return $this->successResponse($this->payload($service->reverse($id, (string) $request->validated('reason'), $this->requiredUserId()), $service), $this->message('run_reversed'));
    }

    /**
     * @return array<string, mixed>
     */
    private function payload(AllocationRun $run, AllocationRunService $service): array
    {
        $dossier = $service->dossierOf($run);

        return (new RunResource($run->refresh()))->resolve() + $service->detail($run) + [
            'invoices' => RunInvoiceResource::collection($service->invoices($run))->resolve(),
            'dossier' => $dossier === null ? null : (new DossierResource($dossier))->resolve(),
        ];
    }
}
