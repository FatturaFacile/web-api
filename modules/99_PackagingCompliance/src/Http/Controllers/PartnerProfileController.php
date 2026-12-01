<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PackagingCompliance\Application\Services\PartnerProfileService;
use Modules\PackagingCompliance\Http\Controllers\Concerns\InteractsWithPackaging;
use Modules\PackagingCompliance\Http\Requests\SavePartnerProfileRequest;
use Modules\PackagingCompliance\Http\Resources\PartnerProfileResource;
use Modules\PackagingCompliance\Models\PartnerEnvironmentalProfile;
use OpenApi\Attributes as OA;

/**
 * Environmental (CONAI) status of a customer or partner.
 */
final class PartnerProfileController extends Controller
{
    use ApiResponse;
    use InteractsWithPackaging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/contacts/{id}/environmental-profile', operationId: 'partnerEnvironmentalProfileShow', summary: 'CONAI status of a customer (a standard user when none is stored)', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function show(string $id, PartnerProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', PartnerEnvironmentalProfile::class);
        $profile = $service->find($id);

        return $this->successResponse($profile === null ? PartnerProfileResource::defaults($id) : new PartnerProfileResource($profile), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/contacts/{id}/environmental-profile', operationId: 'partnerEnvironmentalProfileUpdate', summary: 'Set the CONAI status of a customer', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function update(SavePartnerProfileRequest $request, string $id, PartnerProfileService $service): JsonResponse
    {
        Gate::authorize('create', PartnerEnvironmentalProfile::class);

        return $this->successResponse(new PartnerProfileResource($service->save($id, $request->validated(), $this->userId())), $this->message('profile_saved'));
    }
}
