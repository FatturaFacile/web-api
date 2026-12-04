<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Terminals\Concerns;

use Illuminate\Support\Str;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;
use Modules\FiscalPrinters\Domain\ValueObjects\TerminalOutcome;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

/**
 * The simulated terminal (local development and CI): the payment waits for the customer when it is sent and is approved on the next status check.
 * An amount whose cents are `.13` is declined, so that the declined path of a till can be tried without a terminal.
 */
trait SimulatesTerminalPayments
{
    public const string DeclinedCents = '13';

    protected function isSimulated(): bool
    {
        return (string) config('fiscal_printers.terminal_transport') !== 'network';
    }

    protected function simulatedInitiate(PaymentTerminalTransaction $transaction): TerminalOutcome
    {
        return new TerminalOutcome(
            status: TerminalTransactionStatus::AwaitingCustomer,
            terminalReferenceId: 'SIM-'.strtoupper(Str::random(12)),
            rawRequest: json_encode(['simulated' => true, 'amount' => (string) $transaction->amount, 'currency' => $transaction->currency], JSON_THROW_ON_ERROR),
            rawResponse: json_encode(['simulated' => true, 'result' => 'pending'], JSON_THROW_ON_ERROR),
        );
    }

    protected function simulatedPoll(PaymentTerminalTransaction $transaction): TerminalOutcome
    {
        $declined = str_ends_with(bcadd((string) $transaction->amount, '0', 2), '.'.self::DeclinedCents);

        if ($declined) {
            return new TerminalOutcome(TerminalTransactionStatus::Declined, $transaction->terminal_reference_id, rawResponse: json_encode(['simulated' => true, 'result' => 'declined'], JSON_THROW_ON_ERROR));
        }

        return new TerminalOutcome(
            status: TerminalTransactionStatus::Approved,
            terminalReferenceId: $transaction->terminal_reference_id,
            authorizationCode: strtoupper(Str::random(6)),
            maskedPan: $transaction->provider === TerminalProvider::TwintQr ? null : '************4242',
            cardBrand: match ($transaction->provider) {
                TerminalProvider::TwintQr => 'TWINT',
                TerminalProvider::PostFinance => 'PostFinance Card',
                default => 'VISA',
            },
            rawResponse: json_encode(['simulated' => true, 'result' => 'approved'], JSON_THROW_ON_ERROR),
        );
    }

    protected function simulatedCancel(PaymentTerminalTransaction $transaction): TerminalOutcome
    {
        return new TerminalOutcome(TerminalTransactionStatus::Cancelled, $transaction->terminal_reference_id, rawResponse: json_encode(['simulated' => true, 'result' => 'cancelled'], JSON_THROW_ON_ERROR));
    }
}
