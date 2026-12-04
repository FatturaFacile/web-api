<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use Modules\FiscalPrinters\Application\Commands\InitiatePaymentTerminalTransactionCommand;
use Modules\FiscalPrinters\Application\Services\PaymentTerminalService;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

/**
 * Sends the exact amount of a sale to the payment terminal configured on the device (ep2, cloud reader) or generates the TWINT QR code: the cashier
 * never types the amount again. The transaction is recorded first, then handed to the terminal; the till follows it until it is approved or not.
 */
final readonly class InitiatePaymentTerminalTransactionHandler
{
    public function __construct(private PaymentTerminalService $terminals) {}

    /**
     * @throws FiscalComplianceException
     */
    public function handle(InitiatePaymentTerminalTransactionCommand $command): PaymentTerminalTransaction
    {
        $device = FiscalPrinterDevice::query()->findOrFail($command->fiscalDeviceId);
        $provider = TerminalProvider::tryFrom((string) (($device->payment_terminal_config_json ?? [])['provider'] ?? ''));

        if ($provider === null) {
            throw FiscalComplianceException::invalid('fiscal_device_id', 'terminal_not_configured');
        }

        if (bccomp($command->amount, '0', 2) <= 0) {
            throw FiscalComplianceException::invalid('amount', 'terminal_amount_invalid');
        }

        $transaction = PaymentTerminalTransaction::query()->create([
            'pos_order_id' => $command->posOrderId,
            'fiscal_device_id' => $device->id,
            'provider' => $provider,
            'amount' => bcadd($command->amount, '0', 2),
            'currency' => strtoupper($command->currency ?? ($device->country_code === 'CH' ? 'CHF' : 'EUR')),
            'status' => TerminalTransactionStatus::Initiated,
        ]);

        return $this->terminals->initiate($transaction, $device);
    }
}
