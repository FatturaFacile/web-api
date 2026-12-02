<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\TaxPaymentCompliance\Application\Commands\CompilePeriodicF24FromErpModulesCommand;
use Modules\TaxPaymentCompliance\Application\Commands\ExportF24PackageCommand;
use Modules\TaxPaymentCompliance\Application\Commands\ReconcileF24QuietanzaCommand;
use Modules\TaxPaymentCompliance\Application\Commands\SaveOrUpdateF24DelegationCommand;
use Modules\TaxPaymentCompliance\Application\Handlers\CompilePeriodicF24Handler;
use Modules\TaxPaymentCompliance\Application\Handlers\ExportF24PackageHandler;
use Modules\TaxPaymentCompliance\Application\Handlers\GetF24DelegationDetailHandler;
use Modules\TaxPaymentCompliance\Application\Handlers\ListF24DelegationsHandler;
use Modules\TaxPaymentCompliance\Application\Handlers\ReconcileF24QuietanzaHandler;
use Modules\TaxPaymentCompliance\Application\Handlers\SaveOrUpdateF24DelegationHandler;
use Modules\TaxPaymentCompliance\Application\Queries\GetF24DelegationDetailQuery;
use Modules\TaxPaymentCompliance\Application\Queries\ListF24DelegationsQuery;
use Modules\TaxPaymentCompliance\Application\Services\F24DelegationService;
use Modules\TaxPaymentCompliance\Application\Services\F24ExportService;
use Modules\TaxPaymentCompliance\Http\Controllers\Concerns\InteractsWithTaxPayments;
use Modules\TaxPaymentCompliance\Http\Requests\CompileF24Request;
use Modules\TaxPaymentCompliance\Http\Requests\ListFilterRequest;
use Modules\TaxPaymentCompliance\Http\Requests\ReconcileQuietanzaRequest;
use Modules\TaxPaymentCompliance\Http\Requests\SaveF24DelegationRequest;
use Modules\TaxPaymentCompliance\Http\Resources\F24DelegationResource;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Modello F24 delegations: list, manual editing, compilation from the ERP, validation, export package (PDF + CBI / Entratel flow) and quietanza.
 */
final class F24DelegationController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxPayments;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/tax-payments/f24', operationId: 'taxPaymentsF24Index', summary: 'F24 delegations', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'F24 delegations')])]
    public function index(ListFilterRequest $request, ListF24DelegationsHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', ItalianF24TaxDelegation::class);

        return $this->paged($handler->handle(new ListF24DelegationsQuery($request->validated(), $this->perPage())), F24DelegationResource::class);
    }

    #[OA\Post(path: '/api/v1/tax-payments/f24', operationId: 'taxPaymentsF24Store', summary: 'Create an F24 delegation', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 201, description: 'F24 delegation')])]
    public function store(SaveF24DelegationRequest $request, SaveOrUpdateF24DelegationHandler $handler): JsonResponse
    {
        Gate::authorize('create', ItalianF24TaxDelegation::class);

        return $this->createdResponse(new F24DelegationResource($handler->handle(new SaveOrUpdateF24DelegationCommand($request->validated(), null, $this->userId()))), $this->message('f24_saved'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/f24/compile', operationId: 'taxPaymentsF24Compile', summary: 'Compile the periodic F24 from the VAT, withholding and payroll modules', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 201, description: 'Compiled F24 delegation with the warnings')])]
    public function compile(CompileF24Request $request, CompilePeriodicF24Handler $handler): JsonResponse
    {
        Gate::authorize('create', ItalianF24TaxDelegation::class);
        $data = $request->validated();

        $result = $handler->handle(new CompilePeriodicF24FromErpModulesCommand(
            year: (int) $data['year'],
            periodType: (string) $data['period_type'],
            period: (int) $data['period'],
            sources: array_values($data['sources']),
            applyCredits: (bool) ($data['apply_credits'] ?? false),
            paymentDueDate: $data['payment_due_date'] ?? null,
            modelType: $data['model_type'] ?? null,
            bankAccountId: $data['bank_account_id'] ?? null,
            userId: $this->userId(),
            locale: $this->locale(),
        ));

        return $this->createdResponse(['f24' => new F24DelegationResource($result['f24']), 'warnings' => $result['warnings']], $this->message('f24_compiled'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/f24/{id}', operationId: 'taxPaymentsF24Show', summary: 'An F24 delegation with its validation issues', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'F24 delegation')])]
    public function show(string $id, GetF24DelegationDetailHandler $handler): JsonResponse
    {
        $detail = $handler->handle(new GetF24DelegationDetailQuery($id));
        Gate::authorize('view', $detail['f24']);

        return $this->successResponse(['f24' => new F24DelegationResource($detail['f24']), 'issues' => $detail['issues']], $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/tax-payments/f24/{id}', operationId: 'taxPaymentsF24Update', summary: 'Change an F24 delegation', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'F24 delegation')])]
    public function update(SaveF24DelegationRequest $request, string $id, F24DelegationService $service, SaveOrUpdateF24DelegationHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new F24DelegationResource($handler->handle(new SaveOrUpdateF24DelegationCommand($request->validated(), $id, $this->userId()))), $this->message('f24_saved'));
    }

    #[OA\Delete(path: '/api/v1/tax-payments/f24/{id}', operationId: 'taxPaymentsF24Destroy', summary: 'Delete a draft F24 delegation and release its credits', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, F24DelegationService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('f24_deleted'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/f24/{id}/validate', operationId: 'taxPaymentsF24Validate', summary: 'Check an F24 delegation against the catalogue rules and the offset checks', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Validation outcome')])]
    public function validateDelegation(string $id, F24DelegationService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $result = $service->validate($id);

        return $this->successResponse(['f24' => new F24DelegationResource($result['f24']), 'issues' => $result['issues'], 'valid' => $result['issues'] === []], $this->message('f24_validated'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/f24/{id}/export', operationId: 'taxPaymentsF24Export', summary: 'Generate the ministerial PDF and the CBI or Entratel flow', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Exported F24 delegation')])]
    public function export(string $id, F24DelegationService $service, ExportF24PackageHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new F24DelegationResource($handler->handle(new ExportF24PackageCommand($id, $this->locale()))), $this->message('f24_exported'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/f24/{id}/download/{kind}', operationId: 'taxPaymentsF24Download', summary: 'Download the PDF, the telematic flow or the quietanza of an F24', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function download(string $id, string $kind, F24DelegationService $service, F24ExportService $exports): Response
    {
        Gate::authorize('view', $service->find($id));

        return $this->fileResponse($exports->download($id, in_array($kind, ['pdf', 'quietanza'], true) ? $kind : 'telematic'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/f24/{id}/quietanza', operationId: 'taxPaymentsF24Quietanza', summary: 'Register the quietanza and post the bank settlement', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Reconciled F24 delegation')])]
    public function reconcile(ReconcileQuietanzaRequest $request, string $id, F24DelegationService $service, ReconcileF24QuietanzaHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();

        $f24 = $handler->handle(new ReconcileF24QuietanzaCommand(
            f24Id: $id,
            protocolNumber: $data['protocol_number'] ?? null,
            paidOn: $data['paid_on'] ?? null,
            receipt: $request->file('receipt'),
            locale: $this->locale(),
        ));

        return $this->successResponse(new F24DelegationResource($f24), $this->message('f24_reconciled'));
    }
}
