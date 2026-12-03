<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\InternationalTaxEngine\Application\Commands\CalculateProRataRateSplitCommand;
use Modules\InternationalTaxEngine\Application\Commands\CalculateProRataRateSplitHandler;
use Modules\InternationalTaxEngine\Application\Commands\DetermineLineTaxTreatmentCommand;
use Modules\InternationalTaxEngine\Application\Commands\DetermineLineTaxTreatmentHandler;
use Modules\InternationalTaxEngine\Application\Commands\RecordCrossBorderTransactionCommand;
use Modules\InternationalTaxEngine\Application\Commands\RecordCrossBorderTransactionHandler;
use Modules\InternationalTaxEngine\Application\Queries\GetTaxDeterminationRulesHandler;
use Modules\InternationalTaxEngine\Application\Queries\GetTaxDeterminationRulesQuery;
use Modules\InternationalTaxEngine\Domain\Enums\AllocationMethod;
use Modules\InternationalTaxEngine\Http\Controllers\Concerns\InteractsWithTaxEngine;
use Modules\InternationalTaxEngine\Http\Requests\DetermineTaxRequest;
use Modules\InternationalTaxEngine\Http\Requests\ProRataSplitRequest;
use Modules\InternationalTaxEngine\Http\Requests\RecordTransactionRequest;
use Modules\InternationalTaxEngine\Models\CrossBorderTransaction;
use Modules\InternationalTaxEngine\Models\TaxDeterminationRule;
use OpenApi\Attributes as OA;

/**
 * The decision matrix: the ordered rules, the determination of a line (with its decision trace), the pro rata split preview and the recording of posted
 * cross-border lines.
 */
final class TaxDeterminationController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxEngine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/tax-engine/rules', operationId: 'taxEngineRules', summary: 'The prioritised tax determination decision matrix', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function rules(GetTaxDeterminationRulesHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TaxDeterminationRule::class);

        return $this->successResponse($handler->handle(new GetTaxDeterminationRulesQuery($this->locale())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/tax-engine/determine', operationId: 'taxEngineDetermine', summary: 'Determine the VAT treatment of a document line (matched rule, trace, code, Natura / ESTV cipher, wording, line items)', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Treatment')])]
    public function determine(DetermineTaxRequest $request, DetermineLineTaxTreatmentHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TaxDeterminationRule::class);

        return $this->successResponse($handler->handle(new DetermineLineTaxTreatmentCommand($request->toInput($this->locale()))), $this->message('determined'));
    }

    #[OA\Post(path: '/api/v1/tax-engine/pro-rata', operationId: 'taxEngineProRata', summary: 'Preview the pro rata temporis split of an amount across the rate changes of a VAT code', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Split')])]
    public function proRata(ProRataSplitRequest $request, CalculateProRataRateSplitHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TaxDeterminationRule::class);

        $command = new CalculateProRataRateSplitCommand(
            vatCode: (string) $request->input('vat_code'),
            periodStart: CarbonImmutable::createFromFormat('Y-m-d', (string) $request->input('service_period_start_date'))->startOfDay(),
            periodEnd: CarbonImmutable::createFromFormat('Y-m-d', (string) $request->input('service_period_end_date'))->startOfDay(),
            netAmount: number_format((float) $request->input('net_amount'), 2, '.', ''),
            currency: strtoupper((string) $request->input('currency')),
            method: $request->input('allocation_method') ? AllocationMethod::from((string) $request->input('allocation_method')) : AllocationMethod::DayCount,
            locale: $this->locale(),
        );

        return $this->successResponse($handler->handle($command), $this->message('split_calculated'));
    }

    #[OA\Post(path: '/api/v1/tax-engine/transactions', operationId: 'taxEngineRecordTransaction', summary: 'Record a posted cross-border line in the threshold and OSS / IOSS ledger', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 201, description: 'Recorded')])]
    public function record(RecordTransactionRequest $request, RecordCrossBorderTransactionHandler $handler): JsonResponse
    {
        Gate::authorize('create', CrossBorderTransaction::class);

        $command = new RecordCrossBorderTransactionCommand(
            input: $request->toInput($this->locale()),
            documentNumber: (string) $request->input('document_number'),
            documentType: (string) ($request->input('document_type') ?: 'invoice'),
            invoiceId: $request->input('invoice_id') ?: null,
            actorUserId: $this->userId(),
        );

        return $this->successResponse($handler->handle($command), $this->message('transaction_recorded'), 201);
    }
}
