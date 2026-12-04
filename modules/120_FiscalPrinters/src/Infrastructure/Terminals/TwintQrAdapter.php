<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Terminals;

use Modules\FiscalPrinters\Domain\Contracts\PaymentTerminalAdapter;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\TerminalOutcome;
use Modules\FiscalPrinters\Infrastructure\Terminals\Concerns\SimulatesTerminalPayments;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

/**
 * TWINT by QR code: the payment is a signed payload with the exact amount, shown as a QR code at the till. The customer pays with the phone; the
 * confirmation reaches the callback endpoint of the transaction (signed with the webhook secret of the device). Until it arrives a status check
 * leaves the payment waiting. The simulated transport approves it on the next status check.
 */
final readonly class TwintQrAdapter implements PaymentTerminalAdapter
{
    use SimulatesTerminalPayments;

    public function __construct(private TwintQrGenerator $qr) {}

    public function supports(TerminalProvider $provider): bool
    {
        return $provider === TerminalProvider::TwintQr;
    }

    public function initiate(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        $merchant = ($device->payment_terminal_config_json ?? [])['merchant_id'] ?? null;

        if (! $this->isSimulated() && (! is_string($merchant) || $merchant === '')) {
            throw FiscalComplianceException::invalid('fiscal_device_id', 'terminal_not_configured');
        }

        $reference = 'TW-'.strtoupper(substr(str_replace('-', '', (string) $transaction->id), -12));
        $payload = $this->qr->generate(is_string($merchant) && $merchant !== '' ? $merchant : 'SIMULATED', (string) $transaction->amount, $transaction->currency, $reference);

        return new TerminalOutcome(TerminalTransactionStatus::AwaitingCustomer, $reference, qrPayload: $payload, rawRequest: $payload);
    }

    public function poll(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        if ($this->isSimulated()) {
            return $this->simulatedPoll($transaction);
        }

        return new TerminalOutcome(TerminalTransactionStatus::AwaitingCustomer, $transaction->terminal_reference_id, qrPayload: $transaction->qr_payload);
    }

    public function cancel(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        return new TerminalOutcome(TerminalTransactionStatus::Cancelled, $transaction->terminal_reference_id);
    }
}
