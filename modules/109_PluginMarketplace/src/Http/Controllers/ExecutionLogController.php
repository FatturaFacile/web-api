<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PluginMarketplace\Application\Handlers\GetPluginExecutionLogsHandler;
use Modules\PluginMarketplace\Application\Queries\GetPluginExecutionLogsQuery;
use Modules\PluginMarketplace\Http\Controllers\Concerns\InteractsWithPlugins;
use Modules\PluginMarketplace\Http\Resources\ExecutionAuditResource;
use Modules\PluginMarketplace\Models\PluginExecutionAudit;
use OpenApi\Attributes as OA;

/**
 * The execution audit of the sandbox for the active company.
 */
final class ExecutionLogController extends Controller
{
    use ApiResponse;
    use InteractsWithPlugins;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/plugins/executions', operationId: 'pluginsExecutionsIndex', summary: 'Plugin execution audit (filters: plugin_id, success, from, to, page, per_page)', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Execution logs')])]
    public function index(GetPluginExecutionLogsHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', PluginExecutionAudit::class);

        $page = $handler->handle(new GetPluginExecutionLogsQuery(
            pluginId: $this->text('plugin_id'),
            success: $this->flag('success'),
            from: $this->text('from'),
            to: $this->text('to'),
            page: $this->page(),
            perPage: $this->perPage(25),
        ));

        return $this->paged($page, ExecutionAuditResource::class);
    }
}
