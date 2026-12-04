<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\Procurement\Http\Controllers\Concerns\ProcurementControllerHelpers;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Http\Requests\GrantOverrideRequest;
use Modules\SupplierMaster\Http\Resources\OverrideResource;
use Modules\SupplierMaster\Http\Resources\RatingSnapshotResource;
use Modules\SupplierMaster\Models\PoOverride;
use Modules\SupplierMaster\Services\OverrideService;
use Modules\SupplierMaster\Services\SupplierEligibilityService;
use Modules\SupplierMaster\Services\VendorRatingService;

/**
 * Vendor rating (current, history, recalculation), purchase order eligibility of a supplier and the audited overrides.
 */
final class RatingController extends Controller
{
    use ProcurementControllerHelpers;

    public function __construct(
        private readonly VendorRatingService $ratings,
        private readonly SupplierEligibilityService $eligibility,
        private readonly OverrideService $overrides,
    ) {}

    /**
     * Current rating with the component breakdown, calculated now when the supplier has no snapshot yet.
     */
    public function show(string $id): JsonResponse
    {
        $supplier = Supplier::query()->findOrFail($id);
        $latest = $this->ratings->latest($supplier);

        if ($latest === null) {
            $calculated = $this->ratings->recalculate($supplier, 'first_view');
            $latest = $calculated['snapshot'];

            if ($latest === null) {
                return response()->json(['data' => ['rated' => false, 'components' => $calculated['components'], 'weights' => $calculated['weights'], 'sample' => $calculated['sample'], 'eligibility' => $this->eligibility->evaluate($supplier->refresh())]]);
            }
        }

        return response()->json(['data' => ['rated' => true] + (new RatingSnapshotResource($latest))->resolve() + ['eligibility' => $this->eligibility->evaluate($supplier->refresh())]]);
    }

    public function history(string $id): JsonResponse
    {
        $supplier = Supplier::query()->findOrFail($id);

        return response()->json(['data' => RatingSnapshotResource::collection($this->ratings->history($supplier))->resolve()]);
    }

    public function recalculate(string $id): JsonResponse
    {
        $supplier = Supplier::query()->findOrFail($id);
        $this->authorize('update', $supplier);
        $result = $this->ratings->recalculate($supplier, 'manual', true);

        return response()->json(['data' => ['score' => $result['score'], 'tier' => $result['tier'], 'components' => $result['components'], 'weights' => $result['weights'], 'sample' => $result['sample']]]);
    }

    public function recalculateAll(): JsonResponse
    {
        Gate::authorize('supplier-master.configure');

        return response()->json(['data' => ['rated' => $this->ratings->recalculateAll('batch')]]);
    }

    /**
     * Whether purchase orders may be created, approved and issued: one evaluation per stage.
     */
    public function eligibility(string $id): JsonResponse
    {
        $supplier = Supplier::query()->findOrFail($id);

        return response()->json(['data' => [
            'create' => $this->eligibility->evaluate($supplier, 'create'),
            'approve' => $this->eligibility->evaluate($supplier, 'approve'),
            'issue' => $this->eligibility->evaluate($supplier, 'issue'),
            'payment' => $this->eligibility->evaluate($supplier, 'payment'),
        ]]);
    }

    public function overrides(string $id): JsonResponse
    {
        return response()->json(['data' => OverrideResource::collection($this->overrides->forSupplier(Supplier::query()->findOrFail($id)))->resolve()]);
    }

    public function grantOverride(GrantOverrideRequest $request, string $id): JsonResponse
    {
        Gate::authorize('supplier-master.override');
        $supplier = Supplier::query()->findOrFail($id);

        $override = $this->overrides->grant($supplier, $request->validated('actions'), (string) $request->validated('reason'), $request->validated('valid_until'), (string) $this->actorId($request));

        return (new OverrideResource($override))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    public function revokeOverride(Request $request, string $id): OverrideResource
    {
        Gate::authorize('supplier-master.override');

        return new OverrideResource($this->overrides->revoke(PoOverride::query()->findOrFail($id), (string) $this->actorId($request)));
    }
}
