<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PluginMarketplace\Application\Handlers\BrowseMarketplaceCatalogHandler;
use Modules\PluginMarketplace\Application\Handlers\GetMarketplacePluginHandler;
use Modules\PluginMarketplace\Application\Queries\BrowseMarketplaceCatalogQuery;
use Modules\PluginMarketplace\Application\Queries\GetMarketplacePluginQuery;
use Modules\PluginMarketplace\Http\Controllers\Concerns\InteractsWithPlugins;
use Modules\PluginMarketplace\Http\Resources\CatalogPluginResource;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;
use OpenApi\Attributes as OA;

/**
 * The marketplace catalog: browse the signed plugins and read one of them with its permissions, hosts, extension points and README.
 */
final class CatalogController extends Controller
{
    use ApiResponse;
    use InteractsWithPlugins;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/plugins/catalog', operationId: 'pluginsCatalogIndex', summary: 'Marketplace catalog (filters: category, search, verified, installed, page, per_page)', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Catalog page')])]
    public function index(BrowseMarketplaceCatalogHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', MarketplacePluginManifest::class);

        $page = $handler->handle(new BrowseMarketplaceCatalogQuery(
            category: $this->text('category'),
            search: $this->text('search'),
            verified: $this->flag('verified'),
            installed: $this->flag('installed'),
            page: $this->page(),
            perPage: $this->perPage(),
        ));

        return $this->paged($page, CatalogPluginResource::class);
    }

    #[OA\Get(path: '/api/v1/plugins/catalog/{pluginId}', operationId: 'pluginsCatalogShow', summary: 'One catalog plugin with its manifest and README', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Plugin')])]
    public function show(string $pluginId, GetMarketplacePluginHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', MarketplacePluginManifest::class);
        $view = $handler->handle(new GetMarketplacePluginQuery($pluginId));

        return $this->successResponse(new CatalogPluginResource($view), $this->message('loaded'));
    }
}
