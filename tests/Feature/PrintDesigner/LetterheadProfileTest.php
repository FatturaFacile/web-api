<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/PrintDesignerSupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function pdLetterhead(array $overrides = []): array
{
    return array_merge([
        'brand_name' => 'Brand SA', 'primary_color_hex' => '#112233', 'accent_color_hex' => '#AABBCC',
        'iban_chf' => 'CH44 3199 9123 0008 8901 2', 'is_default' => true,
    ], $overrides);
}

test('a letterhead profile is created with a normalised IBAN', function (): void {
    pdSetUp($this);

    $this->postJson(PD_API.'/letterhead-profiles', pdLetterhead())
        ->assertCreated()
        ->assertJsonPath('data.brand_name', 'Brand SA')
        ->assertJsonPath('data.iban_chf', 'CH4431999123000889012')
        ->assertJsonPath('data.is_default', true);
});

test('only one letterhead profile is the default', function (): void {
    pdSetUp($this);
    $first = $this->postJson(PD_API.'/letterhead-profiles', pdLetterhead())->assertCreated()->json('data.id');
    $second = $this->postJson(PD_API.'/letterhead-profiles', pdLetterhead(['brand_name' => 'Second']))->assertCreated()->json('data.id');

    $profiles = collect($this->getJson(PD_API.'/letterhead-profiles')->assertOk()->json('data'))->keyBy('id');

    expect($profiles[$first]['is_default'])->toBeFalse()->and($profiles[$second]['is_default'])->toBeTrue();
});

test('invalid colours, IBANs and logo paths are rejected', function (array $override): void {
    pdSetUp($this);

    $this->postJson(PD_API.'/letterhead-profiles', pdLetterhead($override))->assertStatus(422);
})->with([
    'colour' => [['primary_color_hex' => 'red']],
    'iban' => [['iban_chf' => 'not an iban']],
    'path traversal' => [['logo_asset_path' => '../../.env.png']],
    'remote logo' => [['logo_asset_path' => 'http://evil.test/logo.png']],
]);

test('a profile is updated and deleted, and one of another tenant is not reachable', function (): void {
    pdSetUp($this);
    $id = $this->postJson(PD_API.'/letterhead-profiles', pdLetterhead())->assertCreated()->json('data.id');

    $this->putJson(PD_API.'/letterhead-profiles/'.$id, pdLetterhead(['brand_name' => 'Renamed']))->assertOk()->assertJsonPath('data.brand_name', 'Renamed');

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->putJson(PD_API.'/letterhead-profiles/'.$id, pdLetterhead())->assertNotFound();
    $this->deleteJson(PD_API.'/letterhead-profiles/'.$id)->assertNotFound();

    treasuryActAs($this, $this->actor, $this->tenant);
    $this->deleteJson(PD_API.'/letterhead-profiles/'.$id)->assertOk();
    $this->getJson(PD_API.'/letterhead-profiles')->assertOk()->assertJsonCount(0, 'data');
});

test('a template cannot reference the letterhead of another tenant', function (): void {
    pdSetUp($this);
    treasuryActor($this, 'accountant', $this->otherTenant);
    $foreign = $this->postJson(PD_API.'/letterhead-profiles', pdLetterhead())->assertCreated()->json('data.id');

    treasuryActAs($this, $this->actor, $this->tenant);
    $this->postJson(PD_API, pdPayload(['letterhead_profile_id' => $foreign]))->assertNotFound()->assertJsonPath('code', 'letterhead_not_found');
});
