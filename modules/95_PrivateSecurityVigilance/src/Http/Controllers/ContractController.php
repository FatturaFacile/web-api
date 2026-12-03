<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSecurityVigilance\Application\Services\ContractService;
use Modules\PrivateSecurityVigilance\Http\Controllers\Concerns\InteractsWithPrivateSecurity;
use Modules\PrivateSecurityVigilance\Http\Requests\SaveContractRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\SaveSiteRequest;
use Modules\PrivateSecurityVigilance\Http\Resources\ContractResource;
use Modules\PrivateSecurityVigilance\Http\Resources\SiteResource;
use Modules\PrivateSecurityVigilance\Models\Site;
use Modules\PrivateSecurityVigilance\Models\VigilanceContract;
use OpenApi\Attributes as OA;

/**
 * Vigilance service contracts and the protected client sites.
 */
final class ContractController extends Controller
{
    use ApiResponse;
    use InteractsWithPrivateSecurity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/private-security/vigilance-contracts', operationId: 'privateSecurityContractsIndex', summary: 'Vigilance contracts (filters: status, customer_id, service_category)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Contracts')])]
    public function index(ContractService $contracts): JsonResponse
    {
        Gate::authorize('viewAny', VigilanceContract::class);

        return $this->paged($contracts->list($this->filters(), $this->perPage()), ContractResource::class);
    }

    #[OA\Post(path: '/api/v1/private-security/vigilance-contracts', operationId: 'privateSecurityContractsStore', summary: 'Create a contract (recurring fee, callout allowance, SLA)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 201, description: 'Contract')])]
    public function store(SaveContractRequest $request, ContractService $contracts): JsonResponse
    {
        Gate::authorize('create', VigilanceContract::class);

        return $this->createdResponse(new ContractResource($contracts->create($request->validated())), $this->message('contract_saved'));
    }

    #[OA\Get(path: '/api/v1/private-security/vigilance-contracts/{id}', operationId: 'privateSecurityContractsShow', summary: 'Contract', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function show(string $id, ContractService $contracts): JsonResponse
    {
        $contract = $contracts->show($id);
        Gate::authorize('view', $contract);

        return $this->successResponse(new ContractResource($contract), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/private-security/vigilance-contracts/{id}', operationId: 'privateSecurityContractsUpdate', summary: 'Change a contract', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function update(SaveContractRequest $request, string $id, ContractService $contracts): JsonResponse
    {
        Gate::authorize('update', $contracts->find($id));

        return $this->successResponse(new ContractResource($contracts->update($id, $request->validated())), $this->message('contract_saved'));
    }

    #[OA\Delete(path: '/api/v1/private-security/vigilance-contracts/{id}', operationId: 'privateSecurityContractsDestroy', summary: 'Remove a contract that has no invoice and no alarm', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, ContractService $contracts): JsonResponse
    {
        Gate::authorize('delete', $contracts->find($id));
        $contracts->delete($id);

        return $this->successResponse(null, $this->message('contract_deleted'));
    }

    #[OA\Get(path: '/api/v1/private-security/sites', operationId: 'privateSecuritySitesIndex', summary: 'Protected client sites', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Sites')])]
    public function sites(ContractService $contracts): JsonResponse
    {
        Gate::authorize('viewAny', Site::class);

        return $this->paged($contracts->listSites($this->filters(), $this->perPage(100)), SiteResource::class);
    }

    #[OA\Post(path: '/api/v1/private-security/sites', operationId: 'privateSecuritySitesStore', summary: 'Register a protected site', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 201, description: 'Site')])]
    public function storeSite(SaveSiteRequest $request, ContractService $contracts): JsonResponse
    {
        Gate::authorize('create', Site::class);

        return $this->createdResponse(new SiteResource($contracts->createSite($request->validated())), $this->message('site_saved'));
    }

    #[OA\Put(path: '/api/v1/private-security/sites/{id}', operationId: 'privateSecuritySitesUpdate', summary: 'Change a protected site', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Site')])]
    public function updateSite(SaveSiteRequest $request, string $id, ContractService $contracts): JsonResponse
    {
        Gate::authorize('create', Site::class);

        return $this->successResponse(new SiteResource($contracts->updateSite($id, $request->validated())), $this->message('site_saved'));
    }
}
