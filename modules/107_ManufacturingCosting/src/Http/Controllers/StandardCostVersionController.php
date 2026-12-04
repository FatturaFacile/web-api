<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ManufacturingCosting\Application\Commands\ArchiveStandardCostRollupVersionCommand;
use Modules\ManufacturingCosting\Application\Commands\FreezeStandardCostRollupVersionCommand;
use Modules\ManufacturingCosting\Application\Commands\RunMultiLevelStandardCostRollupCommand;
use Modules\ManufacturingCosting\Application\Handlers\FreezeStandardCostRollupVersionHandler;
use Modules\ManufacturingCosting\Application\Handlers\RunMultiLevelStandardCostRollupHandler;
use Modules\ManufacturingCosting\Application\Queries\CostingQueries;
use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;
use Modules\ManufacturingCosting\Http\Controllers\Concerns\InteractsWithManufacturingCosting;
use Modules\ManufacturingCosting\Http\Requests\ArchiveStandardCostRollupVersionRequest;
use Modules\ManufacturingCosting\Http\Requests\FreezeStandardCostRollupVersionRequest;
use Modules\ManufacturingCosting\Http\Requests\RecalculateStandardCostRollupRequest;
use Modules\ManufacturingCosting\Http\Requests\RunStandardCostRollupRequest;
use Modules\ManufacturingCosting\Http\Resources\StandardCostBreakdownResource;
use Modules\ManufacturingCosting\Http\Resources\StandardCostNodeResource;
use Modules\ManufacturingCosting\Http\Resources\StandardCostVersionResource;
use Modules\ManufacturingCosting\Models\StandardCostRollupVersion;
use OpenApi\Attributes as OA;

/**
 * Versioned multi-level standard cost rollups: run, recalculate, freeze (activate), archive and explore their item summaries and cost trees.
 */
final class StandardCostVersionController extends Controller
{
    use ApiResponse;
    use InteractsWithManufacturingCosting;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/manufacturing/costing/rollup-versions', operationId: 'manufacturingCostingVersionsIndex', summary: 'Standard cost rollup versions', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Versions')])]
    public function index(CostingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', StandardCostRollupVersion::class);
        $year = request()->query('fiscal_year');

        return $this->paged($queries->versions(is_numeric($year) ? (int) $year : null, $this->stringQuery('status'), $this->perPage()), StandardCostVersionResource::class);
    }

    #[OA\Post(path: '/api/v1/manufacturing/costing/rollup-versions', operationId: 'manufacturingCostingVersionsStore', summary: 'Create a simulated version and run the multi-level rollup', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 201, description: 'Version')])]
    public function store(RunStandardCostRollupRequest $request, RunMultiLevelStandardCostRollupHandler $handler): JsonResponse
    {
        Gate::authorize('create', StandardCostRollupVersion::class);
        $data = $request->validated();

        $version = $handler->handle(new RunMultiLevelStandardCostRollupCommand(
            code: $data['code'],
            name: $data['name'],
            fiscalYear: (int) $data['fiscal_year'],
            effectiveFrom: $data['effective_from'],
            effectiveTo: $data['effective_to'] ?? null,
            valuationStandard: ValuationStandard::from($data['valuation_standard']),
            currencyCode: $data['currency_code'] ?? null,
            itemIds: array_values($data['item_ids'] ?? []),
            notes: $data['notes'] ?? null,
            createdBy: $this->userId(),
        ));

        return $this->createdResponse(new StandardCostVersionResource($version), $this->message('rolled_up'));
    }

    #[OA\Get(path: '/api/v1/manufacturing/costing/rollup-versions/{id}', operationId: 'manufacturingCostingVersionsShow', summary: 'A rollup version', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Version')])]
    public function show(string $id, CostingQueries $queries): JsonResponse
    {
        $version = $queries->version($id);
        Gate::authorize('view', $version);

        return $this->successResponse(new StandardCostVersionResource($version), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/manufacturing/costing/rollup-versions/{id}', operationId: 'manufacturingCostingVersionsUpdate', summary: 'Recalculate a simulated version', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Version')])]
    public function update(RecalculateStandardCostRollupRequest $request, string $id, CostingQueries $queries, RunMultiLevelStandardCostRollupHandler $handler): JsonResponse
    {
        $version = $queries->version($id);
        Gate::authorize('update', $version);
        $data = $request->validated();

        $recalculated = $handler->handle(new RunMultiLevelStandardCostRollupCommand(
            code: $version->code,
            name: $data['name'],
            fiscalYear: (int) $data['fiscal_year'],
            effectiveFrom: $data['effective_from'],
            effectiveTo: $data['effective_to'] ?? null,
            valuationStandard: ValuationStandard::from($data['valuation_standard']),
            itemIds: array_values($data['item_ids'] ?? []),
            notes: $data['notes'] ?? null,
            versionId: $id,
            createdBy: $this->userId(),
        ));

        return $this->successResponse(new StandardCostVersionResource($recalculated), $this->message('rolled_up'));
    }

    #[OA\Delete(path: '/api/v1/manufacturing/costing/rollup-versions/{id}', operationId: 'manufacturingCostingVersionsDestroy', summary: 'Delete a simulated version', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, CostingQueries $queries): JsonResponse
    {
        $version = $queries->version($id);
        Gate::authorize('delete', $version);
        $version->delete();

        return $this->successResponse(null, $this->message('deleted'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/costing/rollup-versions/{id}/freeze', operationId: 'manufacturingCostingVersionsFreeze', summary: 'Freeze a simulated version into the active standard', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Frozen version')])]
    public function freeze(FreezeStandardCostRollupVersionRequest $request, string $id, CostingQueries $queries, FreezeStandardCostRollupVersionHandler $handler): JsonResponse
    {
        Gate::authorize('freeze', $queries->version($id));

        return $this->successResponse(new StandardCostVersionResource($handler->handle(new FreezeStandardCostRollupVersionCommand($id, $this->userId()))), $this->message('frozen'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/costing/rollup-versions/{id}/archive', operationId: 'manufacturingCostingVersionsArchive', summary: 'Archive a frozen version', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Archived version')])]
    public function archive(ArchiveStandardCostRollupVersionRequest $request, string $id, CostingQueries $queries, FreezeStandardCostRollupVersionHandler $handler): JsonResponse
    {
        Gate::authorize('freeze', $queries->version($id));

        return $this->successResponse(new StandardCostVersionResource($handler->archive(new ArchiveStandardCostRollupVersionCommand($id))), $this->message('archived'));
    }

    #[OA\Get(path: '/api/v1/manufacturing/costing/rollup-versions/{id}/items', operationId: 'manufacturingCostingVersionItems', summary: 'Item summaries of a version', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Item cost summaries')])]
    public function items(string $id, CostingQueries $queries): JsonResponse
    {
        Gate::authorize('view', $queries->version($id));

        return $this->paged($queries->versionItems($id, $this->stringQuery('search'), $this->perPage(50)), StandardCostBreakdownResource::class);
    }

    #[OA\Get(path: '/api/v1/manufacturing/costing/rollup-versions/{id}/tree', operationId: 'manufacturingCostingVersionTree', summary: 'Exploded cost tree of a root item of a version', security: self::SECURITY, tags: ['ManufacturingCosting'], responses: [new OA\Response(response: 200, description: 'Tree nodes in depth-first order')])]
    public function tree(string $id, CostingQueries $queries): JsonResponse
    {
        Gate::authorize('view', $queries->version($id));

        return $this->successResponse(StandardCostNodeResource::collection($queries->tree($id, $this->stringQuery('root_item_id'))), $this->message('loaded'));
    }
}
