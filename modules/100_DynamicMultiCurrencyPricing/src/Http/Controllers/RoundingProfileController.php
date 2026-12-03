<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DynamicMultiCurrencyPricing\Application\Services\RoundingProfileService;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\Concerns\InteractsWithFxPricing;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\PreviewRoundingRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\SaveRoundingProfileRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Resources\RoundingProfileResource;
use Modules\DynamicMultiCurrencyPricing\Models\RoundingProfile;
use OpenApi\Attributes as OA;

/**
 * Rounding profiles (Swiss 5 Rappen, psychological endings, industrial precision, custom steps and tiers) and the live rounding tester.
 */
final class RoundingProfileController extends Controller
{
    use ApiResponse;
    use InteractsWithFxPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-pricing/rounding-profiles', operationId: 'fxPricingRoundingProfilesIndex', summary: 'Rounding profiles of the company and the shipped ones', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Profiles')])]
    public function index(RoundingProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', RoundingProfile::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), RoundingProfileResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-pricing/rounding-profiles', operationId: 'fxPricingRoundingProfilesStore', summary: 'Create a rounding profile', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 201, description: 'Profile')])]
    public function store(SaveRoundingProfileRequest $request, RoundingProfileService $service): JsonResponse
    {
        Gate::authorize('create', RoundingProfile::class);

        return $this->createdResponse(new RoundingProfileResource($service->create($request->validated(), $this->userId())), $this->message('profile_saved'));
    }

    #[OA\Get(path: '/api/v1/fx-pricing/rounding-profiles/{id}', operationId: 'fxPricingRoundingProfilesShow', summary: 'One rounding profile', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function show(string $id, RoundingProfileService $service): JsonResponse
    {
        $profile = $service->find($id);
        Gate::authorize('view', $profile);

        return $this->successResponse(new RoundingProfileResource($profile), $this->message('shown'));
    }

    #[OA\Put(path: '/api/v1/fx-pricing/rounding-profiles/{id}', operationId: 'fxPricingRoundingProfilesUpdate', summary: 'Replace a rounding profile of the company', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function update(SaveRoundingProfileRequest $request, string $id, RoundingProfileService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new RoundingProfileResource($service->update($id, $request->validated())), $this->message('profile_saved'));
    }

    #[OA\Delete(path: '/api/v1/fx-pricing/rounding-profiles/{id}', operationId: 'fxPricingRoundingProfilesDestroy', summary: 'Delete a rounding profile that no price list uses', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, RoundingProfileService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('profile_deleted'));
    }

    #[OA\Post(path: '/api/v1/fx-pricing/rounding-profiles/preview', operationId: 'fxPricingRoundingPreview', summary: 'Live rounding tester: an amount against a stored profile or the rules typed in the form', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Raw and rounded amount')])]
    public function preview(PreviewRoundingRequest $request, RoundingProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', RoundingProfile::class);

        return $this->successResponse($service->preview($request->validated())->toArray(), $this->message('rounding_previewed'));
    }
}
