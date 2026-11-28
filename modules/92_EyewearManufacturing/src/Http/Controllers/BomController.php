<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EyewearManufacturing\Application\Handlers\CatalogHandler;
use Modules\EyewearManufacturing\Application\Queries\EyewearQueries;
use Modules\EyewearManufacturing\Http\Controllers\Concerns\InteractsWithEyewear;
use Modules\EyewearManufacturing\Http\Requests\SaveBomRuleRequest;
use Modules\EyewearManufacturing\Http\Resources\BomRuleResource;
use Modules\EyewearManufacturing\Models\BomRule;
use OpenApi\Attributes as OA;

/**
 * Parametric bill of materials of a model: the neutral structure and the colorway / caliber mapping matrix.
 */
final class BomController extends Controller
{
    use ApiResponse;
    use InteractsWithEyewear;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eyewear/models/{id}/bom-rules', operationId: 'eyewearBomRulesIndex', summary: 'Rules of the parametric bill of materials of a model', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function index(string $id, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', BomRule::class);

        return $this->successResponse(BomRuleResource::collection($queries->bomRules($id)), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/eyewear/models/{id}/bom-matrix', operationId: 'eyewearBomMatrix', summary: 'Colorway x caliber matrix with the components that apply to every combination', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Matrix')])]
    public function matrix(string $id, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', BomRule::class);

        return $this->successResponse($queries->bomMatrix($id), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/eyewear/models/{id}/bom-rules', operationId: 'eyewearBomRulesStore', summary: 'Add a neutral component or a colorway / caliber mapping', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function store(SaveBomRuleRequest $request, string $id, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('create', BomRule::class);

        return $this->createdResponse(new BomRuleResource($handler->saveBomRule($id, $request->validated(), null)), $this->message('bom_rule_saved'));
    }

    #[OA\Put(path: '/api/v1/eyewear/bom-rules/{id}', operationId: 'eyewearBomRulesUpdate', summary: 'Change a bill of materials rule', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function update(SaveBomRuleRequest $request, string $id, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('update', BomRule::query()->findOrFail($id));

        return $this->successResponse(new BomRuleResource($handler->saveBomRule(null, $request->validated(), $id)), $this->message('bom_rule_saved'));
    }

    #[OA\Delete(path: '/api/v1/eyewear/bom-rules/{id}', operationId: 'eyewearBomRulesDestroy', summary: 'Remove a bill of materials rule', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('delete', BomRule::query()->findOrFail($id));
        $handler->deleteBomRule($id);

        return $this->successResponse(null, $this->message('bom_rule_deleted'));
    }
}
