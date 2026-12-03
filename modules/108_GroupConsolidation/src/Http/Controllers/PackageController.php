<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GroupConsolidation\Application\Services\InternalPackageExtractor;
use Modules\GroupConsolidation\Application\Services\PackageParser;
use Modules\GroupConsolidation\Application\Services\PackageService;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Domain\Enums\PackageSource;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Http\Controllers\Concerns\InteractsWithGroupConsolidation;
use Modules\GroupConsolidation\Http\Requests\ImportPackageRequest;
use Modules\GroupConsolidation\Http\Resources\PackageResource;
use OpenApi\Attributes as OA;

/**
 * Reporting packages of the entities: import of an external trial balance, extraction from the ledger of an internal company.
 */
final class PackageController extends Controller
{
    use ApiResponse;
    use InteractsWithGroupConsolidation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/group-consolidation/nodes/{nodeId}/package', operationId: 'groupConsolidationPackageShow', summary: 'Reporting package of an entity (null when there is none)', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Package')])]
    public function show(string $nodeId, PerimeterGuard $guard, PackageService $service): JsonResponse
    {
        Gate::authorize('view', $guard->findNode($nodeId));
        $package = $service->find($nodeId);

        return $this->successResponse($package === null ? null : new PackageResource($package), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/nodes/{nodeId}/package/import', operationId: 'groupConsolidationPackageImport', summary: 'Import the trial balance of an entity from a CSV, Excel or JSON file', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 201, description: 'Package')])]
    public function import(ImportPackageRequest $request, string $nodeId, PerimeterGuard $guard, PackageParser $parser, PackageService $service): JsonResponse
    {
        $node = $guard->findNode($nodeId);
        Gate::authorize('update', $node);
        $perimeter = $guard->find((string) $node->perimeter_id);

        $file = $request->file('file');
        $content = $file !== null ? (string) file_get_contents($file->getRealPath()) : '';
        $name = $file?->getClientOriginalName() ?? 'package';
        $source = $parser->sourceOf($name, $content);
        $rows = $parser->parse($content, $source);

        return $this->createdResponse(new PackageResource($service->store($perimeter, $node, $rows, $source, $name, $this->userId())), $this->message('package_saved'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/nodes/{nodeId}/package/extract', operationId: 'groupConsolidationPackageExtract', summary: 'Extract the trial balance of an internal company from its ledger', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 201, description: 'Package')])]
    public function extract(string $nodeId, PerimeterGuard $guard, InternalPackageExtractor $extractor, PackageService $service): JsonResponse
    {
        $node = $guard->findNode($nodeId);
        Gate::authorize('update', $node);
        $perimeter = $guard->find((string) $node->perimeter_id);

        if ($node->is_external) {
            throw GroupConsolidationException::unprocessable('node_is_external');
        }

        $rows = $extractor->extract($perimeter, $node, $this->user());

        return $this->createdResponse(new PackageResource($service->store($perimeter, $node, $rows, PackageSource::Internal, null, $this->userId())), $this->message('package_saved'));
    }

    #[OA\Delete(path: '/api/v1/group-consolidation/nodes/{nodeId}/package', operationId: 'groupConsolidationPackageDestroy', summary: 'Delete the reporting package of an entity', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $nodeId, PerimeterGuard $guard, PackageService $service): JsonResponse
    {
        $node = $guard->findNode($nodeId);
        Gate::authorize('update', $node);
        $service->delete($guard->find((string) $node->perimeter_id), $node, $this->userId());

        return $this->successResponse(null, $this->message('package_deleted'));
    }
}
