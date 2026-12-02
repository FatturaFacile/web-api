<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Storage;
use Modules\CorporateInsurance\Application\Services\ClaimService;
use Modules\CorporateInsurance\Http\Controllers\Concerns\InteractsWithInsurance;
use Modules\CorporateInsurance\Http\Requests\AppraiseClaimRequest;
use Modules\CorporateInsurance\Http\Requests\ClaimDecisionRequest;
use Modules\CorporateInsurance\Http\Requests\SaveClaimCostRequest;
use Modules\CorporateInsurance\Http\Requests\SaveClaimRequest;
use Modules\CorporateInsurance\Http\Requests\SettleIndemnityRequest;
use Modules\CorporateInsurance\Http\Requests\UploadClaimAttachmentRequest;
use Modules\CorporateInsurance\Http\Resources\ClaimCostResource;
use Modules\CorporateInsurance\Http\Resources\ClaimResource;
use Modules\CorporateInsurance\Models\CorporateClaim;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Claim dossiers: lifecycle (open, appraisal, approval or rejection, indemnity settlement), cost ledger and attachments.
 */
final class ClaimController extends Controller
{
    use ApiResponse;
    use InteractsWithInsurance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/corporate-insurance/claims', operationId: 'corporateInsuranceClaimsIndex', summary: 'Claim dossiers, active (damage suffered) and passive (third party liability)', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Claims')])]
    public function index(ClaimService $service): JsonResponse
    {
        Gate::authorize('viewAny', CorporateClaim::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), ClaimResource::class);
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/claims', operationId: 'corporateInsuranceClaimsStore', summary: 'Open a claim dossier', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 201, description: 'Claim')])]
    public function store(SaveClaimRequest $request, ClaimService $service): JsonResponse
    {
        Gate::authorize('create', CorporateClaim::class);

        return $this->createdResponse(new ClaimResource($service->create($request->validated(), $this->userId())), $this->message('claim_saved'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/claims/{id}', operationId: 'corporateInsuranceClaimsShow', summary: 'A claim dossier with its cost ledger', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Claim')])]
    public function show(string $id, ClaimService $service): JsonResponse
    {
        $claim = $service->find($id);
        Gate::authorize('view', $claim);

        return $this->successResponse(new ClaimResource($claim), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/corporate-insurance/claims/{id}', operationId: 'corporateInsuranceClaimsUpdate', summary: 'Change the data of an open claim', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Claim')])]
    public function update(SaveClaimRequest $request, string $id, ClaimService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ClaimResource($service->update($id, $request->validated(), $this->userId())), $this->message('claim_saved'));
    }

    #[OA\Delete(path: '/api/v1/corporate-insurance/claims/{id}', operationId: 'corporateInsuranceClaimsDestroy', summary: 'Delete an open claim without costs', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ClaimService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('claim_deleted'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/claims/{id}/appraisal', operationId: 'corporateInsuranceClaimsAppraise', summary: 'Record the loss adjuster appraisal and work out deductible, uncovered share and net indemnity', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Claim')])]
    public function appraise(AppraiseClaimRequest $request, string $id, ClaimService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ClaimResource($service->appraise($id, $request->validated(), $this->userId())), $this->message('claim_appraised'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/claims/{id}/settlement-breakdown', operationId: 'corporateInsuranceClaimsBreakdown', summary: 'Deductible and uncovered share calculation of the current appraisal', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Breakdown')])]
    public function breakdown(string $id, ClaimService $service): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse($service->breakdown($id), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/claims/{id}/approve', operationId: 'corporateInsuranceClaimsApprove', summary: 'Approve the appraised claim and book the indemnity receivable', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Claim')])]
    public function approve(ClaimDecisionRequest $request, string $id, ClaimService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ClaimResource($service->approve($id, $request->validated('approved_on'), $this->userId())), $this->message('claim_approved'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/claims/{id}/reject', operationId: 'corporateInsuranceClaimsReject', summary: 'Reject a claim', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Claim')])]
    public function reject(ClaimDecisionRequest $request, string $id, ClaimService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ClaimResource($service->reject($id, (string) $request->validated('rejection_reason'), $this->userId())), $this->message('claim_rejected'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/claims/{id}/settle-indemnity', operationId: 'corporateInsuranceClaimsSettle', summary: 'Record an indemnity receipt and reconcile it to the insurer receivable in the General Ledger', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Claim')])]
    public function settle(SettleIndemnityRequest $request, string $id, ClaimService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ClaimResource($service->settleIndemnity($id, $request->validated(), $this->userId())), $this->message('indemnity_settled'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/claims/{id}/costs', operationId: 'corporateInsuranceClaimCostsIndex', summary: 'Cost ledger of a claim', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Costs')])]
    public function costs(string $id, ClaimService $service): JsonResponse
    {
        $claim = $service->find($id);
        Gate::authorize('view', $claim);

        return $this->successResponse(ClaimCostResource::collection($claim->costs), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/claims/{id}/costs', operationId: 'corporateInsuranceClaimCostsStore', summary: 'Add a repair order, supplier invoice or appraisal fee to the cost ledger', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 201, description: 'Cost')])]
    public function addCost(SaveClaimCostRequest $request, string $id, ClaimService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->createdResponse(new ClaimCostResource($service->addCost($id, $request->validated(), $this->userId())), $this->message('cost_saved'));
    }

    #[OA\Delete(path: '/api/v1/corporate-insurance/claims/{id}/costs/{costId}', operationId: 'corporateInsuranceClaimCostsDestroy', summary: 'Remove a cost line that was not posted', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function removeCost(string $id, string $costId, ClaimService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $service->removeCost($id, $costId);

        return $this->successResponse(null, $this->message('cost_deleted'));
    }

    #[OA\Post(path: '/api/v1/corporate-insurance/claims/{id}/attachments', operationId: 'corporateInsuranceClaimAttachmentsStore', summary: 'Upload a photo, appraisal, invoice or authority report to the dossier', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 201, description: 'Attachment')])]
    public function upload(UploadClaimAttachmentRequest $request, string $id, ClaimService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $meta = $service->addAttachment($id, $request->file('file'), (string) $request->validated('kind'), $this->userId());

        return $this->createdResponse(array_diff_key($meta, ['path' => 1]), $this->message('attachment_saved'));
    }

    #[OA\Get(path: '/api/v1/corporate-insurance/claims/{id}/attachments/{attachmentId}', operationId: 'corporateInsuranceClaimAttachmentsDownload', summary: 'Download an attachment of the dossier', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function download(string $id, string $attachmentId, ClaimService $service): StreamedResponse
    {
        Gate::authorize('view', $service->find($id));
        $file = $service->attachment($id, $attachmentId);

        return Storage::download($file['path'], $file['name'], ['Content-Type' => $file['mime']]);
    }

    #[OA\Delete(path: '/api/v1/corporate-insurance/claims/{id}/attachments/{attachmentId}', operationId: 'corporateInsuranceClaimAttachmentsDestroy', summary: 'Remove an attachment of the dossier', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function removeAttachment(string $id, string $attachmentId, ClaimService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $service->removeAttachment($id, $attachmentId, $this->userId());

        return $this->successResponse(null, $this->message('attachment_deleted'));
    }
}
