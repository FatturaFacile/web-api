<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EyewearManufacturing\Application\Commands\AssignAgentSampleBagCommand;
use Modules\EyewearManufacturing\Application\Commands\ReconcileAgentSampleBagReturnCommand;
use Modules\EyewearManufacturing\Application\Handlers\SampleBagHandler;
use Modules\EyewearManufacturing\Application\Queries\EyewearQueries;
use Modules\EyewearManufacturing\Http\Controllers\Concerns\InteractsWithEyewear;
use Modules\EyewearManufacturing\Http\Requests\AssignSampleBagRequest;
use Modules\EyewearManufacturing\Http\Requests\ReconcileSampleBagRequest;
use Modules\EyewearManufacturing\Http\Resources\SampleBagResource;
use Modules\EyewearManufacturing\Models\SampleBag;
use OpenApi\Attributes as OA;

/**
 * Agent sample bags and trolleys in consignment ("conto visione") and the end of season reconciliation.
 */
final class SampleBagController extends Controller
{
    use ApiResponse;
    use InteractsWithEyewear;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eyewear/sample-bags', operationId: 'eyewearSampleBagsIndex', summary: 'Sample bags (filter by status, campaign, search)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Bags')])]
    public function index(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', SampleBag::class);

        return $this->paged($queries->bags($this->filters(), $this->perPage()), SampleBagResource::class);
    }

    #[OA\Post(path: '/api/v1/eyewear/sample-bags', operationId: 'eyewearSampleBagsStore', summary: 'Assign a sample bag in consignment to an agent, tray by tray', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Bag')])]
    public function store(AssignSampleBagRequest $request, SampleBagHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('create', SampleBag::class);
        $bag = $handler->assign(AssignAgentSampleBagCommand::fromArray($request->validated(), $this->userId()));

        return $this->createdResponse(new SampleBagResource($queries->bag((string) $bag->id)), $this->message('bag_assigned'));
    }

    #[OA\Get(path: '/api/v1/eyewear/sample-bags/{id}', operationId: 'eyewearSampleBagsShow', summary: 'One bag with every piece, tray and position', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Bag')])]
    public function show(string $id, EyewearQueries $queries): JsonResponse
    {
        $bag = $queries->bag($id);
        Gate::authorize('view', $bag);

        return $this->successResponse(new SampleBagResource($bag), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/eyewear/sample-bags/{id}/reconcile', operationId: 'eyewearSampleBagsReconcile', summary: 'Reconcile returns, sales and missing frames; outlet stock load and invoice or commission deduction on close', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Reconciliation')])]
    public function reconcile(ReconcileSampleBagRequest $request, string $id, SampleBagHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->bag($id));
        $result = $handler->reconcile(ReconcileAgentSampleBagReturnCommand::fromArray(['bag_id' => $id] + $request->validated(), $this->userId()));

        return $this->successResponse([
            'bag' => new SampleBagResource($queries->bag($id)),
            'summary' => $result['summary'],
            'invoice_id' => $result['invoice_id'],
        ], $this->message('bag_reconciled'));
    }
}
