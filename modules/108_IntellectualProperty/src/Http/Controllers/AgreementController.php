<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IntellectualProperty\Application\Services\AgreementService;
use Modules\IntellectualProperty\Http\Controllers\Concerns\InteractsWithIp;
use Modules\IntellectualProperty\Http\Requests\AgreementStatusRequest;
use Modules\IntellectualProperty\Http\Requests\SaveAgreementRequest;
use Modules\IntellectualProperty\Http\Resources\AgreementResource;
use Modules\IntellectualProperty\Models\IpLicensingAgreement;
use OpenApi\Attributes as OA;

/**
 * Licensing agreements (in / out): counterparty, licensed IP and SKUs, royalty terms, minimum guarantee, advance and withholding regime.
 */
final class AgreementController extends Controller
{
    use ApiResponse;
    use InteractsWithIp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/ip/agreements', operationId: 'ipAgreementsIndex', summary: 'Licensing agreements with filters and paging', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Agreements')])]
    public function index(AgreementService $service): JsonResponse
    {
        Gate::authorize('viewAny', IpLicensingAgreement::class);

        return $this->paged($service->list($this->filters(), $this->perPage()), AgreementResource::class);
    }

    #[OA\Post(path: '/api/v1/ip/agreements', operationId: 'ipAgreementsStore', summary: 'Create a licensing agreement (draft)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 201, description: 'Agreement')])]
    public function store(SaveAgreementRequest $request, AgreementService $service): JsonResponse
    {
        Gate::authorize('create', IpLicensingAgreement::class);

        return $this->createdResponse(new AgreementResource($service->create($request->validated(), $this->userId())), $this->message('agreement_saved'));
    }

    #[OA\Get(path: '/api/v1/ip/agreements/{id}', operationId: 'ipAgreementsShow', summary: 'A licensing agreement', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function show(string $id, AgreementService $service): JsonResponse
    {
        $agreement = $service->find($id);
        Gate::authorize('view', $agreement);

        return $this->successResponse(new AgreementResource($agreement), $this->message('listed'));
    }

    #[OA\Put(path: '/api/v1/ip/agreements/{id}', operationId: 'ipAgreementsUpdate', summary: 'Change the terms of a draft or suspended agreement', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function update(SaveAgreementRequest $request, string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AgreementResource($service->update($id, $request->validated())), $this->message('agreement_saved'));
    }

    #[OA\Delete(path: '/api/v1/ip/agreements/{id}', operationId: 'ipAgreementsDestroy', summary: 'Delete an agreement without statements', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('agreement_deleted'));
    }

    #[OA\Post(path: '/api/v1/ip/agreements/{id}/status', operationId: 'ipAgreementsStatus', summary: 'Activate, suspend or terminate an agreement', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function status(AgreementStatusRequest $request, string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AgreementResource($service->changeStatus($id, (string) $request->validated('status'))), $this->message('agreement_status_changed'));
    }
}
