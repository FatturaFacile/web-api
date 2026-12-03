<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PagoPaEbillHub\Application\Services\EbillBillerProfileService;
use Modules\PagoPaEbillHub\Http\Controllers\Concerns\InteractsWithHub;
use Modules\PagoPaEbillHub\Http\Requests\SaveBillerProfileRequest;
use Modules\PagoPaEbillHub\Http\Resources\EbillBillerResource;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use OpenApi\Attributes as OA;

/**
 * Swiss eBill biller profiles of the operating companies of the group.
 */
final class EbillBillerController extends Controller
{
    use ApiResponse;
    use InteractsWithHub;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fiscal/ebill/billers', operationId: 'ebillBillersIndex', summary: 'Biller profiles (filter by company_id, active)', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Biller profiles')])]
    public function index(EbillBillerProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', EbillBillerProfile::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), EbillBillerResource::class);
    }

    #[OA\Post(path: '/api/v1/fiscal/ebill/billers', operationId: 'ebillBillersStore', summary: 'Register a biller of an operating company', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 201, description: 'Biller profile')])]
    public function store(SaveBillerProfileRequest $request, EbillBillerProfileService $service): JsonResponse
    {
        Gate::authorize('create', EbillBillerProfile::class);

        return $this->createdResponse(new EbillBillerResource($service->create($request->validated(), $this->userId())), $this->message('biller_saved'));
    }

    #[OA\Get(path: '/api/v1/fiscal/ebill/billers/{id}', operationId: 'ebillBillersShow', summary: 'A biller profile', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Biller profile')])]
    public function show(string $id, EbillBillerProfileService $service): JsonResponse
    {
        $profile = $service->find($id);
        Gate::authorize('view', $profile);

        return $this->successResponse(new EbillBillerResource($profile), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/fiscal/ebill/billers/{id}', operationId: 'ebillBillersUpdate', summary: 'Change a biller profile (secrets are write-only)', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Biller profile')])]
    public function update(SaveBillerProfileRequest $request, string $id, EbillBillerProfileService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new EbillBillerResource($service->update($id, $request->validated(), $this->userId())), $this->message('biller_saved'));
    }

    #[OA\Delete(path: '/api/v1/fiscal/ebill/billers/{id}', operationId: 'ebillBillersDestroy', summary: 'Remove a biller profile', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, EbillBillerProfileService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('biller_deleted'));
    }

    #[OA\Post(path: '/api/v1/fiscal/ebill/billers/{id}/test-connection', operationId: 'ebillBillersTestConnection', summary: 'Check the credentials and the reachability of the eBill network for a biller', security: self::SECURITY, tags: ['eBill hub'], responses: [new OA\Response(response: 200, description: 'Result')])]
    public function testConnection(string $id, EbillBillerProfileService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse($service->testConnection($id), $this->message('connection_tested'));
    }
}
