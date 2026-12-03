<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\PlatformScalability\Http\Requests\ListDataRequest;
use Modules\PlatformScalability\Services\DataQuery;
use Modules\PlatformScalability\Services\StreamExporter;
use Modules\PlatformScalability\Support\DataSources;
use Modules\PlatformScalability\Support\Export\RowWriters;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Server side paged, sorted, filtered and searched datasets for the data tables, and the synchronous memory flat stream of a dataset.
 */
final class DataController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/platform/data-sources', operationId: 'platformDataSources', summary: 'Datasets the signed in user can page, stream and export, with their column whitelists', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'Datasets')])]
    public function sources(Request $request, DataSources $sources, ModuleAccessGate $gate, TenantContext $tenants): JsonResponse
    {
        $user = $request->user();
        $items = [];

        foreach ($sources->all() as $source) {
            if ($user instanceof User && $gate->allows($user, $tenants->getTenantId(), $source->module, 'read')) {
                $items[] = ['key' => $source->key, 'columns' => $source->columns, 'sortable' => $source->sortable, 'filterable' => $source->filterable, 'searchable' => $source->searchable];
            }
        }

        return $this->successResponse(['sources' => $items, 'formats' => RowWriters::FORMATS], (string) __('scalability.messages.sources_loaded'));
    }

    #[OA\Get(path: '/api/v1/platform/data/{resource}', operationId: 'platformDataList', summary: 'Paged dataset: offset (page, total) or cursor (keyset) pagination, sort, filter, debounced search', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'Rows and pagination meta')])]
    public function index(ListDataRequest $request, string $resource, DataSources $sources, DataQuery $queries): JsonResponse
    {
        $page = $queries->page($sources->get($resource), $request->validated());

        return $this->successResponse($page['items'], (string) __('scalability.messages.data_loaded'), 200, $page['meta']);
    }

    #[OA\Get(path: '/api/v1/platform/data/{resource}/stream', operationId: 'platformDataStream', summary: 'Stream a dataset as csv, json, ndjson or xml with flat memory', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'Streamed file'), new OA\Response(response: 422, description: 'Too large for a synchronous stream: use an export task')])]
    public function stream(ListDataRequest $request, string $resource, DataSources $sources, StreamExporter $exporter): StreamedResponse
    {
        return $exporter->response($sources->get($resource), $request->validated(), (string) ($request->validated('format') ?? 'csv'));
    }
}
