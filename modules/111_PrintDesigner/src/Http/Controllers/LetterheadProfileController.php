<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrintDesigner\Application\Services\LetterheadProfileService;
use Modules\PrintDesigner\Http\Controllers\Concerns\InteractsWithPrintDesigner;
use Modules\PrintDesigner\Http\Requests\LetterheadProfileRequest;
use Modules\PrintDesigner\Http\Resources\LetterheadProfileResource;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;
use OpenApi\Attributes as OA;

/**
 * Multi-brand letterhead profiles (logos, header and footer, colours and bank accounts of each commercial brand).
 */
final class LetterheadProfileController extends Controller
{
    use ApiResponse;
    use InteractsWithPrintDesigner;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/print-templates/letterhead-profiles', operationId: 'printLetterheadsIndex', summary: 'Letterhead profiles of the tenant', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Profiles')])]
    public function index(LetterheadProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', TenantLetterheadProfile::class);

        return $this->successResponse(LetterheadProfileResource::collection($service->all()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/print-templates/letterhead-profiles', operationId: 'printLetterheadsStore', summary: 'Create a letterhead profile', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 201, description: 'Profile')])]
    public function store(LetterheadProfileRequest $request, LetterheadProfileService $service): JsonResponse
    {
        Gate::authorize('create', TenantLetterheadProfile::class);

        return $this->createdResponse(new LetterheadProfileResource($service->create($request->validated(), $this->userId())), $this->message('letterhead_saved'));
    }

    #[OA\Put(path: '/api/v1/print-templates/letterhead-profiles/{id}', operationId: 'printLetterheadsUpdate', summary: 'Change a letterhead profile', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function update(LetterheadProfileRequest $request, string $id, LetterheadProfileService $service): JsonResponse
    {
        $profile = $service->find($id);
        Gate::authorize('update', $profile);

        return $this->successResponse(new LetterheadProfileResource($service->update($profile, $request->validated(), $this->userId())), $this->message('letterhead_saved'));
    }

    #[OA\Delete(path: '/api/v1/print-templates/letterhead-profiles/{id}', operationId: 'printLetterheadsDestroy', summary: 'Delete a letterhead profile (its templates keep working without a brand)', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, LetterheadProfileService $service): JsonResponse
    {
        $profile = $service->find($id);
        Gate::authorize('delete', $profile);
        $service->delete($profile);

        return $this->successResponse(null, $this->message('letterhead_deleted'));
    }
}
