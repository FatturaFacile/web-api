<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/TaxEngineSupport.php';

uses(RefreshDatabase::class);

function teCode(object $test, string $code): array
{
    return collect($test->getJson(TE_API.'/vat-rates?search='.$code)->assertOk()->json('data'))->firstWhere('code', $code);
}

test('changing a global code copies it into the company and leaves the global rows untouched', function (): void {
    teSetUp($this);
    $global = teCode($this, 'CH-STD');
    $before = DB::table('tax_engine_vat_rate_intervals')->whereNull('tenant_id')->count();

    $saved = $this->postJson(TE_API.'/vat-rates/'.$global['id'].'/intervals', [
        'valid_from_date' => '2028-01-01', 'percentage_rate' => '8.500', 'estv_form_code_ch' => '303', 'close_previous' => true,
    ])->assertCreated()->json('data');

    expect($saved['is_global'])->toBeFalse()
        ->and($saved['id'])->not->toBe($global['id'])
        ->and($saved['intervals'])->toHaveCount(4)
        ->and(DB::table('tax_engine_vat_rate_intervals')->whereNull('tenant_id')->count())->toBe($before);

    $open = collect($saved['intervals'])->firstWhere('valid_from_date', '2024-01-01');

    expect($open['valid_to_date'])->toBe('2027-12-31');

    $rate = collect($this->getJson(TE_API.'/vat-rates?country=CH&category=standard&on_date=2028-06-01')->json('data'))->firstWhere('code', 'CH-STD')['rate_on_date'];

    expect($rate)->toBe('8.500');

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);

    $other = collect($this->getJson(TE_API.'/vat-rates?country=CH&category=standard&on_date=2028-06-01')->json('data'))->firstWhere('code', 'CH-STD');

    expect($other['is_global'])->toBeTrue()->and($other['rate_on_date'])->toBe('8.100');
});

test('overlapping intervals are refused unless the previous one is closed', function (): void {
    teSetUp($this);
    $global = teCode($this, 'DE-STD');

    $this->postJson(TE_API.'/vat-rates/'.$global['id'].'/intervals', ['valid_from_date' => '2027-01-01', 'percentage_rate' => '20.000'])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'interval_overlap');

    $this->postJson(TE_API.'/vat-rates/'.$global['id'].'/intervals', ['valid_from_date' => '2027-01-01', 'percentage_rate' => '20.000', 'close_previous' => true])->assertCreated();
});

test('an interval validates its dates and rate', function (): void {
    teSetUp($this);
    $global = teCode($this, 'DE-STD');

    $this->postJson(TE_API.'/vat-rates/'.$global['id'].'/intervals', ['valid_from_date' => '2027-02-01', 'valid_to_date' => '2027-01-01', 'percentage_rate' => '20'])->assertUnprocessable();
    $this->postJson(TE_API.'/vat-rates/'.$global['id'].'/intervals', ['valid_from_date' => '2027-01-01', 'percentage_rate' => '120'])->assertUnprocessable();
    $this->postJson(TE_API.'/vat-rates/'.$global['id'].'/intervals', [])->assertUnprocessable()->assertJsonValidationErrors(['valid_from_date', 'percentage_rate']);
});

test('the company interval is deleted, the global one is read-only', function (): void {
    teSetUp($this);
    $global = teCode($this, 'CH-STD');

    $this->deleteJson(TE_API.'/vat-rates/intervals/'.$global['intervals'][0]['id'])->assertForbidden();

    $saved = $this->postJson(TE_API.'/vat-rates/'.$global['id'].'/intervals', ['valid_from_date' => '2028-01-01', 'percentage_rate' => '8.500', 'close_previous' => true])->json('data');
    $new = collect($saved['intervals'])->firstWhere('valid_from_date', '2028-01-01');

    $this->deleteJson(TE_API.'/vat-rates/intervals/'.$new['id'])->assertOk();

    expect(DB::table('tax_engine_vat_rate_intervals')->where('id', $new['id'])->whereNotNull('deleted_at')->count())->toBe(1);
});

test('a read-only role cannot change a rate', function (): void {
    teSetUp($this, 'accountant_readonly');
    $global = teCode($this, 'DE-STD');

    $this->postJson(TE_API.'/vat-rates/'.$global['id'].'/intervals', ['valid_from_date' => '2027-01-01', 'percentage_rate' => '20', 'close_previous' => true])->assertForbidden();
});

test('the company rate is used by the determination after the change', function (): void {
    teSetUp($this);
    $global = teCode($this, 'IT-22');

    $this->postJson(TE_API.'/vat-rates/'.$global['id'].'/intervals', ['valid_from_date' => '2027-01-01', 'percentage_rate' => '23.000', 'close_previous' => true])->assertCreated();

    $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'DE', 'invoice_date' => '2027-03-01']))
        ->assertOk()
        ->assertJsonPath('data.line_items.0.rate_percent', '23.000');
    $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'DE', 'invoice_date' => '2026-12-31']))
        ->assertOk()
        ->assertJsonPath('data.line_items.0.rate_percent', '22.000');
});
