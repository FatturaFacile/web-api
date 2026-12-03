<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Http\Resources\SupplierVendorRatingResource;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingFeedbackService;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingReader;
use OpenApi\Attributes as OA;

/**
 * What a supplier sees of its own vendor rating on the portal. The tenant and the supplier come from the personal token
 * (never from the request), so a supplier only ever reads its own rating: no internal notes, no other supplier, no benchmark.
 */
final class SupplierPortalVendorRatingController extends Controller
{
    public function __construct(private readonly VendorRatingReader $reader, private readonly VendorRatingFeedbackService $feedback) {}

    #[OA\Get(path: '/api/v1/supplier-self-service/vendor-rating', operationId: 'showSupplierPortalVendorRating', description: 'The own vendor rating of the supplier: tier (A, B, C, BLOCKED), score, the four KPIs with their weights and sample sizes, the tier thresholds, compliance blocks and improvement hints (the KPI that costs the most points, tips per weak KPI, documents about to expire). Never internal notes, other suppliers or price benchmarks.', summary: 'My vendor rating', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Own rating and hints', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpVrPortalRating')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function show(Request $request): JsonResponse
    {
        /** @var Supplier $supplier */
        $supplier = $request->attributes->get('portalSupplier');
        $snapshot = $this->reader->current((string) $supplier->tenant_id, (string) $supplier->id);

        return response()->json(['data' => (new SupplierVendorRatingResource(['snapshot' => $snapshot, 'hints' => $snapshot === null ? [] : $this->feedback->hints($snapshot)]))->resolve($request)]);
    }
}
