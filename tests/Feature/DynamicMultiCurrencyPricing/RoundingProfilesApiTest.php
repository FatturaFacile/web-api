<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\DynamicMultiCurrencyPricing\Models\RoundingProfile;

require_once __DIR__.'/FxPricingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fxpSetUp($this);
});

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function fxpProfilePayload(array $overrides = []): array
{
    return array_merge(['code' => 'CHF_QUARTER', 'name' => 'Quarter franc', 'currency_code' => 'CHF', 'strategy' => 'CUSTOM_STEP', 'step_value' => '0.25', 'decimal_places' => 2, 'direction' => 'UP'], $overrides);
}

it('lists the shipped profiles of Switzerland and the EU next to the own ones, read-only', function (): void {
    $codes = collect($this->getJson(FXP_API.'/rounding-profiles?per_page=50')->assertOk()->json('data'))->keyBy('code');

    expect($codes->keys()->all())->toContain('CHF_5_RAPPEN', 'RETAIL_90', 'RETAIL_95', 'INDUSTRIAL_4', 'EU_CENT', 'TIERED_RETAIL')
        ->and($codes['CHF_5_RAPPEN']['strategy'])->toBe('SWISS_5_RAPPEN')
        ->and($codes['CHF_5_RAPPEN']['is_global'])->toBeTrue()
        ->and($codes['CHF_5_RAPPEN']['name_key'])->toBe('FXP.ROUNDING.CHF_5_RAPPEN');

    $this->putJson(FXP_API.'/rounding-profiles/'.$codes['RETAIL_90']['id'], fxpProfilePayload())->assertForbidden();
    $this->deleteJson(FXP_API.'/rounding-profiles/'.$codes['RETAIL_90']['id'])->assertForbidden();
});

it('creates, shows, updates and deletes a profile of the company', function (): void {
    $id = (string) $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload())->assertCreated()
        ->assertJsonPath('data.strategy', 'CUSTOM_STEP')->assertJsonPath('data.step_value', '0.2500')->assertJsonPath('data.is_global', false)->json('data.id');

    $this->getJson(FXP_API.'/rounding-profiles/'.$id)->assertOk()->assertJsonPath('data.code', 'CHF_QUARTER');
    $this->putJson(FXP_API.'/rounding-profiles/'.$id, fxpProfilePayload(['name' => 'Quarter', 'direction' => 'NEAREST']))->assertOk()->assertJsonPath('data.direction', 'NEAREST');
    $this->deleteJson(FXP_API.'/rounding-profiles/'.$id)->assertOk();
    $this->getJson(FXP_API.'/rounding-profiles/'.$id)->assertNotFound();
});

it('keeps a single default profile per currency', function (): void {
    $first = (string) $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload(['is_default' => true]))->assertCreated()->json('data.id');
    $second = (string) $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload(['code' => 'CHF_TEN', 'step_value' => '0.10', 'is_default' => true]))->assertCreated()->json('data.id');

    expect(RoundingProfile::query()->whereKey($first)->value('is_default'))->toBeFalsy()
        ->and(RoundingProfile::query()->whereKey($second)->value('is_default'))->toBeTruthy();
});

it('validates the profile: a step for custom rounding, a known strategy and a unique code', function (): void {
    $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload(['step_value' => null]))->assertUnprocessable()->assertJsonValidationErrors('step_value');
    $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload(['strategy' => 'ROUND_ALL']))->assertUnprocessable()->assertJsonValidationErrors('strategy');
    $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload(['currency_code' => 'JPY']))->assertUnprocessable()->assertJsonValidationErrors('currency_code');

    $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload())->assertCreated();
    $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload())->assertUnprocessable()->assertJsonValidationErrors('code');
});

it('stores the price tiers sorted and refuses overlapping or inverted ones', function (): void {
    $tiers = [
        ['from' => '100', 'to' => null, 'strategy' => 'CUSTOM_STEP', 'step_value' => '5'],
        ['from' => '0', 'to' => '10', 'strategy' => 'HALF_UP_2_DECIMALS'],
        ['from' => '10', 'to' => '100', 'strategy' => 'PSYCHOLOGICAL_90'],
    ];

    $response = $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload(['strategy' => 'HALF_UP_2_DECIMALS', 'step_value' => null, 'price_tiers' => $tiers]))->assertCreated();
    expect(array_column($response->json('data.price_tiers'), 'strategy'))->toBe(['HALF_UP_2_DECIMALS', 'PSYCHOLOGICAL_90', 'CUSTOM_STEP']);

    $overlap = [['from' => '0', 'to' => '60', 'strategy' => 'HALF_UP_2_DECIMALS'], ['from' => '50', 'to' => null, 'strategy' => 'PSYCHOLOGICAL_90']];
    $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload(['code' => 'OVERLAP', 'strategy' => 'HALF_UP_2_DECIMALS', 'step_value' => null, 'price_tiers' => $overlap]))
        ->assertUnprocessable()->assertJsonPath('code', 'rounding_tier_overlap');

    $inverted = [['from' => '60', 'to' => '10', 'strategy' => 'HALF_UP_2_DECIMALS']];
    $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload(['code' => 'INVERTED', 'strategy' => 'HALF_UP_2_DECIMALS', 'step_value' => null, 'price_tiers' => $inverted]))
        ->assertUnprocessable()->assertJsonPath('code', 'rounding_tier_range');
});

it('tests an amount live against a stored profile', function (): void {
    $retail = fxpProfile('RETAIL_90');
    $swiss = fxpProfile('CHF_5_RAPPEN');

    $this->postJson(FXP_API.'/rounding-profiles/preview', ['amount' => '47.83', 'rounding_profile_id' => (string) $retail->id])->assertOk()
        ->assertJsonPath('data.raw', '47.8300')->assertJsonPath('data.rounded', '47.90')->assertJsonPath('data.applied_strategy', 'PSYCHOLOGICAL_90');
    $this->postJson(FXP_API.'/rounding-profiles/preview', ['amount' => '47.83', 'rounding_profile_id' => (string) $swiss->id])->assertOk()
        ->assertJsonPath('data.rounded', '47.85')->assertJsonPath('data.delta', '0.0200');
});

it('tests an amount live against the rules typed in the form, tiers included', function (): void {
    $this->postJson(FXP_API.'/rounding-profiles/preview', ['amount' => '47.83', 'strategy' => 'PSYCHOLOGICAL_95'])->assertOk()->assertJsonPath('data.rounded', '47.95');
    $this->postJson(FXP_API.'/rounding-profiles/preview', ['amount' => '47.81', 'strategy' => 'SWISS_5_RAPPEN', 'direction' => 'UP'])->assertOk()->assertJsonPath('data.rounded', '47.85');

    $tiers = [['from' => '0', 'to' => '10', 'strategy' => 'HALF_UP_2_DECIMALS'], ['from' => '10', 'to' => null, 'strategy' => 'CUSTOM_STEP', 'step_value' => '5']];
    $this->postJson(FXP_API.'/rounding-profiles/preview', ['amount' => '102.6', 'strategy' => 'HALF_UP_2_DECIMALS', 'price_tiers' => $tiers])->assertOk()
        ->assertJsonPath('data.rounded', '105.00')->assertJsonPath('data.tier_applied', true);

    $this->postJson(FXP_API.'/rounding-profiles/preview', ['amount' => '12'])->assertUnprocessable()->assertJsonValidationErrors('strategy');
    $this->postJson(FXP_API.'/rounding-profiles/preview', ['amount' => 'abc', 'strategy' => 'SWISS_5_RAPPEN'])->assertUnprocessable()->assertJsonValidationErrors('amount');
});

it('refuses to delete a profile a price list rounds with', function (): void {
    $id = (string) $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload())->assertCreated()->json('data.id');
    fxpList($this, ['rounding_profile_id' => $id]);

    $this->deleteJson(FXP_API.'/rounding-profiles/'.$id)->assertUnprocessable()->assertJsonPath('code', 'rounding_profile_in_use');
});

it('keeps the profiles of a company away from the other companies', function (): void {
    $id = (string) $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload())->assertCreated()->json('data.id');

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(FXP_API.'/rounding-profiles/'.$id)->assertNotFound();
    expect(array_column($this->getJson(FXP_API.'/rounding-profiles?per_page=50')->assertOk()->json('data'), 'code'))->not->toContain('CHF_QUARTER');
});

it('lets finance roles write and the other roles at most read', function (): void {
    treasuryActor($this, 'sales');
    $this->getJson(FXP_API.'/rounding-profiles')->assertOk();
    $this->postJson(FXP_API.'/rounding-profiles', fxpProfilePayload())->assertForbidden();

    treasuryActor($this, 'member');
    $this->getJson(FXP_API.'/rounding-profiles')->assertForbidden();
});
