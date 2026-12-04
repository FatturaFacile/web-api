<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\FiscalPrinters\Application\Commands\InitiatePaymentTerminalTransactionCommand;
use Modules\FiscalPrinters\Application\Handlers\InitiatePaymentTerminalTransactionHandler;
use Modules\FiscalPrinters\Application\Handlers\PaymentTerminalTransactionHandler;
use Modules\FiscalPrinters\Http\Controllers\Concerns\RespondsWithFiscalRecords;
use Modules\FiscalPrinters\Http\Requests\InitiatePaymentTerminalTransactionRequest;
use Modules\FiscalPrinters\Http\Requests\PaymentTerminalCallbackRequest;
use Modules\FiscalPrinters\Http\Resources\PaymentTerminalTransactionResource;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;
use OpenApi\Attributes as OA;

final class PaymentTerminalController extends Controller
{
    use ApiResponse;
    use RespondsWithFiscalRecords;

    #[OA\Post(
        path: '/api/v1/fiscal-printers/payment-terminal-transactions',
        operationId: 'initiatePaymentTerminalTransaction',
        description: 'Sends the exact amount to the payment terminal configured on the device (ep2, SumUp, Stripe Terminal), or generates the TWINT QR payload (`qr_payload`). The status starts as `Initiated` or `AwaitingCustomer`.',
        summary: 'Initiate a terminal payment',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        responses: [
            new OA\Response(response: 201, description: 'Transaction started', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'No terminal configured or terminal unreachable', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function store(InitiatePaymentTerminalTransactionRequest $request, InitiatePaymentTerminalTransactionHandler $handler): JsonResponse
    {
        $this->authorize('create', PaymentTerminalTransaction::class);
        $data = $request->validated();

        $transaction = $handler->handle(new InitiatePaymentTerminalTransactionCommand(
            (string) $data['fiscal_device_id'],
            (string) $data['amount'],
            $data['currency'] ?? null,
            $data['pos_order_id'] ?? null,
        ));

        return $this->createdResponse(new PaymentTerminalTransactionResource($transaction), $this->message('terminal_started'));
    }

    #[OA\Get(
        path: '/api/v1/fiscal-printers/payment-terminal-transactions/{id}',
        operationId: 'getPaymentTerminalTransaction',
        description: 'The transaction; while it is still open the terminal is asked where the payment stands, and a payment left unfinished past the timeout becomes `Timeout`.',
        summary: 'Status of a terminal payment',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'The transaction', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse'))]
    )]
    public function show(string $id, PaymentTerminalTransactionHandler $handler): JsonResponse
    {
        $this->authorize('view', PaymentTerminalTransaction::query()->findOrFail($id));

        return $this->successResponse(new PaymentTerminalTransactionResource($handler->poll($id)), $this->message('terminal_shown'));
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printers/payment-terminal-transactions/{id}/cancel',
        operationId: 'cancelPaymentTerminalTransaction',
        summary: 'Cancel a terminal payment',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Cancelled', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'The payment is already final', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function cancel(string $id, PaymentTerminalTransactionHandler $handler): JsonResponse
    {
        $this->authorize('update', PaymentTerminalTransaction::query()->findOrFail($id));

        return $this->successResponse(new PaymentTerminalTransactionResource($handler->cancel($id)), $this->message('terminal_cancelled'));
    }

    #[OA\Post(
        path: '/api/v1/fiscal-printer-callbacks/payment-terminal-transactions/{id}',
        operationId: 'receivePaymentTerminalCallback',
        description: 'The result a payment terminal gateway (or TWINT) pushes. There is no session: the body is authenticated by the `X-Signature` header, the hex HMAC-SHA256 of the raw body under the webhook secret of the device.',
        summary: 'Payment terminal callback',
        tags: ['Fiscal Printers'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Applied', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(response: 422, description: 'Invalid signature or status', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function callback(PaymentTerminalCallbackRequest $request, string $id, PaymentTerminalTransactionHandler $handler): JsonResponse
    {
        $transaction = $handler->callback($id, $this->rawBody($request), $request->header('X-Signature'), $request->validated());

        return $this->successResponse(['id' => $transaction->id, 'status' => $transaction->status->value], $this->message('terminal_callback'));
    }

    private function rawBody(Request $request): string
    {
        return $request->getContent();
    }
}
