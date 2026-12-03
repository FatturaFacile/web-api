<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSecurityVigilance\Application\Services\ComplianceService;
use Modules\PrivateSecurityVigilance\Application\Services\GuardService;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceType;
use Modules\PrivateSecurityVigilance\Http\Controllers\Concerns\InteractsWithPrivateSecurity;
use Modules\PrivateSecurityVigilance\Http\Requests\EligibilityRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\SaveGuardRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\SaveLicenseRequest;
use Modules\PrivateSecurityVigilance\Http\Resources\GuardResource;
use Modules\PrivateSecurityVigilance\Http\Resources\LicenseResource;
use Modules\PrivateSecurityVigilance\Models\FirearmLicense;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;
use OpenApi\Attributes as OA;

/**
 * Security guards, their regulatory documents and the eligibility check of an assignment.
 */
final class GuardController extends Controller
{
    use ApiResponse;
    use InteractsWithPrivateSecurity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/private-security/security-guards', operationId: 'privateSecurityGuardsIndex', summary: 'Guards with their compliance level (filters: search, qualification, availability_status, is_active)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Guards')])]
    public function index(GuardService $guards): JsonResponse
    {
        Gate::authorize('viewAny', SecurityGuard::class);

        return $this->paged($guards->list($this->filters(), $this->perPage()), GuardResource::class);
    }

    #[OA\Post(path: '/api/v1/private-security/security-guards', operationId: 'privateSecurityGuardsStore', summary: 'Register a guard', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 201, description: 'Guard')])]
    public function store(SaveGuardRequest $request, GuardService $guards): JsonResponse
    {
        Gate::authorize('create', SecurityGuard::class);

        return $this->createdResponse(new GuardResource($guards->create($request->validated())->load('licenses')), $this->message('guard_saved'));
    }

    #[OA\Get(path: '/api/v1/private-security/security-guards/{id}', operationId: 'privateSecurityGuardsShow', summary: 'Guard with its documents', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Guard')])]
    public function show(string $id, GuardService $guards): JsonResponse
    {
        $guard = $guards->find($id);
        Gate::authorize('view', $guard);

        return $this->successResponse(new GuardResource($guard), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/private-security/security-guards/{id}', operationId: 'privateSecurityGuardsUpdate', summary: 'Change a guard', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Guard')])]
    public function update(SaveGuardRequest $request, string $id, GuardService $guards): JsonResponse
    {
        Gate::authorize('update', $guards->find($id));

        return $this->successResponse(new GuardResource($guards->update($id, $request->validated())->load('licenses')), $this->message('guard_saved'));
    }

    #[OA\Delete(path: '/api/v1/private-security/security-guards/{id}', operationId: 'privateSecurityGuardsDestroy', summary: 'Remove a guard without open shifts', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, GuardService $guards): JsonResponse
    {
        Gate::authorize('delete', $guards->find($id));
        $guards->delete($id);

        return $this->successResponse(null, $this->message('guard_deleted'));
    }

    #[OA\Get(path: '/api/v1/private-security/security-guards/{id}/eligibility', operationId: 'privateSecurityGuardsEligibility', summary: 'Can this guard stand a service (service_type, requires_armed_guard, until)? Lists every missing or expired credential', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Eligibility report')])]
    public function eligibility(EligibilityRequest $request, string $id, GuardService $guards, ComplianceService $compliance): JsonResponse
    {
        $guard = $guards->find($id);
        Gate::authorize('view', $guard);
        $data = $request->validated();
        $until = Carbon::parse($data['until'] ?? now())->toImmutable();
        $report = $compliance->evaluate($guard, ServiceType::from($data['service_type']), (bool) ($data['requires_armed_guard'] ?? false), $until);

        return $this->successResponse($report->toArray() + ['guard_id' => (string) $guard->id, 'until' => $until->toDateString()], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/private-security/security-guards/{id}/firearm-licenses', operationId: 'privateSecurityLicensesStore', summary: 'Register a regulatory document of the guard', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 201, description: 'Document')])]
    public function storeLicense(SaveLicenseRequest $request, string $id, GuardService $guards): JsonResponse
    {
        Gate::authorize('create', FirearmLicense::class);

        return $this->createdResponse(new LicenseResource($guards->addLicense($id, $request->validated())), $this->message('license_saved'));
    }

    #[OA\Put(path: '/api/v1/private-security/security-guards/{id}/firearm-licenses/{licenseId}', operationId: 'privateSecurityLicensesUpdate', summary: 'Renew, suspend or revoke a document', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Document')])]
    public function updateLicense(SaveLicenseRequest $request, string $id, string $licenseId, GuardService $guards): JsonResponse
    {
        Gate::authorize('create', FirearmLicense::class);

        return $this->successResponse(new LicenseResource($guards->updateLicense($id, $licenseId, $request->validated())), $this->message('license_saved'));
    }

    #[OA\Delete(path: '/api/v1/private-security/security-guards/{id}/firearm-licenses/{licenseId}', operationId: 'privateSecurityLicensesDestroy', summary: 'Remove a document', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroyLicense(string $id, string $licenseId, GuardService $guards): JsonResponse
    {
        Gate::authorize('create', FirearmLicense::class);
        $guards->deleteLicense($id, $licenseId);

        return $this->successResponse(null, $this->message('license_deleted'));
    }
}
