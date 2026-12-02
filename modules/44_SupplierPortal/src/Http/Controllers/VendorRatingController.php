<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\SupplierPortal\Enums\VendorRatingTrigger;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\VendorRatingDashboardRequest;
use Modules\SupplierPortal\Http\Requests\VendorRatingHistoryRequest;
use Modules\SupplierPortal\Http\Requests\VendorRatingRecalculateRequest;
use Modules\SupplierPortal\Http\Resources\VendorRatingDashboardRowResource;
use Modules\SupplierPortal\Http\Resources\VendorRatingSnapshotResource;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;
use Modules\SupplierPortal\Services\SupplierPortalLedger;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingDashboardService;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingProfileService;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingReader;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingRecalculationRequester;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingSnapshotService;
use OpenApi\Attributes as OA;

/**
 * Automated ISO 9001 vendor rating for the buying staff: dashboard of all suppliers, scorecard with trend, snapshot history
 * and recalculation on demand.
 */
final class VendorRatingController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(
        private readonly VendorRatingDashboardService $dashboard,
        private readonly VendorRatingReader $reader,
        private readonly VendorRatingSnapshotService $snapshots,
        private readonly VendorRatingRecalculationRequester $requester,
        private readonly VendorRatingProfileService $profiles,
        private readonly SupplierPortalLedger $ledger,
    ) {}

    #[OA\Get(path: '/api/v1/supplier-portal/vendor-rating/dashboard', operationId: 'listVendorRatingDashboard', description: 'Every supplier with its latest vendor rating (score, tier A/B/C/BLOCKED, delta against the previous snapshot), with the count of suppliers per tier. Filters: search, tier (A, B, C, BLOCKED, UNRATED), min_score, max_score. Sort: score, name, tier, delta, computed_at. Suppliers never rated come last.', summary: 'Vendor rating dashboard', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'search', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        new OA\Parameter(name: 'tier', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['A', 'B', 'C', 'BLOCKED', 'UNRATED'])),
        new OA\Parameter(name: 'min_score', in: 'query', required: false, schema: new OA\Schema(type: 'number')),
        new OA\Parameter(name: 'max_score', in: 'query', required: false, schema: new OA\Schema(type: 'number')),
        new OA\Parameter(name: 'sort', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['score', 'name', 'tier', 'delta', 'computed_at'])),
        new OA\Parameter(name: 'direction', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['asc', 'desc'])),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Ratings and tier distribution', content: new OA\JsonContent(properties: [
            new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpVrDashboardRow')),
            new OA\Property(property: 'distribution', ref: '#/components/schemas/SpVrDistribution'),
        ])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function index(VendorRatingDashboardRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', VendorRatingSnapshot::class);
        $tenantId = $this->tenantId();

        return VendorRatingDashboardRowResource::collection($this->dashboard->page($tenantId, $request->validated()))
            ->additional(['distribution' => $this->dashboard->distribution($tenantId)]);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/vendor-rating/suppliers/{supplierId}', operationId: 'showVendorRatingScorecard', description: 'The scorecard of a supplier: the current snapshot with the breakdown of the four KPIs (value, weight, renormalised weight, data flag and sample), the trend line of the latest snapshots and the profile in force.', summary: 'Vendor rating scorecard of a supplier', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalSupplierId')], responses: [
        new OA\Response(response: 200, description: 'Scorecard', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpVrScorecard')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(string $supplierId): JsonResponse
    {
        $this->authorize('viewAny', VendorRatingSnapshot::class);
        $tenantId = $this->tenantId();
        $supplier = $this->supplier($supplierId);
        $current = $this->reader->current($tenantId, $supplierId);

        return response()->json(['data' => [
            'supplier' => ['id' => $supplier->id, 'code' => $supplier->supplier_code, 'name' => $supplier->company_name, 'status' => $supplier->status, 'qualification_status' => $supplier->qualification_status],
            'current' => $current === null ? null : (new VendorRatingSnapshotResource($current))->resolve(),
            'trend' => $this->reader->trend($tenantId, $supplierId)->all(),
            'profile' => $this->profiles->forTenant($tenantId)->toArray(),
        ]]);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/vendor-rating/suppliers/{supplierId}/snapshots', operationId: 'listVendorRatingSnapshots', description: 'Snapshot history of a supplier, newest first. Filters: trigger (EVENT, SCHEDULED, MANUAL), from and to (period end dates).', summary: 'Vendor rating snapshot history', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalSupplierId'),
        new OA\Parameter(name: 'trigger', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['EVENT', 'SCHEDULED', 'MANUAL'])),
        new OA\Parameter(name: 'from', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'date')),
        new OA\Parameter(name: 'to', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'date')),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Snapshots', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpVrSnapshot'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function snapshots(VendorRatingHistoryRequest $request, string $supplierId): AnonymousResourceCollection
    {
        $this->authorize('viewAny', VendorRatingSnapshot::class);
        $this->supplier($supplierId);

        return VendorRatingSnapshotResource::collection($this->reader->history($this->tenantId(), $supplierId, $request->validated()));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/vendor-rating/suppliers/{supplierId}/recalculate', operationId: 'recalculateVendorRatingSupplier', description: 'Rates one supplier now over the rolling window of the profile and stores a MANUAL snapshot.', summary: 'Recalculate the vendor rating of a supplier', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalSupplierId')], responses: [
        new OA\Response(response: 200, description: 'The new snapshot', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpVrSnapshot')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function recalculate(VendorRatingRecalculateRequest $request, string $supplierId): JsonResponse
    {
        $this->authorize('recalculate', VendorRatingSnapshot::class);
        $supplier = $this->supplier($supplierId);

        $snapshot = $this->snapshots->capture($this->tenantId(), (string) $supplier->id, VendorRatingTrigger::Manual, null, true);
        abort_if($snapshot === null, 404);

        $this->ledger->record('VENDOR_RATING_RECALCULATED', $snapshot, ['supplier_id' => $supplier->id, 'tier' => $snapshot->tier, 'score' => $snapshot->total_score]);

        return response()->json(['data' => (new VendorRatingSnapshotResource($snapshot))->resolve()]);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/vendor-rating/recalculate', operationId: 'recalculateVendorRatingAll', description: 'Queues the recalculation of every supplier of the company (MANUAL snapshots, one de-duplicated job per supplier).', summary: 'Recalculate every vendor rating', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], responses: [
        new OA\Response(response: 202, description: 'Recalculations queued', content: new OA\JsonContent(properties: [new OA\Property(property: 'queued', type: 'integer')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function recalculateAll(VendorRatingRecalculateRequest $request): JsonResponse
    {
        $this->authorize('recalculate', VendorRatingSnapshot::class);

        return response()->json(['queued' => $this->requester->forAllSuppliers($this->tenantId())], 202);
    }
}
