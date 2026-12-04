<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\TaxPaymentCompliance\Application\Services\VerrechnungssteuerService;
use Modules\TaxPaymentCompliance\Http\Controllers\Concerns\InteractsWithTaxPayments;
use Modules\TaxPaymentCompliance\Http\Requests\StoreVstDeclarationRequest;
use Modules\TaxPaymentCompliance\Http\Requests\StoreVstRefundClaimRequest;
use Modules\TaxPaymentCompliance\Http\Requests\VstActionRequest;
use Modules\TaxPaymentCompliance\Http\Requests\VstListRequest;
use Modules\TaxPaymentCompliance\Http\Requests\VstPaymentRequest;
use Modules\TaxPaymentCompliance\Http\Requests\VstPreviewRequest;
use Modules\TaxPaymentCompliance\Http\Resources\VstDeclarationResource;
use Modules\TaxPaymentCompliance\Http\Resources\VstRefundClaimResource;
use Modules\TaxPaymentCompliance\Models\VstDeclaration;
use Modules\TaxPaymentCompliance\Models\VstRefundClaim;
use OpenApi\Attributes as OA;

/**
 * Swiss Verrechnungssteuer (35%): dividend declaration (ESTV forms 103 and 102) with the 30-day payment deadline, the refund claim
 * (form 25) with its expiry, and the deadline tracker.
 */
final class VerrechnungssteuerController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxPayments;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly VerrechnungssteuerService $service) {}

    #[OA\Post(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/preview', operationId: 'taxPaymentsVstPreview', summary: 'Compute the Verrechnungssteuer on a benefit and its deadlines', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Tax, net amount and deadlines')])]
    public function preview(VstPreviewRequest $request): JsonResponse
    {
        Gate::authorize('viewAny', VstDeclaration::class);

        return $this->successResponse($this->service->preview((string) $request->validated('gross_amount'), (string) $request->validated('due_date')), $this->message('vst_computed'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/deadlines', operationId: 'taxPaymentsVstDeadlines', summary: 'Open payment and refund claim deadlines with the days left', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Deadlines, nearest first')])]
    public function deadlines(): JsonResponse
    {
        Gate::authorize('viewAny', VstDeclaration::class);

        return $this->successResponse($this->service->deadlines(), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/declarations', operationId: 'taxPaymentsVstDeclarations', summary: 'Verrechnungssteuer declarations', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Declarations')])]
    public function declarations(VstListRequest $request): JsonResponse
    {
        Gate::authorize('viewAny', VstDeclaration::class);

        return $this->paged($this->service->declarations($request->validated(), $this->perPage()), VstDeclarationResource::class);
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/declarations', operationId: 'taxPaymentsVstDeclarationStore', summary: 'Declare a taxable benefit (form 103 or 102): computes the tax and the payment deadline', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 201, description: 'Declaration')])]
    public function storeDeclaration(StoreVstDeclarationRequest $request): JsonResponse
    {
        Gate::authorize('create', VstDeclaration::class);

        return $this->createdResponse(new VstDeclarationResource($this->service->createDeclaration($request->validated(), $this->userId())), $this->message('vst_declaration_created'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/declarations/{id}', operationId: 'taxPaymentsVstDeclarationShow', summary: 'A Verrechnungssteuer declaration', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Declaration')])]
    public function showDeclaration(string $id): JsonResponse
    {
        $declaration = $this->service->declaration($id);
        Gate::authorize('view', $declaration);

        return $this->successResponse(new VstDeclarationResource($declaration), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/declarations/{id}/declare', operationId: 'taxPaymentsVstDeclare', summary: 'Mark the declaration as filed with the ESTV', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Declared')])]
    public function declare(string $id, VstActionRequest $request): JsonResponse
    {
        Gate::authorize('update', $this->service->declaration($id));

        return $this->successResponse(new VstDeclarationResource($this->service->declare($id, $this->userId())), $this->message('vst_declared'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/declarations/{id}/payment', operationId: 'taxPaymentsVstPay', summary: 'Record the payment of the tax to the ESTV', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Paid'), new OA\Response(response: 422, description: 'The amount is below the tax due')])]
    public function pay(string $id, VstPaymentRequest $request): JsonResponse
    {
        Gate::authorize('update', $this->service->declaration($id));
        $data = $request->validated();

        return $this->successResponse(new VstDeclarationResource($this->service->recordPayment($id, (string) $data['paid_on'], (string) $data['amount'], $data['payment_reference'] ?? null, $this->userId())), $this->message('vst_paid'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims', operationId: 'taxPaymentsVstClaims', summary: 'Verrechnungssteuer refund claims (form 25)', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Claims')])]
    public function claims(VstListRequest $request): JsonResponse
    {
        Gate::authorize('viewAny', VstRefundClaim::class);

        return $this->paged($this->service->claims($request->validated(), $this->perPage()), VstRefundClaimResource::class);
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims', operationId: 'taxPaymentsVstClaimStore', summary: 'Prepare a refund claim: computes the refund and the date it expires', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 201, description: 'Claim')])]
    public function storeClaim(StoreVstRefundClaimRequest $request): JsonResponse
    {
        Gate::authorize('create', VstRefundClaim::class);

        return $this->createdResponse(new VstRefundClaimResource($this->service->createClaim($request->validated(), $this->userId())), $this->message('vst_claim_created'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims/{id}', operationId: 'taxPaymentsVstClaimShow', summary: 'A refund claim', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Claim')])]
    public function showClaim(string $id): JsonResponse
    {
        $claim = $this->service->claim($id);
        Gate::authorize('view', $claim);

        return $this->successResponse(new VstRefundClaimResource($claim), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims/{id}/file', operationId: 'taxPaymentsVstClaimFile', summary: 'File the refund claim (refused once it has expired)', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Filed'), new OA\Response(response: 422, description: 'The claim has expired')])]
    public function fileClaim(string $id, VstActionRequest $request): JsonResponse
    {
        Gate::authorize('update', $this->service->claim($id));

        return $this->successResponse(new VstRefundClaimResource($this->service->fileClaim($id, $this->userId())), $this->message('vst_claim_filed'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/verrechnungssteuer/refund-claims/{id}/refund', operationId: 'taxPaymentsVstClaimRefund', summary: 'Record the refund received from the ESTV', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Refunded')])]
    public function refund(string $id, VstPaymentRequest $request): JsonResponse
    {
        Gate::authorize('update', $this->service->claim($id));
        $data = $request->validated();

        return $this->successResponse(new VstRefundClaimResource($this->service->recordRefund($id, (string) $data['paid_on'], (string) $data['amount'], $this->userId())), $this->message('vst_claim_refunded'));
    }
}
