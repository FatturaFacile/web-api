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
use SimpleXMLElement;

/**
 * Terminals of the Swiss ep2 family (Worldline, SIX, PostFinance) and Nexi, driven over the network with OPI style `CardServiceRequest` messages: the
 * payment request carries the exact amount, so the cashier never types it; the terminal answers `Pending` at once and the result is read with a
 * status request (or pushed to the callback endpoint by the ECR gateway).
 */
final class Ep2PaymentTerminalAdapter implements PaymentTerminalAdapter
{
    use SimulatesTerminalPayments;

    public function supports(TerminalProvider $provider): bool
    {
        return $provider->isEp2();
    }

    public function initiate(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        if ($this->isSimulated()) {
            return $this->simulatedInitiate($transaction);
        }

        $reference = 'EP2-'.strtoupper(substr(str_replace('-', '', (string) $transaction->id), -12));
        $request = $this->request('CardPayment', $transaction, $device, sprintf('<TotalAmount Currency="%s">%s</TotalAmount>', $transaction->currency, bcadd((string) $transaction->amount, '0', 2)));

        return $this->read($this->exchange($device, $request), $request, $reference);
    }

    public function poll(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        if ($this->isSimulated()) {
            return $this->simulatedPoll($transaction);
        }

        $request = $this->request('GetStatus', $transaction, $device, '');

        return $this->read($this->exchange($device, $request), $request, (string) $transaction->terminal_reference_id);
    }

    public function cancel(PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device): TerminalOutcome
    {
        if ($this->isSimulated()) {
            return $this->simulatedCancel($transaction);
        }

        $request = $this->request('AbortRequest', $transaction, $device, '');
        $answer = $this->read($this->exchange($device, $request), $request, (string) $transaction->terminal_reference_id);

        return new TerminalOutcome(TerminalTransactionStatus::Cancelled, $answer->terminalReferenceId, rawRequest: $answer->rawRequest, rawResponse: $answer->rawResponse);
    }

    private function request(string $type, PaymentTerminalTransaction $transaction, FiscalPrinterDevice $device, string $body): string
    {
        $config = $device->payment_terminal_config_json ?? [];

        return sprintf(
            '<?xml version="1.0" encoding="UTF-8"?><CardServiceRequest xmlns="http://www.nrf-arts.org/IXRetail/namespace" RequestType="%s" WorkstationID="%s" RequestID="%s"><POSdata><POSTimeStamp>%s</POSTimeStamp><TransactionNumber>%s</TransactionNumber></POSdata>%s</CardServiceRequest>',
            $type,
            htmlspecialchars((string) ($config['terminal_id'] ?? ''), ENT_XML1 | ENT_QUOTES),
            $transaction->id,
            now()->toIso8601String(),
            htmlspecialchars((string) $transaction->id, ENT_XML1 | ENT_QUOTES),
            $body,
        );
    }

    private function read(string $raw, string $request, string $reference): TerminalOutcome
    {
        $clean = (string) preg_replace('/ xmlns="[^"]*"/', '', $raw);
        $previous = libxml_use_internal_errors(true);
        $xml = simplexml_load_string($clean);
        libxml_clear_errors();
        libxml_use_internal_errors($previous);

        if (! $xml instanceof SimpleXMLElement) {
            return new TerminalOutcome(TerminalTransactionStatus::Error, $reference, rawRequest: $request, rawResponse: mb_substr($raw, 0, 4000));
        }

        $status = match (strtolower((string) $xml['OverallResult'])) {
            'success' => TerminalTransactionStatus::Approved,
            'pending' => TerminalTransactionStatus::AwaitingCustomer,
            'aborted' => TerminalTransactionStatus::Cancelled,
            'timeout' => TerminalTransactionStatus::Timeout,
            'failure' => TerminalTransactionStatus::Declined,
            default => TerminalTransactionStatus::Error,
        };

        return new TerminalOutcome(
            status: $status,
            terminalReferenceId: $reference,
            authorizationCode: (string) $xml->Tender->Authorisation->ApprovalCode !== '' ? (string) $xml->Tender->Authorisation->ApprovalCode : null,
            maskedPan: (string) $xml->Tender->PAN !== '' ? $this->mask((string) $xml->Tender->PAN) : null,
            cardBrand: (string) $xml->Tender->CardType !== '' ? (string) $xml->Tender->CardType : null,
            rawRequest: $request,
            rawResponse: mb_substr($raw, 0, 4000),
        );
    }

    /**
     * The PAN is never stored in full: only the last four digits survive.
     */
    private function mask(string $pan): string
    {
        $digits = preg_replace('/\D/', '', $pan) ?? '';

        return str_repeat('*', max(0, strlen($digits) - 4)).substr($digits, -4);
    }

    /**
     * @throws FiscalComplianceException
     */
    private function exchange(FiscalPrinterDevice $device, string $request): string
    {
        $config = $device->payment_terminal_config_json ?? [];
        $host = (string) ($config['host'] ?? '');

        if ($host === '') {
            throw FiscalComplianceException::invalid('fiscal_device_id', 'terminal_not_configured');
        }

        $connection = @stream_socket_client(sprintf('tcp://%s:%d', $host, (int) ($config['port'] ?? 20007)), $code, $message, max(1, $device->timeout_ms) / 1000);

        if ($connection === false) {
            throw FiscalComplianceException::invalid('fiscal_device_id', 'terminal_unreachable', ['message' => $message !== '' ? $message : (string) $code]);
        }

        stream_set_timeout($connection, 0, max(1, $device->timeout_ms) * 1000);

        try {
            fwrite($connection, $request);
            $buffer = '';

            while (strlen($buffer) < 65536 && ! feof($connection)) {
                $chunk = fread($connection, 4096);

                if ($chunk === false || $chunk === '') {
                    break;
                }

                $buffer .= $chunk;

                if (str_contains($buffer, '</CardServiceResponse>')) {
                    break;
                }
            }
        } finally {
            fclose($connection);
        }

        if ($buffer === '') {
            throw FiscalComplianceException::invalid('fiscal_device_id', 'terminal_unreachable', ['message' => 'timeout']);
        }

        return $buffer;
    }
}
