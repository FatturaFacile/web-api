<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Storage;
use Modules\CollectionRemittances\Models\BankCreditLine;

require_once __DIR__.'/CollectionSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    crfSetUp($this);
});

test('a castelletto is created with its limit, rate, fee and advance percentage and starts with nothing used', function (): void {
    $this->postJson(CRF_API.'/credit-lines', crfCreditLinePayload($this))->assertCreated()
        ->assertJsonPath('data.facility_type', 'SBF_RIBA')
        ->assertJsonPath('data.granted_limit_amount', '1000.00')
        ->assertJsonPath('data.utilized_amount', '0.00')
        ->assertJsonPath('data.available_amount', '1000.00');

    $this->getJson(CRF_API.'/credit-lines')->assertOk()->assertJsonCount(1, 'data');
});

test('the granted limit cannot be lowered below what is already used', function (): void {
    $id = (string) $this->postJson(CRF_API.'/credit-lines', crfCreditLinePayload($this))->json('data.id');
    BankCreditLine::query()->whereKey($id)->update(['utilized_amount' => 600]);

    $this->putJson(CRF_API.'/credit-lines/'.$id, ['granted_limit_amount' => 500])->assertStatus(422)->assertJsonPath('code', 'credit_limit_below_utilization');
    $this->putJson(CRF_API.'/credit-lines/'.$id, ['granted_limit_amount' => 2000])->assertOk()->assertJsonPath('data.available_amount', '1400.00');
});

test('the dashboard turns amber then red as the castelletto fills up', function (): void {
    $id = (string) $this->postJson(CRF_API.'/credit-lines', crfCreditLinePayload($this))->json('data.id');

    foreach ([[100, 'GREEN'], [750, 'AMBER'], [950, 'RED']] as [$used, $light]) {
        BankCreditLine::query()->whereKey($id)->update(['utilized_amount' => $used]);

        $this->getJson(CRF_API.'/credit-lines/dashboard')->assertOk()->assertJsonPath('data.0.lines.0.traffic_light', $light);
    }
});

test('a castelletto of another company is not touched and a member without a finance role is refused', function (): void {
    $id = (string) $this->postJson(CRF_API.'/credit-lines', crfCreditLinePayload($this))->json('data.id');

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->putJson(CRF_API.'/credit-lines/'.$id, ['granted_limit_amount' => 10])->assertNotFound();

    treasuryActor($this, 'member');
    $this->getJson(CRF_API.'/credit-lines')->assertForbidden();
});
