<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/IpSupport.php';

uses(RefreshDatabase::class);

test('the dictionary lists the code lists, the 45 Nice classes and the reference parameters', function (): void {
    ipSetUp($this);

    $response = $this->getJson(IP_API.'/dictionary')->assertOk()
        ->assertJsonPath('data.lists.ip_type.0', 'PATENT')
        ->assertJsonPath('data.parameters.alert_days', [90, 60, 30])
        ->assertJsonPath('data.parameters.ch_max_relief_pct', 90);

    expect($response->json('data.nice_classes'))->toHaveCount(45);
});

test('the dashboard counts the families, the alert window and keeps empty money maps as objects', function (): void {
    ipSetUp($this);
    $family = ipFamily($this, ['status' => 'GRANTED_REGISTERED']);
    ipFamily($this, ['status' => 'DRAFT', 'title' => 'Idea']);
    ipFiling($this, (string) $family->id);

    $response = $this->getJson(IP_API.'/dashboard')->assertOk()
        ->assertJsonPath('data.active_families', 1)
        ->assertJsonPath('data.total_families', 2)
        ->assertJsonPath('data.alert_window.d90', 1)
        ->assertJsonPath('data.alert_window.d30', 0)
        ->assertJsonPath('data.upcoming_deadlines.0.cycle', 3);

    expect($response->getContent())->toContain('"protected_revenue":{}');
});

test('the coverage map colours a country by the strongest state of its filings', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    ipFiling($this, (string) $family->id, ['jurisdiction_office' => 'IPI_CH', 'country_code' => 'CH', 'application_number' => 'CH1', 'status' => 'GRANTED_REGISTERED', 'filing_date' => '2025-06-10', 'registration_grant_date' => '2026-01-10']);
    ipFiling($this, (string) $family->id, ['jurisdiction_office' => 'UIBM_IT', 'country_code' => 'IT', 'application_number' => 'IT1', 'status' => 'FILED']);
    ipFiling($this, (string) $family->id, ['jurisdiction_office' => 'USPTO', 'country_code' => 'US', 'application_number' => 'US1', 'status' => 'ABANDONED']);

    $map = collect($this->getJson(IP_API.'/coverage-map')->assertOk()->json('data'))->keyBy('country_code');

    expect($map['CH']['status'])->toBe('GRANTED')
        ->and($map['IT']['status'])->toBe('PENDING')
        ->and($map)->not->toHaveKey('US')
        ->and($map['CH']['filings'][0]['application_number'])->toBe('CH1');
});

test('the traceability matrix lists the SKUs and the nexus ratio of every family', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    ipProduct($this->tenant, 'VALVE-1');
    $this->putJson(IP_API.'/families/'.$family->id.'/products', ['product_skus' => ['VALVE-1']])->assertOk();

    $this->getJson(IP_API.'/traceability')->assertOk()->assertJsonPath('data.0.skus', ['VALVE-1'])->assertJsonPath('data.0.oecd_nexus_ratio', null)->assertJsonPath('data.0.asset_value', 0);
});
