<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SupplierCatalog\Application\Services\MarginRecalculationService;
use Modules\SupplierCatalog\Http\Controllers\Concerns\InteractsWithSupplierCatalog;
use Modules\SupplierCatalog\Http\Requests\RecalculateMarginsRequest;
use Modules\SupplierCatalog\Http\Resources\DiffItemResource;
use Modules\SupplierCatalog\Http\Resources\DiffReportResource;
use Modules\SupplierCatalog\Models\PriceDiffItem;
use Modules\SupplierCatalog\Models\PriceDiffReport;
use OpenApi\Attributes as OA;

/**
 * Price diff alerts: the reports of the imports, their changed articles and the one-click margin protection.
 */
final class PriceDiffController extends Controller
{
    use ApiResponse;
    use InteractsWithSupplierCatalog;

    #[OA\Get(path: '/api/v1/supplier-catalog/price-diffs', operationId: 'supplierCatalogPriceDiffsIndex', summary: 'Price diff reports (filters: supplier_id, only_alerts)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Reports')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', PriceDiffReport::class);

        $query = PriceDiffReport::query()->with(['import:id,file_name', 'supplier:id,company_name'])->orderByDesc('created_at');

        if (request()->filled('supplier_id')) {
            $query->where('supplier_id', (string) request()->query('supplier_id'));
        }

        if (filter_var(request()->query('only_alerts', false), FILTER_VALIDATE_BOOLEAN)) {
            $query->where('items_above_threshold', '>', 0);
        }

        return $this->paged($query->paginate($this->perPage()), DiffReportResource::class);
    }

    #[OA\Get(path: '/api/v1/supplier-catalog/price-diffs/{reportId}', operationId: 'supplierCatalogPriceDiffsShow', summary: 'One price diff report with its changed articles (filters: only_alerts, promoted, min_delta, search; ordered by the largest increase)', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Report and items')])]
    public function show(string $reportId): JsonResponse
    {
        $report = PriceDiffReport::query()->with(['import:id,file_name', 'supplier:id,company_name'])->findOrFail($reportId);
        Gate::authorize('view', $report);

        $query = PriceDiffItem::query()->where('report_id', $report->id)->orderByDesc('delta_percent')->orderBy('id');

        if (filter_var(request()->query('only_alerts', false), FILTER_VALIDATE_BOOLEAN)) {
            $query->where('exceeds_threshold', true);
        }

        if (request()->filled('promoted')) {
            $query->where('is_promoted_product', filter_var(request()->query('promoted'), FILTER_VALIDATE_BOOLEAN));
        }

        if (request()->filled('min_delta') && is_numeric(request()->query('min_delta'))) {
            $query->where('delta_percent', '>=', (float) request()->query('min_delta'));
        }

        if (request()->filled('search')) {
            $term = str_replace(['%', '_'], ' ', mb_strtolower((string) request()->query('search')));
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(supplier_sku) LIKE ?', ['%'.$term.'%'])
                ->orWhereRaw('LOWER(manufacturer_code) LIKE ?', ['%'.$term.'%'])
                ->orWhereRaw('LOWER(description) LIKE ?', ['%'.$term.'%']));
        }

        $page = $query->paginate($this->perPage(50));

        return $this->successResponse([
            'report' => new DiffReportResource($report),
            'items' => DiffItemResource::collection($page->items()),
        ], $this->message('loaded'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }

    #[OA\Post(path: '/api/v1/supplier-catalog/price-diffs/{reportId}/recalculate-margins', operationId: 'supplierCatalogPriceDiffsRecalculateMargins', summary: 'Recalculate the sale price of the promoted products so their margin (or markup) is preserved, optionally re-pricing draft quotes', security: self::SECURITY, tags: ['Supplier Catalog'], responses: [new OA\Response(response: 200, description: 'Recalculation summary')])]
    public function recalculateMargins(string $reportId, RecalculateMarginsRequest $request, MarginRecalculationService $margins): JsonResponse
    {
        $report = PriceDiffReport::query()->findOrFail($reportId);
        Gate::authorize('update', $report);

        $summary = $margins->recalculate(
            $report,
            $request->validated('item_ids'),
            (string) ($request->validated('mode') ?? MarginRecalculationService::MODE_MARGIN),
            (bool) $request->validated('update_draft_quotes', false),
        );

        return $this->successResponse($summary, $this->message('margins_recalculated'));
    }
}
