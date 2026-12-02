<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\TaxPaymentCompliance\Application\Commands\GenerateOrSyncSwissTaxScheduleCommand;
use Modules\TaxPaymentCompliance\Application\Commands\GenerateSwissTaxPain001Command;
use Modules\TaxPaymentCompliance\Application\Commands\RecordSwissTaxInstallmentPaymentCommand;
use Modules\TaxPaymentCompliance\Application\Handlers\GenerateOrSyncSwissTaxScheduleHandler;
use Modules\TaxPaymentCompliance\Application\Handlers\GenerateSwissTaxPain001Handler;
use Modules\TaxPaymentCompliance\Application\Handlers\GetSwissTaxScheduleDetailHandler;
use Modules\TaxPaymentCompliance\Application\Handlers\ListSwissTaxSchedulesHandler;
use Modules\TaxPaymentCompliance\Application\Handlers\RecordSwissTaxInstallmentPaymentHandler;
use Modules\TaxPaymentCompliance\Application\Queries\GetSwissTaxScheduleDetailQuery;
use Modules\TaxPaymentCompliance\Application\Queries\ListSwissTaxSchedulesQuery;
use Modules\TaxPaymentCompliance\Application\Services\SwissPain001Service;
use Modules\TaxPaymentCompliance\Application\Services\SwissTaxScheduleService;
use Modules\TaxPaymentCompliance\Application\Strategies\TaxPaymentStrategyResolver;
use Modules\TaxPaymentCompliance\Http\Controllers\Concerns\InteractsWithTaxPayments;
use Modules\TaxPaymentCompliance\Http\Requests\AttachQrBillRequest;
use Modules\TaxPaymentCompliance\Http\Requests\GeneratePain001Request;
use Modules\TaxPaymentCompliance\Http\Requests\ListFilterRequest;
use Modules\TaxPaymentCompliance\Http\Requests\SwissInstallmentPaymentRequest;
use Modules\TaxPaymentCompliance\Http\Requests\SwissLateCostRequest;
use Modules\TaxPaymentCompliance\Http\Requests\SyncSwissScheduleRequest;
use Modules\TaxPaymentCompliance\Http\Resources\Pain001ExportResource;
use Modules\TaxPaymentCompliance\Http\Resources\SwissScheduleResource;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallmentSchedule;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Swiss tax installments: IFD, cantonal and municipal tax, ESTV VAT and Verrechnungssteuer 35% with the paid-versus-provisional comparison, the QR-bill of
 * the tax authority and the ISO 20022 pain.001 payment order.
 */
final class SwissTaxController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxPayments;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/tax-payments/swiss/schedules', operationId: 'taxPaymentsSwissIndex', summary: 'Swiss installment schedules', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Schedules')])]
    public function index(ListFilterRequest $request, ListSwissTaxSchedulesHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', SwissTaxInstallmentSchedule::class);

        return $this->paged($handler->handle(new ListSwissTaxSchedulesQuery($request->validated(), $this->perPage())), SwissScheduleResource::class);
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/schedules/sync', operationId: 'taxPaymentsSwissSync', summary: 'Build or update the installment plan of an authority and tax year', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function sync(SyncSwissScheduleRequest $request, GenerateOrSyncSwissTaxScheduleHandler $handler): JsonResponse
    {
        Gate::authorize('create', SwissTaxInstallmentSchedule::class);

        return $this->successResponse(new SwissScheduleResource($handler->handle(new GenerateOrSyncSwissTaxScheduleCommand($request->validated(), $this->userId()))), $this->message('schedule_synced'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/swiss/schedules/{id}', operationId: 'taxPaymentsSwissShow', summary: 'A schedule with the profit comparison, installments and interest', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function show(string $id, GetSwissTaxScheduleDetailHandler $handler, TaxPaymentStrategyResolver $strategies): JsonResponse
    {
        $schedule = $handler->handle(new GetSwissTaxScheduleDetailQuery($id));
        Gate::authorize('view', $schedule);

        return $this->successResponse([
            'schedule' => new SwissScheduleResource($schedule),
            'issues' => $strategies->for('CH')->checkCompliance(['schedule_id' => $id]),
        ], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/schedules/{id}/payments', operationId: 'taxPaymentsSwissPayment', summary: 'Record a payment of an installment', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function pay(SwissInstallmentPaymentRequest $request, string $id, SwissTaxScheduleService $service, RecordSwissTaxInstallmentPaymentHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new SwissScheduleResource($handler->handle(new RecordSwissTaxInstallmentPaymentCommand($id, $request->validated()))), $this->message('installment_paid'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/schedules/{id}/installments/{installmentId}/qr-bill', operationId: 'taxPaymentsSwissQrBill', summary: 'Read the QR-bill of the tax authority invoice and link it to an installment', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function qrBill(AttachQrBillRequest $request, string $id, string $installmentId, SwissTaxScheduleService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $service->attachQrBill($id, $installmentId, (string) $request->validated('qr_payload'));

        return $this->successResponse(new SwissScheduleResource($service->find($id)), $this->message('qr_parsed'));
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/schedules/{id}/pain001', operationId: 'taxPaymentsSwissPain001', summary: 'Generate the ISO 20022 pain.001 payment order of the installments with a QR-bill', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 201, description: 'Payment order')])]
    public function pain001(GeneratePain001Request $request, string $id, SwissTaxScheduleService $service, GenerateSwissTaxPain001Handler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();

        $export = $handler->handle(new GenerateSwissTaxPain001Command(
            scheduleId: $id,
            version: (string) ($data['version'] ?? '09'),
            installmentIds: $data['installment_ids'] ?? null,
            executionDate: $data['execution_date'] ?? null,
            userId: $this->userId(),
            locale: $this->locale(),
        ));

        return $this->createdResponse(new Pain001ExportResource($export), $this->message('pain001_generated'));
    }

    #[OA\Get(path: '/api/v1/tax-payments/swiss/pain001/{exportId}/download', operationId: 'taxPaymentsSwissPain001Download', summary: 'Download a generated pain.001 XML', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'XML')])]
    public function download(string $exportId, SwissPain001Service $service): Response
    {
        $export = $service->find($exportId);
        Gate::authorize('view', $export);

        return $this->fileResponse(['content' => (string) $export->xml_content, 'file_name' => $export->message_id.'.xml', 'mime' => 'application/xml']);
    }

    #[OA\Post(path: '/api/v1/tax-payments/swiss/late-payment-cost', operationId: 'taxPaymentsSwissLateCost', summary: 'Default interest of a late payment of a Swiss tax installment', security: self::SECURITY, tags: ['Tax payments'], responses: [new OA\Response(response: 200, description: 'Interest')])]
    public function lateCost(SwissLateCostRequest $request, TaxPaymentStrategyResolver $strategies): JsonResponse
    {
        Gate::authorize('viewAny', SwissTaxInstallmentSchedule::class);

        return $this->successResponse($strategies->for('CH')->latePaymentCost($request->validated()), $this->message('loaded'));
    }
}
