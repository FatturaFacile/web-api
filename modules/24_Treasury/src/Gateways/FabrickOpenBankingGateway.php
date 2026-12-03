<?php

declare(strict_types=1);

namespace Modules\Treasury\Gateways;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\RequestException;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Str;
use Modules\Treasury\Contracts\OpenBankingGateway;
use Modules\Treasury\Exceptions\OpenBankingUnavailableException;

/**
 * Fabrick (Italian PSD2 aggregator) account information and SEPA credit transfer API.
 *
 * Fabrick is not a Berlin Group API, so it has its own driver: the caller authenticates with an `Api-Key` header and
 * `Auth-Schema: S2S` (no OAuth token, no `Consent-ID`), every answer is wrapped in `{status, errors, payload}` and the
 * account is addressed by the `accountId` Fabrick assigns when the bank account is linked at onboarding. There is no
 * consent call: "requesting the consent" checks that the IBAN is among the linked accounts and keeps its accountId in
 * the consent (as external id and as access token), which is the only handle the later calls need.
 *
 * The field names follow the published Fabrick banking API v4.0. Paths are configurable in `config/open_banking.php`
 * so a version change or a sandbox difference does not need code.
 */
final class FabrickOpenBankingGateway implements OpenBankingGateway
{
    public function name(): string
    {
        return 'fabrick';
    }

    public function isAvailable(): bool
    {
        return filled($this->config('base_url')) && filled($this->config('api_key'));
    }

    public function requestConsent(string $iban): array
    {
        $accountId = $this->accountId($iban);

        return [
            'external_consent_id' => $accountId,
            'access_token' => $accountId,
            'expires_at' => now()->addDays(90)->toIso8601String(),
            'status' => 'active',
        ];
    }

    public function accountBalance(string $accessToken, string $iban): array
    {
        $payload = $this->payload(fn (PendingRequest $http): Response => $http->get($this->path('balance', $accessToken)));

        return [
            'iban' => $iban,
            'currency' => strtoupper((string) ($payload['currency'] ?? 'EUR')),
            'balance' => bcadd((string) ($payload['balance'] ?? '0'), '0', 2),
        ];
    }

    public function transactions(string $accessToken, string $iban, string $from, string $to): array
    {
        $payload = $this->payload(fn (PendingRequest $http): Response => $http->get($this->path('transactions', $accessToken), [
            'fromAccountingDate' => $from,
            'toAccountingDate' => $to,
        ]));

        $rows = [];

        foreach ((array) ($payload['list'] ?? []) as $entry) {
            if (! is_array($entry)) {
                continue;
            }

            $rows[] = [
                'external_id' => (string) ($entry['transactionId'] ?? $entry['operationId'] ?? sha1((string) json_encode($entry))),
                'booked_at' => (string) ($entry['accountingDate'] ?? $entry['valueDate'] ?? now()->toDateString()),
                'amount' => bcadd((string) ($entry['amount'] ?? '0'), '0', 2),
                'currency' => strtoupper((string) ($entry['currency'] ?? 'EUR')),
                'description' => (string) ($entry['description'] ?? ''),
                'counterpart_name' => null,
                'counterpart_iban' => null,
                'reference' => isset($entry['operationId']) ? (string) $entry['operationId'] : null,
            ];
        }

        return $rows;
    }

    public function initiatePayment(string $accessToken, array $payment): array
    {
        $payload = $this->payload(fn (PendingRequest $http): Response => $http->post($this->path('payments', $accessToken), [
            'creditor' => [
                'name' => $payment['creditor_name'],
                'account' => ['accountCode' => $payment['creditor_iban']],
            ],
            'executionDate' => now()->toDateString(),
            'description' => (string) ($payment['remittance_information'] ?? ''),
            'amount' => (float) $payment['amount'],
            'currency' => $payment['currency'],
            'isUrgent' => false,
            'isInstant' => false,
            'feeType' => 'SHA',
        ]));

        return [
            'external_payment_id' => (string) ($payload['moneyTransferId'] ?? ''),
            'status' => strtolower((string) ($payload['status'] ?? 'received')),
        ];
    }

    public function paymentStatus(string $accessToken, string $externalPaymentId): string
    {
        $payload = $this->payload(fn (PendingRequest $http): Response => $http->get($this->path('payments', $accessToken).'/'.$externalPaymentId));

        return strtolower((string) ($payload['status'] ?? 'unknown'));
    }

    /**
     * The accountId Fabrick assigned to the linked account with this IBAN.
     */
    private function accountId(string $iban): string
    {
        $payload = $this->payload(fn (PendingRequest $http): Response => $http->get($this->path('accounts')));

        foreach ((array) ($payload['list'] ?? []) as $account) {
            if (is_array($account) && strtoupper((string) ($account['iban'] ?? '')) === strtoupper($iban) && filled($account['accountId'] ?? null)) {
                return (string) $account['accountId'];
            }
        }

        throw OpenBankingUnavailableException::providerFailure($this->name(), 'the account is not linked to the Fabrick subscription');
    }

    /**
     * Sends the call and unwraps the `payload` of Fabrick's envelope; a `KO` status is a failure of the provider.
     *
     * @param  callable(PendingRequest): Response  $call
     * @return array<string, mixed>
     */
    private function payload(callable $call): array
    {
        if (! $this->isAvailable()) {
            throw OpenBankingUnavailableException::providerRequired();
        }

        try {
            $response = $call($this->client());
            $response->throw();
            $json = $response->json();
        } catch (ConnectionException|RequestException $e) {
            throw OpenBankingUnavailableException::providerFailure($this->name(), $e->getMessage());
        }

        if (! is_array($json)) {
            return [];
        }

        if (strtoupper((string) ($json['status'] ?? 'OK')) === 'KO') {
            $error = (array) (((array) ($json['errors'] ?? []))[0] ?? []);

            throw OpenBankingUnavailableException::providerFailure($this->name(), trim((string) ($error['code'] ?? '').' '.(string) ($error['description'] ?? 'the provider refused the call')));
        }

        return (array) ($json['payload'] ?? []);
    }

    private function client(): PendingRequest
    {
        return Http::baseUrl(rtrim((string) $this->config('base_url'), '/'))
            ->timeout((int) $this->config('timeout'))
            ->acceptJson()
            ->withHeaders([
                'Api-Key' => (string) $this->config('api_key'),
                'Auth-Schema' => (string) $this->config('auth_schema'),
                'X-Time-Zone' => (string) config('app.timezone', 'Europe/Rome'),
                'X-Request-ID' => (string) Str::uuid(),
            ]);
    }

    private function path(string $name, ?string $account = null): string
    {
        return str_replace('{account}', (string) $account, (string) $this->config("paths.{$name}"));
    }

    private function config(string $key): mixed
    {
        return config('open_banking.fabrick.'.$key);
    }
}
