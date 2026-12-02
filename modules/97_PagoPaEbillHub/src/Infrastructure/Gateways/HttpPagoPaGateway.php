<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Infrastructure\Gateways;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Support\Facades\Http;
use Modules\PagoPaEbillHub\Application\Ports\PagoPaGatewayInterface;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaTransport;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;
use Throwable;

/**
 * REST client of the GPD / ACA platform of the technical partner (subscription key header and optional mutual TLS). The SOAP transport of the older
 * partners is the same payload wrapped by the partner's own adapter, so only the REST transport is spoken here and a SOAP configuration is refused with
 * a clear error instead of failing silently.
 */
final class HttpPagoPaGateway implements PagoPaGatewayInterface
{
    private const int TIMEOUT_SECONDS = 20;

    public function testConnection(PagoPaIntermediaryConfig $config): array
    {
        $started = microtime(true);

        try {
            $response = $this->client($config)->get($this->base($config).'/organizations/'.$config->creditor_fiscal_code.'/debtpositions', ['limit' => 1]);
        } catch (Throwable $e) {
            return ['ok' => false, 'message' => mb_substr($e->getMessage(), 0, 200), 'latency_ms' => null];
        }

        return [
            'ok' => $response->successful(),
            'message' => $response->successful() ? 'ok' : 'http_'.$response->status(),
            'latency_ms' => (int) round((microtime(true) - $started) * 1000),
        ];
    }

    public function publish(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position): string
    {
        $position->loadMissing('installments');

        try {
            $response = $this->client($config)->post(
                $this->base($config).'/organizations/'.$config->creditor_fiscal_code.'/debtpositions',
                $this->payload($config, $position),
            );
        } catch (ConnectionException $e) {
            throw HubException::because('gateway_error', ['reason' => $e->getMessage()], 502);
        }

        if (! $response->successful()) {
            throw HubException::because('gateway_error', ['http_status' => $response->status()], 502);
        }

        return (string) ($response->json('id') ?? $response->json('iupd') ?? $position->iuv);
    }

    public function cancel(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position): void
    {
        try {
            $response = $this->client($config)->delete($this->base($config).'/organizations/'.$config->creditor_fiscal_code.'/debtpositions/'.($position->aca_external_id ?? $position->iuv));
        } catch (ConnectionException $e) {
            throw HubException::because('gateway_error', ['reason' => $e->getMessage()], 502);
        }

        if (! $response->successful() && $response->status() !== 404) {
            throw HubException::because('gateway_error', ['http_status' => $response->status()], 502);
        }
    }

    /**
     * @throws HubException
     */
    private function base(PagoPaIntermediaryConfig $config): string
    {
        if ($config->transport === PagoPaTransport::Soap) {
            throw HubException::because('transport_not_supported', ['transport' => $config->transport->value]);
        }

        $url = rtrim((string) ($config->gpd_base_url ?: $config->aca_base_url), '/');

        if ($url === '') {
            throw HubException::because('gateway_not_configured');
        }

        return $url;
    }

    private function client(PagoPaIntermediaryConfig $config): PendingRequest
    {
        $client = Http::timeout(self::TIMEOUT_SECONDS)->acceptJson()->asJson();

        if ($config->api_key !== null && $config->api_key !== '') {
            $client = $client->withHeaders(['Ocp-Apim-Subscription-Key' => $config->api_key]);
        }

        if ($config->mtls_certificate_pem !== null && $config->mtls_private_key_pem !== null) {
            $dir = sys_get_temp_dir();
            $cert = tempnam($dir, 'ppc');
            $key = tempnam($dir, 'ppk');

            if ($cert !== false && $key !== false) {
                file_put_contents($cert, $config->mtls_certificate_pem);
                file_put_contents($key, $config->mtls_private_key_pem);
                register_shutdown_function(static function () use ($cert, $key): void {
                    @unlink($cert);
                    @unlink($key);
                });
                $client = $client->withOptions(['cert' => $cert, 'ssl_key' => $key]);
            }
        }

        return $client;
    }

    /**
     * @return array<string, mixed>
     */
    private function payload(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position): array
    {
        $payments = $position->installments->isEmpty()
            ? [$this->payment($position->iuv, $position->notice_number, $position->amount_cents, $position->due_date->toDateString(), $position->multi_beneficiary_splits ?? [], $position)]
            : $position->installments->map(fn ($installment): array => $this->payment($installment->iuv, $installment->notice_number, $installment->amount_cents, $installment->due_date->toDateString(), $installment->transfer_breakdown ?? [], $position))->all();

        return [
            'iupd' => $config->creditor_fiscal_code.'-'.$position->iuv,
            'type' => 'F',
            'companyName' => $config->creditor_name,
            'status' => 'VALID',
            'switchToExpired' => false,
            'validityDate' => $position->validity_date?->toDateString(),
            'fiscalCode' => $position->debtor_fiscal_code,
            'fullName' => $position->debtor_full_name,
            'paymentOption' => $payments,
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $transfers
     * @return array<string, mixed>
     */
    private function payment(string $iuv, string $notice, int $amountCents, string $dueDate, array $transfers, PagoPaDebtPosition $position): array
    {
        return [
            'iuv' => $iuv,
            'nav' => $notice,
            'amount' => $amountCents,
            'description' => $position->causale,
            'isPartialPayment' => $position->is_installment_plan,
            'dueDate' => $dueDate,
            'transfer' => array_map(static fn (array $transfer, int $index): array => [
                'idTransfer' => (string) ($index + 1),
                'amount' => (int) $transfer['amount_cents'],
                'iban' => $transfer['iban'],
                'remittanceInformation' => (string) ($position->causale ?? ''),
            ], $transfers, array_keys($transfers)),
        ];
    }
}
