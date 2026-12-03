<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Storage;
use Modules\TransferPricing\Application\Services\AgreementService;
use Modules\TransferPricing\Http\Controllers\Concerns\InteractsWithTransferPricing;
use Modules\TransferPricing\Http\Requests\ActionRequest;
use Modules\TransferPricing\Http\Requests\AgreementAttachmentRequest;
use Modules\TransferPricing\Http\Requests\BenefitTestRequest;
use Modules\TransferPricing\Http\Requests\SaveAgreementRequest;
use Modules\TransferPricing\Http\Resources\AgreementResource;
use Modules\TransferPricing\Models\IntercompanyAgreement;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Intercompany service agreements and their benefit test registry.
 */
final class AgreementController extends Controller
{
    use ApiResponse;
    use InteractsWithTransferPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/transfer-pricing/agreements', operationId: 'transferPricingAgreementsIndex', summary: 'List the intercompany agreements', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Agreements')])]
    public function index(AgreementService $service): JsonResponse
    {
        Gate::authorize('viewAny', IntercompanyAgreement::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), AgreementResource::class);
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/agreements', operationId: 'transferPricingAgreementsStore', summary: 'Register an intercompany agreement', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 201, description: 'Agreement')])]
    public function store(SaveAgreementRequest $request, AgreementService $service): JsonResponse
    {
        Gate::authorize('create', IntercompanyAgreement::class);

        return $this->createdResponse(new AgreementResource($service->create($request->validated(), $this->userId())), $this->message('agreement_saved'));
    }

    #[OA\Get(path: '/api/v1/transfer-pricing/agreements/{id}', operationId: 'transferPricingAgreementsShow', summary: 'An intercompany agreement', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function show(string $id, AgreementService $service): JsonResponse
    {
        $agreement = $service->find($id);
        Gate::authorize('view', $agreement);

        return $this->successResponse(new AgreementResource($agreement), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/transfer-pricing/agreements/{id}', operationId: 'transferPricingAgreementsUpdate', summary: 'Change an intercompany agreement', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function update(SaveAgreementRequest $request, string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AgreementResource($service->update($id, $request->validated(), $this->userId())), $this->message('agreement_saved'));
    }

    #[OA\Delete(path: '/api/v1/transfer-pricing/agreements/{id}', operationId: 'transferPricingAgreementsDestroy', summary: 'Delete an agreement that no run used', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(ActionRequest $request, string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('agreement_deleted'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/agreements/{id}/activate', operationId: 'transferPricingAgreementsActivate', summary: 'Activate an agreement', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function activate(ActionRequest $request, string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AgreementResource($service->activate($id, $this->userId())), $this->message('agreement_activated'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/agreements/{id}/suspend', operationId: 'transferPricingAgreementsSuspend', summary: 'Suspend an agreement', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function suspend(ActionRequest $request, string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AgreementResource($service->suspend($id, $this->userId())), $this->message('agreement_suspended'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/agreements/{id}/benefit-test', operationId: 'transferPricingAgreementsBenefitTest', summary: 'Record the benefit test evidence (checklist) of an agreement', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function benefitTest(BenefitTestRequest $request, string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AgreementResource($service->recordBenefitTest($id, $request->validated(), $this->userId())), $this->message('benefit_test_saved'));
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/agreements/{id}/attachment', operationId: 'transferPricingAgreementsAttach', summary: 'Attach the signed contract', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function attach(AgreementAttachmentRequest $request, string $id, AgreementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AgreementResource($service->attach($id, $request->file('file'), $this->userId())), $this->message('attachment_saved'));
    }

    #[OA\Get(path: '/api/v1/transfer-pricing/agreements/{id}/attachment', operationId: 'transferPricingAgreementsAttachment', summary: 'Download the signed contract', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function attachment(string $id, AgreementService $service): StreamedResponse
    {
        Gate::authorize('view', $service->find($id));

        return Storage::disk('local')->download($service->attachmentPath($id));
    }
}
