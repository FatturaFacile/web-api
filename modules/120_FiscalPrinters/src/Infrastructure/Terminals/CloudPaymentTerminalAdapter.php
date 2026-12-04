<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Terminals;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\RequestException;
use Illuminate\Support\Facades\Http;
use Modules\FiscalPrinters\Domain\Contracts\PaymentTerminalAdapter;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\TerminalOutcome;
use Modules\FiscalPrinters\Infrastructure\Terminals\Concerns\SimulatesTerminalPayments;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

/**
 * The cloud card readers: Stripe Terminal (a card-present payment intent processed on the reader, read back from the intent) and SumUp (a reader
 * checkout, read back from the transaction). The secret key of the provider is a driver setting of the device (`terminal_api_key`) and is encrypted
 * at rest; the reader and merchant identifiers are in the terminal configuration.
 */
final class CloudPaymentTerminalAdapter implements PaymentTerminalAdapter
{
    use SimulatesTerminalPayments;

    public function supports(TerminalProvider $provider): bool
    {
        return $provider->isCloud();
    }

    public function initiate(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        if ($this->isSimulated()) {
            return $this->simulatedInitiate($transaction);
        }

        return $transaction->provider === TerminalProvider::StripeTerminal ? $this->stripeInitiate($transaction, $device) : $this->sumUpInitiate($transaction, $device);
    }

    public function poll(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        if ($this->isSimulated()) {
            return $this->simulatedPoll($transaction);
        }

        return $transaction->provider === TerminalProvider::StripeTerminal ? $this->stripePoll($transaction, $device) : $this->sumUpPoll($transaction, $device);
    }

    public function cancel(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        if ($this->isSimulated()) {
            return $this->simulatedCancel($transaction);
        }

        if ($transaction->provider === TerminalProvider::StripeTerminal) {
            $this->call(fn () => Http::withToken($this->key($device))->asForm()->post($this->base('stripe').'/v1/terminal/readers/'.$this->setting($device, 'reader_id').'/cancel_action')->throw());
        }

        return new TerminalOutcome(TerminalTransactionStatus::Cancelled, $transaction->terminal_reference_id);
    }

    private function stripeInitiate(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        $intent = $this->call(fn () => Http::withToken($this->key($device))->asForm()->post($this->base('stripe').'/v1/payment_intents', [
            'amount' => $this->minorUnits($transaction), 'currency' => strtolower($transaction->currency), 'payment_method_types[]' => 'card_present',
            'capture_method' => 'automatic', 'metadata[transaction_id]' => $transaction->id,
        ])->throw()->json());

        $process = $this->call(fn () => Http::withToken($this->key($device))->asForm()->post($this->base('stripe').'/v1/terminal/readers/'.$this->setting($device, 'reader_id').'/process_payment_intent', [
            'payment_intent' => $intent['id'] ?? '',
        ])->throw()->json());

        return new TerminalOutcome(TerminalTransactionStatus::AwaitingCustomer, (string) ($intent['id'] ?? ''), rawRequest: json_encode(['payment_intent' => $intent['id'] ?? null], JSON_THROW_ON_ERROR), rawResponse: json_encode($process, JSON_THROW_ON_ERROR));
    }

    private function stripePoll(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        $intent = $this->call(fn () => Http::withToken($this->key($device))->get($this->base('stripe').'/v1/payment_intents/'.$transaction->terminal_reference_id, ['expand[]' => 'latest_charge'])->throw()->json());
        $card = $intent['latest_charge']['payment_method_details']['card_present'] ?? [];

        $status = match ($intent['status'] ?? '') {
            'succeeded' => TerminalTransactionStatus::Approved,
            'canceled' => TerminalTransactionStatus::Cancelled,
            'requires_payment_method' => isset($intent['last_payment_error']) ? TerminalTransactionStatus::Declined : TerminalTransactionStatus::AwaitingCustomer,
            default => TerminalTransactionStatus::AwaitingCustomer,
        };

        return new TerminalOutcome(
            status: $status,
            terminalReferenceId: $transaction->terminal_reference_id,
            authorizationCode: isset($card['authorization_code']) ? (string) $card['authorization_code'] : null,
            maskedPan: isset($card['last4']) ? '************'.$card['last4'] : null,
            cardBrand: isset($card['brand']) ? (string) $card['brand'] : null,
            rawResponse: json_encode($intent, JSON_THROW_ON_ERROR),
        );
    }

    private function sumUpInitiate(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        $path = sprintf('/v0.1/merchants/%s/readers/%s/checkout', $this->setting($device, 'merchant_id'), $this->setting($device, 'reader_id'));
        $body = ['total_amount' => ['value' => $this->minorUnits($transaction), 'currency' => strtoupper($transaction->currency), 'minor_unit' => 2], 'description' => (string) $transaction->id];
        $answer = $this->call(fn () => Http::withToken($this->key($device))->acceptJson()->post($this->base('sumup').$path, $body)->throw()->json());

        return new TerminalOutcome(TerminalTransactionStatus::AwaitingCustomer, (string) ($answer['data']['client_transaction_id'] ?? ''), rawRequest: json_encode($body, JSON_THROW_ON_ERROR), rawResponse: json_encode($answer, JSON_THROW_ON_ERROR));
    }

    private function sumUpPoll(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        $path = sprintf('/v2.1/merchants/%s/transactions', $this->setting($device, 'merchant_id'));
        $answer = $this->call(fn () => Http::withToken($this->key($device))->acceptJson()->get($this->base('sumup').$path, ['client_transaction_id' => $transaction->terminal_reference_id])->throw()->json());

        $status = match (strtoupper((string) ($answer['status'] ?? ''))) {
            'SUCCESSFUL' => TerminalTransactionStatus::Approved,
            'FAILED' => TerminalTransactionStatus::Declined,
            'CANCELLED' => TerminalTransactionStatus::Cancelled,
            default => TerminalTransactionStatus::AwaitingCustomer,
        };

        return new TerminalOutcome(
            status: $status,
            terminalReferenceId: $transaction->terminal_reference_id,
            authorizationCode: isset($answer['auth_code']) ? (string) $answer['auth_code'] : null,
            maskedPan: isset($answer['card']['last_4_digits']) ? '************'.$answer['card']['last_4_digits'] : null,
            cardBrand: isset($answer['card']['type']) ? (string) $answer['card']['type'] : null,
            rawResponse: json_encode($answer, JSON_THROW_ON_ERROR),
        );
    }

    private function minorUnits(PaymentTerminalTransaction $transaction): int
    {
        return (int) bcmul(bcadd((string) $transaction->amount, '0', 2), '100', 0);
    }

    private function base(string $provider): string
    {
        return rtrim((string) config('fiscal_printers.terminal_cloud.'.$provider), '/');
    }

    private function key(FiscalPrinterDevice $device): string
    {
        return $device->driverSetting('terminal_api_key') ?? throw FiscalComplianceException::invalid('fiscal_device_id', 'terminal_not_configured');
    }

    private function setting(FiscalPrinterDevice $device, string $key): string
    {
        $value = ($device->payment_terminal_config_json ?? [])[$key] ?? null;

        return is_string($value) && $value !== '' ? $value : throw FiscalComplianceException::invalid('fiscal_device_id', 'terminal_not_configured');
    }

    /**
     * @template T
     *
     * @param  callable(): T  $call
     * @return T
     *
     * @throws FiscalComplianceException
     */
    private function call(callable $call): mixed
    {
        try {
            return $call();
        } catch (ConnectionException|RequestException $e) {
            throw FiscalComplianceException::invalid('fiscal_device_id', 'terminal_unreachable', ['message' => $e->getMessage()]);
        }
    }
}
