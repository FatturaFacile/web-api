<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Http;
use Modules\Treasury\Exceptions\OpenBankingUnavailableException;
use Modules\Treasury\Gateways\FabrickOpenBankingGateway;

const FABRICK_IBAN = 'IT60X0542811101000000123456';

function fabrickConfigure(): void
{
    config(['open_banking.fabrick' => array_merge(config('open_banking.fabrick'), ['base_url' => 'https://fabrick.test', 'api_key' => 'key-1'])]);
}

test('the Fabrick gateway is available only with a base URL and an API key', function (): void {
    config(['open_banking.fabrick.base_url' => null, 'open_banking.fabrick.api_key' => null]);

    expect((new FabrickOpenBankingGateway)->isAvailable())->toBeFalse();

    fabrickConfigure();

    expect((new FabrickOpenBankingGateway)->isAvailable())->toBeTrue();

    config(['open_banking.fabrick.api_key' => null]);

    expect((new FabrickOpenBankingGateway)->isAvailable())->toBeFalse()
        ->and(fn () => (new FabrickOpenBankingGateway)->requestConsent(FABRICK_IBAN))->toThrow(OpenBankingUnavailableException::class);
});

test('the Fabrick gateway keeps the accountId of the linked IBAN as consent and authenticates with the API key', function (): void {
    fabrickConfigure();
    Http::fake([
        'fabrick.test/api/gbs/banking/v4.0/accounts' => Http::response(['status' => 'OK', 'errors' => [], 'payload' => ['list' => [
            ['accountId' => '111', 'iban' => 'DE89370400440532013000'],
            ['accountId' => '222', 'iban' => 'it60x0542811101000000123456'],
        ]]]),
    ]);

    $consent = (new FabrickOpenBankingGateway)->requestConsent(FABRICK_IBAN);

    expect($consent['external_consent_id'])->toBe('222')
        ->and($consent['access_token'])->toBe('222')
        ->and($consent['status'])->toBe('active');
    Http::assertSent(fn ($request): bool => $request->hasHeader('Api-Key', 'key-1')
        && $request->hasHeader('Auth-Schema', 'S2S')
        && ! $request->hasHeader('Consent-ID')
        && ! $request->hasHeader('Authorization'));
});

test('the Fabrick gateway refuses an IBAN that is not linked to the subscription', function (): void {
    fabrickConfigure();
    Http::fake(['fabrick.test/*' => Http::response(['status' => 'OK', 'payload' => ['list' => [['accountId' => '111', 'iban' => 'DE89370400440532013000']]]])]);

    expect(fn () => (new FabrickOpenBankingGateway)->requestConsent(FABRICK_IBAN))->toThrow(OpenBankingUnavailableException::class, 'not linked');
});

test('the Fabrick gateway reads the balance and the booked transactions of the account', function (): void {
    fabrickConfigure();
    Http::fake([
        'fabrick.test/api/gbs/banking/v4.0/accounts/222/balance' => Http::response(['status' => 'OK', 'payload' => ['balance' => 1500.5, 'availableBalance' => 1400, 'currency' => 'eur']]),
        'fabrick.test/api/gbs/banking/v4.0/accounts/222/transactions*' => Http::response(['status' => 'OK', 'payload' => ['list' => [
            ['transactionId' => 'F1', 'operationId' => 'OP-1', 'accountingDate' => '2026-03-01', 'amount' => -95, 'currency' => 'EUR', 'description' => 'Invoice 7'],
            ['operationId' => 'OP-2', 'valueDate' => '2026-03-02', 'amount' => '250.00', 'currency' => 'EUR', 'description' => 'Saldo'],
        ]]]),
    ]);
    $gateway = new FabrickOpenBankingGateway;

    expect($gateway->accountBalance('222', FABRICK_IBAN))->toBe(['iban' => FABRICK_IBAN, 'currency' => 'EUR', 'balance' => '1500.50']);

    $rows = $gateway->transactions('222', FABRICK_IBAN, '2026-03-01', '2026-03-02');

    expect($rows)->toHaveCount(2)
        ->and($rows[0]['external_id'])->toBe('F1')
        ->and($rows[0]['amount'])->toBe('-95.00')
        ->and($rows[0]['reference'])->toBe('OP-1')
        ->and($rows[1]['external_id'])->toBe('OP-2')
        ->and($rows[1]['booked_at'])->toBe('2026-03-02');
    Http::assertSent(fn ($request): bool => str_contains($request->url(), 'fromAccountingDate=2026-03-01')
        && str_contains($request->url(), 'toAccountingDate=2026-03-02'));
});

test('the Fabrick gateway initiates a credit transfer and reads its status', function (): void {
    fabrickConfigure();
    Http::fake([
        'fabrick.test/api/gbs/banking/v4.0/accounts/222/payments/sct-transfers' => Http::response(['status' => 'OK', 'payload' => ['moneyTransferId' => 'MT-9', 'status' => 'BOOKED']]),
        'fabrick.test/api/gbs/banking/v4.0/accounts/222/payments/sct-transfers/MT-9' => Http::response(['status' => 'OK', 'payload' => ['status' => 'EXECUTED']]),
    ]);
    $gateway = new FabrickOpenBankingGateway;

    $payment = $gateway->initiatePayment('222', [
        'debtor_iban' => FABRICK_IBAN,
        'creditor_iban' => 'DE89370400440532013000',
        'creditor_name' => 'Fornitore',
        'amount' => '95.00',
        'currency' => 'EUR',
        'remittance_information' => 'Invoice 7',
    ]);

    expect($payment)->toBe(['external_payment_id' => 'MT-9', 'status' => 'booked'])
        ->and($gateway->paymentStatus('222', 'MT-9'))->toBe('executed');
    Http::assertSent(fn ($request): bool => $request->method() === 'POST'
        && $request['creditor']['account']['accountCode'] === 'DE89370400440532013000'
        && $request['amount'] === 95.0);
});

test('a refused call of Fabrick becomes an unavailable exception with the provider error', function (): void {
    fabrickConfigure();
    Http::fake(['fabrick.test/*' => Http::response(['status' => 'KO', 'errors' => [['code' => 'AUTH001', 'description' => 'Invalid key']], 'payload' => []])]);

    expect(fn () => (new FabrickOpenBankingGateway)->accountBalance('222', FABRICK_IBAN))->toThrow(OpenBankingUnavailableException::class, 'AUTH001 Invalid key');
});

test('a server error of Fabrick becomes an unavailable exception instead of an empty result', function (): void {
    fabrickConfigure();
    Http::fake(['fabrick.test/*' => Http::response('down', 500)]);

    expect(fn () => (new FabrickOpenBankingGateway)->transactions('222', FABRICK_IBAN, '2026-03-01', '2026-03-02'))->toThrow(OpenBankingUnavailableException::class);
});
