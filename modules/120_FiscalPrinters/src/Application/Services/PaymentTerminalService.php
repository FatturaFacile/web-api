<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use Modules\FiscalPrinters\Domain\Contracts\PaymentTerminalAdapter;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\TerminalOutcome;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

/**
 * Runs the life of a terminal payment: picks the adapter of the provider, applies what the terminal reports to the transaction (a final status is
 * never overwritten) and gives up on a payment the customer left unfinished.
 */
final readonly class PaymentTerminalService
{
    /**
     * @param  iterable<PaymentTerminalAdapter>  $adapters
     */
    public function __construct(private iterable $adapters) {}

    /**
     * @throws FiscalComplianceException
     */
    public function adapterFor(TerminalProvider $provider): PaymentTerminalAdapter
    {
        foreach ($this->adapters as $adapter) {
            if ($adapter->supports($provider)) {
                return $adapter;
            }
        }

        throw FiscalComplianceException::invalid('provider', 'terminal_provider_unsupported', ['provider' => $provider->value]);
    }

    public function initiate(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): PaymentTerminalTransaction
    {
        try {
            $outcome = $this->adapterFor($transaction->provider)->initiate($transaction, $device);
        } catch (FiscalComplianceException $e) {
            $this->apply($transaction, new TerminalOutcome(TerminalTransactionStatus::Error, rawResponse: mb_substr(implode(' ', array_merge(...array_values($e->errors()))), 0, 2000)));

            throw $e;
        }

        return $this->apply($transaction, $outcome);
    }

    /**
     * Brings a payment that is still open up to date; a payment that waited longer than the timeout is marked as timed out (and cancelled on the
     * terminal, best effort).
     */
    public function refresh(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): PaymentTerminalTransaction
    {
        if ($transaction->status->isFinal()) {
            return $transaction;
        }

        $outcome = $this->adapterFor($transaction->provider)->poll($transaction, $device);

        if (! $outcome->status->isFinal() && $transaction->created_at !== null && $transaction->created_at->diffInSeconds(now(), true) > (int) config('fiscal_printers.terminal_timeout_seconds')) {
            $this->tryCancel($transaction, $device);
            $outcome = new TerminalOutcome(TerminalTransactionStatus::Timeout, $transaction->terminal_reference_id, rawResponse: $outcome->rawResponse);
        }

        return $this->apply($transaction, $outcome);
    }

    public function cancel(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): PaymentTerminalTransaction
    {
        if ($transaction->status->isFinal()) {
            throw FiscalComplianceException::invalid('transaction', 'terminal_transaction_final');
        }

        return $this->apply($transaction, $this->adapterFor($transaction->provider)->cancel($transaction, $device));
    }

    public function apply(PaymentTerminalTransaction $transaction, TerminalOutcome $outcome): PaymentTerminalTransaction
    {
        if ($transaction->status->isFinal()) {
            return $transaction;
        }

        $transaction->forceFill(array_filter([
            'status' => $outcome->status,
            'terminal_reference_id' => $outcome->terminalReferenceId ?? $transaction->terminal_reference_id,
            'authorization_code' => $outcome->authorizationCode,
            'masked_pan' => $outcome->maskedPan,
            'card_brand' => $outcome->cardBrand,
            'qr_payload' => $outcome->qrPayload,
            'raw_request' => $outcome->rawRequest,
            'raw_response' => $outcome->rawResponse,
            'completed_at' => $outcome->status->isFinal() ? now() : null,
        ], static fn (mixed $value): bool => $value !== null))->save();

        return $transaction;
    }

    private function tryCancel(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): void
    {
        try {
            $this->adapterFor($transaction->provider)->cancel($transaction, $device);
        } catch (FiscalComplianceException) {
            // The terminal is unreachable or already done with it: the payment is marked as timed out all the same.
        }
    }
}
