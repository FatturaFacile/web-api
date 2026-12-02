<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\PagoPaEbillHub\Application\Commands\PublishPagoPaDebtPositionsBatchCommand;
use Modules\PagoPaEbillHub\Application\Commands\PublishPagoPaDebtPositionsBatchHandler;
use Modules\PagoPaEbillHub\Application\Services\AppIoNoticeNotifier;
use Modules\PagoPaEbillHub\Application\Services\DebtPositionService;
use Modules\PagoPaEbillHub\Application\Services\PagoPaNoticePdfGenerator;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Http\Controllers\Concerns\InteractsWithHub;
use Modules\PagoPaEbillHub\Http\Requests\PublishBatchRequest;
use Modules\PagoPaEbillHub\Http\Requests\StoreDebtPositionRequest;
use Modules\PagoPaEbillHub\Http\Resources\DebtPositionResource;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * GPD / ACA debt positions: creation, batch publication to the national node, notice PDF, App IO notification, cancellation and CSV export.
 */
final class DebtPositionController extends Controller
{
    use ApiResponse;
    use InteractsWithHub;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fiscal/pagopa/debt-positions', operationId: 'pagopaDebtPositionsIndex', summary: 'Debt positions (filter by config_id, payment_status, gpd_sync_status, customer_id, invoice_id, search, from, to)', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Debt positions')])]
    public function index(DebtPositionService $service): JsonResponse
    {
        Gate::authorize('viewAny', PagoPaDebtPosition::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), DebtPositionResource::class);
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/debt-positions', operationId: 'pagopaDebtPositionsStore', summary: 'Open a draft debt position (single payment or installment plan)', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 201, description: 'Debt position')])]
    public function store(StoreDebtPositionRequest $request, DebtPositionService $service): JsonResponse
    {
        Gate::authorize('create', PagoPaDebtPosition::class);

        return $this->createdResponse(new DebtPositionResource($service->create($request->validated(), $this->userId())), $this->message('position_created'));
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/debt-positions/publish-batch', operationId: 'pagopaDebtPositionsPublishBatch', summary: 'Publish a batch of debt positions to the national node', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Batch result')])]
    public function publishBatch(PublishBatchRequest $request, PublishPagoPaDebtPositionsBatchHandler $handler): JsonResponse
    {
        Gate::authorize('create', PagoPaDebtPosition::class);
        $data = $request->validated();

        $result = $handler->handle(new PublishPagoPaDebtPositionsBatchCommand(
            (string) $data['config_id'],
            array_values((array) ($data['ids'] ?? [])),
            array_values((array) ($data['invoice_ids'] ?? [])),
            (bool) ($data['notify_app_io'] ?? false),
            $this->userId(),
        ));

        return $this->successResponse([
            'published' => $result['published'],
            'failed' => $result['failed'],
            'app_io_failed' => $result['app_io_failed'],
            'items' => DebtPositionResource::collection($result['items']),
        ], $this->message('batch_published'));
    }

    #[OA\Get(path: '/api/v1/fiscal/pagopa/debt-positions/export', operationId: 'pagopaDebtPositionsExport', summary: 'CSV export of the debt positions (same filters as the list)', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'CSV')])]
    public function export(DebtPositionService $service): StreamedResponse
    {
        Gate::authorize('viewAny', PagoPaDebtPosition::class);
        $query = $service->filtered($this->filters())->orderBy('due_date');

        return response()->streamDownload(static function () use ($query): void {
            $out = fopen('php://output', 'w');
            fputcsv($out, ['iuv', 'notice_number', 'debtor_full_name', 'debtor_fiscal_code', 'amount_cents', 'paid_amount_cents', 'currency', 'due_date', 'gpd_sync_status', 'payment_status', 'invoice_id'], ',', '"', '\\');

            foreach ($query->cursor() as $position) {
                /** @var PagoPaDebtPosition $position */
                fputcsv($out, [
                    $position->iuv, $position->notice_number, $position->debtor_full_name, $position->debtor_fiscal_code, $position->amount_cents, $position->paid_amount_cents,
                    $position->currency, $position->due_date->toDateString(), $position->gpd_sync_status->value, $position->payment_status->value, $position->invoice_id,
                ], ',', '"', '\\');
            }

            fclose($out);
        }, 'pagopa-debt-positions.csv', ['Content-Type' => 'text/csv; charset=UTF-8']);
    }

    #[OA\Get(path: '/api/v1/fiscal/pagopa/debt-positions/by-invoice/{invoiceId}', operationId: 'pagopaDebtPositionsByInvoice', summary: 'The active debt position of an invoice (404 when none)', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Debt position'), new OA\Response(response: 404, description: 'None')])]
    public function byInvoice(string $invoiceId, DebtPositionService $service): JsonResponse
    {
        Gate::authorize('viewAny', PagoPaDebtPosition::class);
        $position = $service->findByInvoice($invoiceId) ?? throw HubException::because('position_not_found', [], 404);

        return $this->successResponse(new DebtPositionResource($position), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/fiscal/pagopa/debt-positions/{id}', operationId: 'pagopaDebtPositionsShow', summary: 'A debt position with its installments', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Debt position')])]
    public function show(string $id, DebtPositionService $service): JsonResponse
    {
        $position = $service->find($id);
        Gate::authorize('view', $position);

        return $this->successResponse(new DebtPositionResource($position), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/debt-positions/{id}/cancel', operationId: 'pagopaDebtPositionsCancel', summary: 'Withdraw an unpaid debt position', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Debt position')])]
    public function cancel(string $id, DebtPositionService $service): JsonResponse
    {
        $position = $service->find($id);
        Gate::authorize('update', $position);

        return $this->successResponse(new DebtPositionResource($service->cancel($position)->load(['installments', 'config'])), $this->message('position_cancelled'));
    }

    #[OA\Post(path: '/api/v1/fiscal/pagopa/debt-positions/{id}/notify-app-io', operationId: 'pagopaDebtPositionsNotifyAppIo', summary: 'Send the payment notice to the debtor in App IO', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Debt position')])]
    public function notifyAppIo(string $id, DebtPositionService $service, AppIoNoticeNotifier $notifier): JsonResponse
    {
        $position = $service->find($id);
        Gate::authorize('update', $position);

        return $this->successResponse(new DebtPositionResource($notifier->notify($position->config, $position)->load(['installments', 'config'])), $this->message('app_io_notified'));
    }

    #[OA\Get(path: '/api/v1/fiscal/pagopa/debt-positions/{id}/notice', operationId: 'pagopaDebtPositionsNotice', summary: 'The payment notice PDF (QR code, barcode, CBILL, installment stubs)', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function notice(string $id, DebtPositionService $service, PagoPaNoticePdfGenerator $notices): Response
    {
        $position = $service->find($id);
        Gate::authorize('view', $position);

        return response($notices->bytes($position), 200, [
            'Content-Type' => 'application/pdf',
            'Content-Disposition' => 'inline; filename="pagopa-notice-'.$position->notice_number.'.pdf"',
        ]);
    }
}
