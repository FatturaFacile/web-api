<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Contracts;

use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\ValueObjects\TerminalOutcome;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

/**
 * Drives one family of payment terminals: ep2 / OPI over the network, the cloud terminals of SumUp and Stripe, or TWINT by QR code.
 */
interface PaymentTerminalAdapter
{
    public function supports(TerminalProvider $provider): bool;

    /**
     * Sends the exact amount to the terminal; the customer pays there.
     */
    public function initiate(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome;

    /**
     * Asks where the payment stands.
     */
    public function poll(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome;

    public function cancel(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome;
}
