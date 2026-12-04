<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\FiscalPrinters\Application\Services\PaymentTerminalService;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\TerminalOutcome;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

/**
 * Status polling, cancelling and the signed callback of a terminal payment.
 */
final readonly class PaymentTerminalTransactionHandler
{
    public function __construct(private PaymentTerminalService $terminals, private TenantContext $tenants) {}

    /**
     * The transaction, brought up to date with the terminal when it is still open.
     */
    public function poll(string $transactionId): PaymentTerminalTransaction
    {
        $transaction = PaymentTerminalTransaction::query()->findOrFail($transactionId);

        return $this->terminals->refresh($transaction, FiscalPrinterDevice::query()->findOrFail($transaction->fiscal_device_id));
    }

    /**
     * @throws FiscalComplianceException
     */
    public function cancel(string $transactionId): PaymentTerminalTransaction
    {
        $transaction = PaymentTerminalTransaction::query()->findOrFail($transactionId);

        return $this->terminals->cancel($transaction, FiscalPrinterDevice::query()->findOrFail($transaction->fiscal_device_id));
    }

    /**
     * The terminal (or its gateway) pushes the result. The body is authenticated with the HMAC-SHA256 of the raw body under the webhook secret of the
     * device, so the endpoint needs no session; no tenant is active, the transaction is found without the tenant scope and the signature decides.
     *
     * @param  array<string, mixed>  $payload
     *
     * @throws FiscalComplianceException
     */
    public function callback(string $transactionId, string $rawBody, ?string $signature, array $payload): PaymentTerminalTransaction
    {
        $transaction = PaymentTerminalTransaction::withoutGlobalScopes()->findOrFail($transactionId);
        $device = FiscalPrinterDevice::withoutGlobalScopes()->findOrFail($transaction->fiscal_device_id);
        $secret = $device->driverSetting('webhook_secret');

        if ($secret === null || $signature === null || ! hash_equals(hash_hmac('sha256', $rawBody, $secret), $signature)) {
            throw FiscalComplianceException::invalid('signature', 'callback_signature_invalid');
        }

        $status = TerminalTransactionStatus::tryFrom((string) ($payload['status'] ?? ''));

        if ($status === null) {
            throw FiscalComplianceException::invalid('status', 'callback_status_invalid');
        }

        $outcome = new TerminalOutcome(
            status: $status,
            terminalReferenceId: isset($payload['terminal_reference_id']) ? (string) $payload['terminal_reference_id'] : null,
            authorizationCode: isset($payload['authorization_code']) ? (string) $payload['authorization_code'] : null,
            maskedPan: isset($payload['masked_pan']) ? $this->maskedPan((string) $payload['masked_pan']) : null,
            cardBrand: isset($payload['card_brand']) ? (string) $payload['card_brand'] : null,
            rawResponse: mb_substr($rawBody, 0, 4000),
        );

        // The write runs in the company of the transaction, so that the audit trail of the change names it.
        return $this->tenants->runWithTenant(Tenant::query()->findOrFail($transaction->tenant_id), fn (): PaymentTerminalTransaction => $this->terminals->apply($transaction, $outcome));
    }

    /**
     * Whatever the gateway sends, only the last four digits are kept.
     */
    private function maskedPan(string $pan): string
    {
        $digits = preg_replace('/\D/', '', $pan) ?? '';

        return str_repeat('*', max(0, strlen($digits) - 4)).substr($digits, -4);
    }
}
