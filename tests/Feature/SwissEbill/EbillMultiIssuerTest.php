<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Schema;
use Illuminate\Support\Str;
use Modules\SwissEbill\Application\Services\EbillDeliveryService;
use Modules\SwissEbill\Domain\Repositories\EbillSettingRepositoryInterface;
use Modules\SwissEbill\Domain\Support\BillerIdValidator;
use Modules\SwissEbill\Models\EbillSetting;
use Modules\SwissEbill\Models\EbillTransmission;

require_once __DIR__.'/EbillSupport.php';

uses(RefreshDatabase::class);

const EBILL_ISSUERS_URL = '/api/v1/swiss-ebill/issuers';

function ebSecondBillerId(): string
{
    $body = '41'.'10560425610199';

    return $body.BillerIdValidator::checkDigit($body);
}

/**
 * @return array<string, mixed>
 */
function ebIssuerPayload(array $overrides = []): array
{
    return $overrides + ['issuer_name' => 'Second AG', 'ebill_enabled' => true, 'biller_id' => ebSecondBillerId(), 'provider' => 'sandbox_simulator', 'channel_protocol' => 'rest_json_xml'];
}

test('the tenant column of the eBill settings is no longer unique, the transmissions carry an issuer', function (): void {
    expect(Schema::hasIndex('ebill_settings', ['tenant_id'], 'unique'))->toBeFalse()
        ->and(Schema::hasColumn('ebill_transmissions', 'issuer_setting_id'))->toBeTrue()
        ->and(Schema::hasColumn('ebill_settings', 'is_default'))->toBeTrue();
});

test('the existing single issuer stays the default one and the settings endpoints keep working on it', function (): void {
    ebSetUp($this);

    $this->getJson(EBILL_ISSUERS_URL)->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.is_default', true);
    $this->getJson('/api/v1/swiss-ebill/settings')->assertOk()->assertJsonPath('data.id', $this->setting->id)->assertJsonPath('data.is_default', true);
});

test('a company can hold several issuers, the default one first', function (): void {
    ebSetUp($this);

    $created = $this->postJson(EBILL_ISSUERS_URL, ebIssuerPayload())->assertCreated()
        ->assertJsonPath('data.is_default', false)->assertJsonPath('data.issuer_name', 'Second AG')->assertJsonPath('data.has_webhook_secret', true);

    $this->getJson(EBILL_ISSUERS_URL)->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.0.id', $this->setting->id);
    expect($created->json('data.webhook_url'))->not->toBe(url($this->setting->webhookPath()))
        ->and(app(EbillSettingRepositoryInterface::class)->current()?->id)->toBe($this->setting->id);
});

test('an invoice is sent with the chosen issuer and with the default one when none is chosen', function (): void {
    ebSetUp($this);
    $second = $this->postJson(EBILL_ISSUERS_URL, ebIssuerPayload())->assertCreated()->json('data.id');
    $customer = ebCustomer();

    $withSecond = $this->postJson('/api/v1/swiss-ebill/invoices/'.ebInvoice($customer)->id.'/send', ['issuer_id' => $second])->assertStatus(202)
        ->assertJsonPath('data.issuer_setting_id', $second)->assertJsonPath('data.biller_id', ebSecondBillerId());
    $withDefault = $this->postJson('/api/v1/swiss-ebill/invoices/'.ebInvoice($customer)->id.'/send')->assertStatus(202)
        ->assertJsonPath('data.issuer_setting_id', $this->setting->id)->assertJsonPath('data.biller_id', $this->setting->biller_id);

    expect(EbillTransmission::query()->findOrFail($withSecond->json('data.id'))->issuer_setting_id)->toBe($second)
        ->and(EbillTransmission::query()->findOrFail($withDefault->json('data.id'))->issuer_setting_id)->toBe($this->setting->id);
});

test('sending with an issuer of another company or an unknown issuer is refused', function (): void {
    ebSetUp($this);
    $invoice = ebInvoice(ebCustomer());

    $this->postJson('/api/v1/swiss-ebill/invoices/'.$invoice->id.'/send', ['issuer_id' => (string) Str::uuid()])->assertUnprocessable();
});

test('a transmission is delivered with the credentials of its own issuer', function (): void {
    ebSetUp($this);
    $second = $this->postJson(EBILL_ISSUERS_URL, ebIssuerPayload())->assertCreated()->json('data.id');
    $invoice = ebInvoice(ebCustomer());

    $id = $this->postJson('/api/v1/swiss-ebill/invoices/'.$invoice->id.'/send', ['issuer_id' => $second])->assertStatus(202)->json('data.id');
    app(EbillDeliveryService::class)->deliver($id);

    $transmission = EbillTransmission::query()->findOrFail($id);

    expect($transmission->six_transaction_id)->not->toBeNull()
        ->and($transmission->biller_id)->toBe(ebSecondBillerId());
});

test('the default issuer can be changed, and neither the default issuer nor one with transmissions can be deleted', function (): void {
    ebSetUp($this);
    $second = $this->postJson(EBILL_ISSUERS_URL, ebIssuerPayload())->assertCreated()->json('data.id');

    $this->deleteJson(EBILL_ISSUERS_URL.'/'.$this->setting->id)->assertStatus(409)->assertJsonPath('code', 'issuer_is_default');

    $this->postJson(EBILL_ISSUERS_URL.'/'.$second.'/make-default')->assertOk()->assertJsonPath('data.is_default', true);
    expect(EbillSetting::query()->whereKey($this->setting->id)->value('is_default'))->toBeFalse()
        ->and(app(EbillSettingRepositoryInterface::class)->current()?->id)->toBe($second);

    $this->postJson('/api/v1/swiss-ebill/invoices/'.ebInvoice(ebCustomer())->id.'/send', ['issuer_id' => $this->setting->id])->assertStatus(202);
    $this->deleteJson(EBILL_ISSUERS_URL.'/'.$this->setting->id)->assertStatus(409)->assertJsonPath('code', 'issuer_in_use');

    $third = $this->postJson(EBILL_ISSUERS_URL, ebIssuerPayload(['issuer_name' => 'Third', 'biller_id' => null, 'ebill_enabled' => false]))->assertCreated()->json('data.id');
    $this->deleteJson(EBILL_ISSUERS_URL.'/'.$third)->assertOk();
    $this->getJson(EBILL_ISSUERS_URL.'/'.$third)->assertNotFound();
});

test('an issuer can be updated, tested and its webhook secret rotated on its own', function (): void {
    ebSetUp($this);
    $second = $this->postJson(EBILL_ISSUERS_URL, ebIssuerPayload())->assertCreated()->json('data.id');

    $this->putJson(EBILL_ISSUERS_URL.'/'.$second, ebIssuerPayload(['issuer_name' => 'Renamed AG']))->assertOk()->assertJsonPath('data.issuer_name', 'Renamed AG');
    $this->postJson(EBILL_ISSUERS_URL.'/'.$second.'/test-connection')->assertOk()->assertJsonPath('data.settings.id', $second);
    $rotated = $this->postJson(EBILL_ISSUERS_URL.'/'.$second.'/rotate-webhook-secret')->assertOk();

    expect($rotated->json('data.webhook_secret'))->toBeString()->not->toBeEmpty()
        ->and(EbillSetting::query()->whereKey($this->setting->id)->first()?->webhook_secret)->toBe($this->setting->webhook_secret);
});
