<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\VendorRatingProfileRequest;
use Modules\SupplierPortal\Http\Resources\VendorRatingProfileResource;
use Modules\SupplierPortal\Models\VendorRatingProfile;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingProfileService;
use OpenApi\Attributes as OA;

/**
 * The weighting and threshold profile of the vendor rating of the company.
 */
final class VendorRatingProfileController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly VendorRatingProfileService $profiles) {}

    #[OA\Get(path: '/api/v1/supplier-portal/vendor-rating/profile', operationId: 'showVendorRatingProfile', description: 'The weights of the four KPIs (they add up to 100), the lower bounds of tiers A, B and C and the rolling window in months. The default profile (40/30/15/15, 85/70/50, 12 months) is created on first read.', summary: 'Show the vendor rating profile', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], responses: [
        new OA\Response(response: 200, description: 'Profile', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpVrProfile')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function show(): VendorRatingProfileResource
    {
        $this->authorize('viewAny', VendorRatingSnapshot::class);

        return new VendorRatingProfileResource($this->profiles->ensureDefault($this->tenantId()));
    }

    #[OA\Put(path: '/api/v1/supplier-portal/vendor-rating/profile', operationId: 'updateVendorRatingProfile', description: 'Changes the weights (exactly 100 in total), the thresholds (A > B > C > 0, A at most 100) and the rolling window (1 to 60 months). Owners, administrators, procurement managers or supplier_portal.vendor_rating_manage. Existing snapshots keep the profile they were computed with.', summary: 'Update the vendor rating profile', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SpVrProfileRequest')), tags: ['Supplier Portal'], responses: [
        new OA\Response(response: 200, description: 'Profile saved', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpVrProfile')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function update(VendorRatingProfileRequest $request): VendorRatingProfileResource
    {
        $this->authorize('manageProfile', VendorRatingProfile::class);

        return new VendorRatingProfileResource($this->profiles->update($this->tenantId(), $request->validated(), $this->userId()));
    }
}
