<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ElectronicsRepair\Application\Handlers\LoanerHandler;
use Modules\ElectronicsRepair\Application\Queries\RepairQueries;
use Modules\ElectronicsRepair\Http\Controllers\Concerns\InteractsWithRepair;
use Modules\ElectronicsRepair\Http\Requests\SaveLoanerRequest;
use Modules\ElectronicsRepair\Http\Resources\LoanerResource;
use Modules\ElectronicsRepair\Models\LoanerDevice;
use OpenApi\Attributes as OA;

/**
 * The fleet of courtesy smartphones and laptops with their current assignment.
 */
final class LoanerController extends Controller
{
    use ApiResponse;
    use InteractsWithRepair;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/erepair/loaners', operationId: 'erepairLoanersIndex', summary: 'Courtesy devices with their current ticket', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Loaners')])]
    public function index(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', LoanerDevice::class);

        return $this->successResponse(LoanerResource::collection($queries->loaners()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/erepair/loaners', operationId: 'erepairLoanersStore', summary: 'Register a courtesy device', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'Loaner')])]
    public function store(SaveLoanerRequest $request, LoanerHandler $handler): JsonResponse
    {
        Gate::authorize('create', LoanerDevice::class);

        return $this->createdResponse(new LoanerResource($handler->save($request->validated())), $this->message('loaner_saved'));
    }

    #[OA\Put(path: '/api/v1/erepair/loaners/{id}', operationId: 'erepairLoanersUpdate', summary: 'Change a courtesy device', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Loaner')])]
    public function update(SaveLoanerRequest $request, string $id, LoanerHandler $handler): JsonResponse
    {
        Gate::authorize('update', LoanerDevice::query()->findOrFail($id));

        return $this->successResponse(new LoanerResource($handler->save($request->validated(), $id)), $this->message('loaner_saved'));
    }

    #[OA\Delete(path: '/api/v1/erepair/loaners/{id}', operationId: 'erepairLoanersDestroy', summary: 'Remove a courtesy device that is not on loan', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, LoanerHandler $handler): JsonResponse
    {
        Gate::authorize('delete', LoanerDevice::query()->findOrFail($id));
        $handler->delete($id);

        return $this->successResponse(null, $this->message('loaner_deleted'));
    }
}
