<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Storage;
use Illuminate\Validation\ValidationException;
use Modules\Treasury\Http\Requests\F24PrefillRequest;
use Modules\Treasury\Http\Requests\F24QuietanzaRequest;
use Modules\Treasury\Http\Requests\F24RavvedimentoRequest;
use Modules\Treasury\Http\Requests\F24RejectRequest;
use Modules\Treasury\Http\Requests\F24SubmitRequest;
use Modules\Treasury\Http\Requests\F24TaxCreditRequest;
use Modules\Treasury\Http\Resources\F24DelegationResource;
use Modules\Treasury\Models\F24Delegation;
use Modules\Treasury\Models\F24DelegationLine;
use Modules\Treasury\Services\F24\F24PrefillService;
use Modules\Treasury\Services\F24\F24RavvedimentoCalculator;
use Modules\Treasury\Services\F24\F24TaxCreditService;
use Modules\Treasury\Services\F24\F24WorkflowService;
use Modules\Treasury\Services\TreasuryLedgerAccounts;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Electronic F24: prefill from the accounting modules, ravvedimento operoso, Entratel export, submission, quietanza and
 * the register of the credits available for compensation.
 */
final class F24FlowController extends Controller
{
    use ApiResponse;

    private const string DEFAULT_LEGAL_INTEREST = '2.50';

    public function __construct(
        private readonly F24WorkflowService $workflow,
        private readonly F24PrefillService $prefill,
        private readonly F24RavvedimentoCalculator $ravvedimento,
        private readonly F24TaxCreditService $credits,
        private readonly TenantContext $tenantContext,
    ) {}

    #[OA\Get(
        path: '/api/v1/treasury/f24/prefill',
        operationId: 'prefillTreasuryF24',
        description: 'Lines of the F24 of a month taken from the VAT settlement, the withholding taxes and the payroll, each with a reference to its source.',
        summary: 'Prefill an F24 from the accounting modules',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury F24'],
        parameters: [
            new OA\Parameter(name: 'year', in: 'query', required: true, schema: new OA\Schema(type: 'integer')),
            new OA\Parameter(name: 'month', in: 'query', required: true, schema: new OA\Schema(type: 'integer')),
        ],
        responses: [new OA\Response(response: 200, description: 'Prefilled lines', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function prefillMonth(F24PrefillRequest $request): JsonResponse
    {
        return $this->successResponse($this->prefill->forMonth((int) $request->validated('year'), (int) $request->validated('month')));
    }

    #[OA\Post(
        path: '/api/v1/treasury/f24/ravvedimento',
        operationId: 'previewTreasuryF24Ravvedimento',
        description: 'Reduced penalty and legal interest lines for a tax paid late.',
        summary: 'Preview the ravvedimento operoso lines',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury F24'],
        responses: [new OA\Response(response: 200, description: 'Penalty and interest lines', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function ravvedimento(F24RavvedimentoRequest $request): JsonResponse
    {
        $data = $request->validated();
        $rate = $data['legal_interest_percent'] ?? TreasuryLedgerAccounts::preference((string) $this->tenantContext->getTenantId(), 'f24', 'legal_interest_percent') ?? self::DEFAULT_LEGAL_INTEREST;
        $line = new F24DelegationLine([
            'section' => $data['section'],
            'tax_code' => $data['tax_code'],
            'installment' => $data['installment'] ?? null,
            'reference_year' => $data['reference_year'] ?? null,
            'debit_amount' => bcadd((string) $data['amount'], '0', 2),
        ]);

        return $this->successResponse([
            'legal_interest_percent' => (string) $rate,
            'lines' => $this->ravvedimento->lines($line, CarbonImmutable::parse($data['due_date']), CarbonImmutable::parse($data['payment_date']), (string) $rate),
        ]);
    }

    #[OA\Post(
        path: '/api/v1/treasury/f24/delegations/{id}/export-entratel',
        operationId: 'exportTreasuryF24Entratel',
        description: 'Runs the formal checks of the telematic channel and stores the fixed-length Entratel flow (1900-byte A, M, V and Z records).',
        summary: 'Export the F24 as Entratel flow',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury F24'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Exported delegation', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Formal checks failed', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function exportEntratel(string $id): JsonResponse
    {
        $delegation = $this->workflow->export(F24Delegation::query()->findOrFail($id));

        return $this->successResponse(new F24DelegationResource($delegation), __('treasury_flows.messages.f24_exported'));
    }

    #[OA\Post(
        path: '/api/v1/treasury/f24/delegations/{id}/submit',
        operationId: 'submitTreasuryF24',
        description: 'Records that the exported flow was sent to the channel.',
        summary: 'Mark an F24 as submitted',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury F24'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Delegation', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function submit(F24SubmitRequest $request, string $id): JsonResponse
    {
        $delegation = $this->workflow->submit(F24Delegation::query()->findOrFail($id), $request->validated('reference'));

        return $this->successResponse(new F24DelegationResource($delegation), __('treasury_flows.messages.f24_submitted'));
    }

    #[OA\Post(
        path: '/api/v1/treasury/f24/delegations/{id}/quietanza',
        operationId: 'registerTreasuryF24Quietanza',
        description: 'Registers the quietanza (payment date, protocol, bank reference, optional PDF or XML receipt) and posts the journal entries that close the tax liabilities, offset the credits and record the bank outflow.',
        summary: 'Register the F24 quietanza',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(type: 'object'))),
        tags: ['Treasury F24'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Settled delegation', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Not exported or ledger refused', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function quietanza(F24QuietanzaRequest $request, string $id): JsonResponse
    {
        $delegation = $this->workflow->registerQuietanza(F24Delegation::query()->findOrFail($id), $request->safe()->only(['quietanza_date', 'quietanza_protocol', 'quietanza_bank_reference']), $request->file('receipt'), (string) $request->user()?->id);

        return $this->successResponse(new F24DelegationResource($delegation), __('treasury_flows.messages.f24_settled'));
    }

    #[OA\Get(
        path: '/api/v1/treasury/f24/delegations/{id}/quietanza/download',
        operationId: 'downloadTreasuryF24Quietanza',
        description: 'The receipt attached to the quietanza.',
        summary: 'Download the F24 quietanza receipt',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury F24'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'File')]
    )]
    public function downloadQuietanza(string $id): StreamedResponse
    {
        $delegation = F24Delegation::query()->findOrFail($id);
        $path = $this->workflow->receiptPath($delegation);

        if ($path === null) {
            throw ValidationException::withMessages(['quietanza' => __('treasury_flows.f24.no_receipt')]);
        }

        return Storage::disk('local')->download($path, (string) $delegation->quietanza_file_name);
    }

    #[OA\Post(
        path: '/api/v1/treasury/f24/delegations/{id}/reject',
        operationId: 'rejectTreasuryF24',
        description: 'Records that the channel or the bank refused the exported flow.',
        summary: 'Reject an F24 flow',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury F24'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Rejected delegation', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function reject(F24RejectRequest $request, string $id): JsonResponse
    {
        $delegation = $this->workflow->reject(F24Delegation::query()->findOrFail($id), (string) $request->validated('reason'));

        return $this->successResponse(new F24DelegationResource($delegation), __('treasury_flows.messages.f24_rejected'));
    }

    #[OA\Post(
        path: '/api/v1/treasury/f24/delegations/{id}/reopen',
        operationId: 'reopenTreasuryF24',
        description: 'Returns a rejected delegation to the draft state so it can be corrected and exported again.',
        summary: 'Reopen a rejected F24',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury F24'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Draft delegation', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function reopen(string $id): JsonResponse
    {
        return $this->successResponse(new F24DelegationResource($this->workflow->reopen(F24Delegation::query()->findOrFail($id))));
    }

    #[OA\Get(
        path: '/api/v1/treasury/f24/tax-credits',
        operationId: 'listTreasuryF24TaxCredits',
        description: 'Credits available for compensation, by tributo code and reference year.',
        summary: 'List F24 tax credits',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Treasury F24'],
        responses: [new OA\Response(response: 200, description: 'Credits', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function taxCredits(): JsonResponse
    {
        return $this->successResponse($this->credits->list()->map(static fn ($credit): array => [
            'id' => $credit->id,
            'tax_code' => $credit->tax_code,
            'reference_year' => $credit->reference_year,
            'available_amount' => (string) $credit->available_amount,
            'used_amount' => (string) $credit->used_amount,
            'remaining_amount' => $credit->remaining(),
            'origin' => $credit->origin,
        ])->all());
    }

    #[OA\Put(
        path: '/api/v1/treasury/f24/tax-credits',
        operationId: 'upsertTreasuryF24TaxCredit',
        description: 'Creates the credit of a tributo code and year, or replaces its available amount.',
        summary: 'Save an F24 tax credit',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        tags: ['Treasury F24'],
        responses: [new OA\Response(response: 200, description: 'Credit', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function saveCredit(F24TaxCreditRequest $request): JsonResponse
    {
        $credit = $this->credits->upsert($request->validated(), (string) $this->tenantContext->getTenantId());

        return $this->successResponse([
            'id' => $credit->id,
            'tax_code' => $credit->tax_code,
            'reference_year' => $credit->reference_year,
            'available_amount' => (string) $credit->available_amount,
            'used_amount' => (string) $credit->used_amount,
            'remaining_amount' => $credit->remaining(),
            'origin' => $credit->origin,
        ]);
    }
}
