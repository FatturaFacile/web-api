<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\UniversalBankStatementImporter\Application\Services\ProfileService;
use Modules\UniversalBankStatementImporter\Http\Controllers\Concerns\InteractsWithBankImport;
use Modules\UniversalBankStatementImporter\Http\Requests\CloneProfileRequest;
use Modules\UniversalBankStatementImporter\Http\Requests\ImportProfileDocumentRequest;
use Modules\UniversalBankStatementImporter\Http\Requests\SaveProfileRequest;
use Modules\UniversalBankStatementImporter\Http\Resources\ProfileResource;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;
use OpenApi\Attributes as OA;

/**
 * Import profiles: the company's templates and the read only system presets (Viseca, Cornercard, Swisscard, TWINT, Nexi, Amex, PayPal, Stripe, Wise,
 * Revolut). Clone a preset to adapt it; export and import a profile with its rules as a JSON document.
 */
final class ProfileController extends Controller
{
    use ApiResponse;
    use InteractsWithBankImport;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/treasury/bank-import-profiles', operationId: 'bankImportProfilesIndex', summary: 'Import profiles of the company and the system presets', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Profiles')])]
    public function index(Request $request, ProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', BankImportProfile::class);

        $profiles = $service->list($request->query())->loadCount('rules');

        return $this->successResponse(ProfileResource::collection($profiles), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/treasury/bank-import-profiles/{id}', operationId: 'bankImportProfilesShow', summary: 'One import profile', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function show(string $id, ProfileService $service): JsonResponse
    {
        $profile = $service->find($id);
        Gate::authorize('view', $profile);

        return $this->successResponse(new ProfileResource($profile->loadCount('rules')), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-import-profiles', operationId: 'bankImportProfilesStore', summary: 'Create an import profile', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 201, description: 'Profile')])]
    public function store(SaveProfileRequest $request, ProfileService $service): JsonResponse
    {
        Gate::authorize('create', BankImportProfile::class);

        return $this->createdResponse(new ProfileResource($service->create($request->validated(), $this->userId())), $this->message('profile_saved'));
    }

    #[OA\Put(path: '/api/v1/treasury/bank-import-profiles/{id}', operationId: 'bankImportProfilesUpdate', summary: 'Change an import profile of the company', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function update(SaveProfileRequest $request, string $id, ProfileService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ProfileResource($service->update($id, $request->validated(), $this->userId())), $this->message('profile_saved'));
    }

    #[OA\Delete(path: '/api/v1/treasury/bank-import-profiles/{id}', operationId: 'bankImportProfilesDestroy', summary: 'Delete an import profile of the company with its rules', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ProfileService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('profile_deleted'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-import-profiles/{id}/clone', operationId: 'bankImportProfilesClone', summary: 'Clone a profile or system preset, with its rules, into the company', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 201, description: 'Profile')])]
    public function clone(CloneProfileRequest $request, string $id, ProfileService $service): JsonResponse
    {
        Gate::authorize('create', BankImportProfile::class);

        $copy = $service->cloneProfile($id, $request->validated('name'), $request->validated('bank_account_id'), $this->userId());

        return $this->createdResponse(new ProfileResource($copy->loadCount('rules')), $this->message('profile_cloned'));
    }

    #[OA\Get(path: '/api/v1/treasury/bank-import-profiles/{id}/export', operationId: 'bankImportProfilesExport', summary: 'Profile and rules as a portable JSON document', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Document')])]
    public function export(string $id, ProfileService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse($service->export($id), $this->message('profile_exported'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-import-profiles/import', operationId: 'bankImportProfilesImport', summary: 'Create a profile and its rules from an exported document', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 201, description: 'Profile')])]
    public function import(ImportProfileDocumentRequest $request, ProfileService $service): JsonResponse
    {
        Gate::authorize('create', BankImportProfile::class);

        return $this->createdResponse(new ProfileResource($service->import($request->validated(), $this->userId())->loadCount('rules')), $this->message('profile_imported'));
    }
}
