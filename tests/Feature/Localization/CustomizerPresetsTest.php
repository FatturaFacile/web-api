<?php

declare(strict_types=1);

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Event;
use Illuminate\Testing\TestResponse;
use Modules\Platform\Localization\Customizer\Infrastructure\Broadcast\TenantTranslationsBroadcast;

require_once __DIR__.'/CustomizerSupport.php';

beforeEach(function (): void {
    locSetUp($this);
    custSeedDictionary();

    custPreset('TEST_140', [
        'de-CH' => [
            'invoicing.title' => 'Honorarnote',
            'crm.title' => 'Mandanten',
            'statutory.ch.vat_suffix' => 'Steuer',
            'gl.vat_label' => 'Steuerart',
            'unknown.key' => 'Nope',
            'invoicing.greeting' => 'Hallo',
        ],
        'it-CH' => ['invoicing.title' => 'Parcella'],
        'en-US' => ['invoicing.title' => 'Fee note'],
    ]);
});

function custBundleEntries(object $test, string $locale = 'de-CH'): array
{
    return $test->getJson(CUST_BUNDLE_URL.$locale)->assertOk()->json('data.entries');
}

function custApply(object $test, array $body = [], string $code = 'TEST_140'): TestResponse
{
    return $test->postJson(CUST_ADMIN_URL."presets/{$code}/apply", $body);
}

it('lists the presets with the state of the company', function (): void {
    $before = collect($this->getJson(CUST_ADMIN_URL.'presets')->assertOk()->json('data'))->firstWhere('vertical_code', 'TEST_140');

    expect($before['applied'])->toBeFalse()
        ->and($before['key_counts'])->toBe(['de-CH' => 6, 'it-CH' => 1, 'en-US' => 1])
        ->and($before['name_key'])->toBe('I18N_CUSTOMIZER.PRESETS.TEST_140.NAME')
        ->and($before['auto_apply_on_module_activation'])->toBeFalse();

    custApply($this)->assertOk();

    $after = collect($this->getJson(CUST_ADMIN_URL.'presets')->json('data'))->firstWhere('vertical_code', 'TEST_140');

    expect($after['applied'])->toBeTrue()
        ->and($after['application']['applied_keys'])->toBe(4)
        ->and($after['application']['overwrite_manual_overrides'])->toBeFalse()
        ->and($after['application']['outdated'])->toBeFalse();
});

it('applies a preset as a layer below the tenant overrides and records what was applied and skipped', function (): void {
    $response = custApply($this)->assertOk()
        ->assertJsonPath('data.preset', 'TEST_140')
        ->assertJsonPath('data.applied.de-CH', 2)
        ->assertJsonPath('data.applied.it-CH', 1);

    // The keys contain dots: read the skipped map as an array
    expect($response->json('data.skipped')['de-CH'])->toBe([
        'statutory.ch.vat_suffix' => 'fiscal_protected',
        'gl.vat_label' => 'fiscal_acknowledgement_required',
        'unknown.key' => 'unknown_key',
        'invoicing.greeting' => 'invalid_placeholders',
    ])
        ->and($response->json('data.bundles'))->toHaveKeys(['de-CH', 'it-CH', 'en-US']);

    $entries = custBundleEntries($this);

    expect($entries['invoicing.title'])->toBe('Honorarnote')
        ->and($entries['crm.title'])->toBe('Mandanten')
        ->and($entries['statutory.ch.vat_suffix'])->toBe('MWST')
        ->and($entries['gl.vat_label'])->toBe('MWST-Methode')
        ->and(custBundleEntries($this, 'it-CH')['invoicing.title'])->toBe('Parcella')
        ->and(custBundleEntries($this, 'en-US')['invoicing.title'])->toBe('Fee note')
        ->and(DB::table('tenant_translation_overrides')->where('tenant_id', $this->tenant->id)->count())->toBe(0);

    $application = DB::table('tenant_applied_presets')->where('tenant_id', $this->tenant->id)->first();

    expect($application->vertical_code)->toBe('TEST_140')
        ->and(json_decode($application->applied_keys_json, true)['de-CH'])->toBe(['invoicing.title', 'crm.title'])
        ->and($application->rolled_back_at)->toBeNull()
        ->and((string) $application->applied_by_user_id)->toBe((string) $this->owner->id);
});

it('keeps the texts the company customised by hand unless the overwrite is asked', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'crm.title', 'Adressen');

    $response = custApply($this)->assertOk()->assertJsonPath('data.applied.de-CH', 1);

    expect($response->json('data.skipped')['de-CH']['crm.title'])->toBe('manual_override');

    $entries = custBundleEntries($this);

    expect($entries['crm.title'])->toBe('Adressen')
        ->and($entries['invoicing.title'])->toBe('Honorarnote');
});

it('overwrites the manual customisations when asked and remembers them', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'crm.title', 'Adressen');

    custApply($this, ['overwrite_manual_overrides' => true])->assertOk()->assertJsonPath('data.overwritten.de-CH', 1)->assertJsonPath('data.applied.de-CH', 2);

    expect(custBundleEntries($this)['crm.title'])->toBe('Mandanten')
        ->and(custStoredOverride($this->tenant, 'de-CH', 'crm.title'))->toBeNull();

    $application = DB::table('tenant_applied_presets')->where('tenant_id', $this->tenant->id)->first();

    expect((bool) $application->overwrite_manual_overrides)->toBeTrue()
        ->and(json_decode($application->overwritten_overrides_json, true))->toBe(['de-CH' => ['crm.title' => 'Adressen']]);
});

it('accepts the camelCase overwrite flag of the issue', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'crm.title', 'Adressen');

    custApply($this, ['overwriteManualOverrides' => true])->assertOk()->assertJsonPath('data.overwritten.de-CH', 1);
});

it('lets a later manual edit win over the preset', function (): void {
    custApply($this)->assertOk();

    $this->putJson(CUST_ADMIN_URL.'overrides', ['overrides' => [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Rechnung neu']]])->assertOk();

    expect(custBundleEntries($this)['invoicing.title'])->toBe('Rechnung neu');
});

it('rolls a preset back selectively: its keys revert, the later manual edits stay', function (): void {
    custApply($this)->assertOk();

    $this->putJson(CUST_ADMIN_URL.'overrides', ['overrides' => [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Meine Rechnung']]])->assertOk();

    $this->postJson(CUST_ADMIN_URL.'presets/TEST_140/rollback')->assertOk()
        ->assertJsonPath('data.preset', 'TEST_140')
        ->assertJsonPath('data.reverted.de-CH', 2);

    $entries = custBundleEntries($this);

    expect($entries['invoicing.title'])->toBe('Meine Rechnung')
        ->and($entries['crm.title'])->toBe('Kontakte')
        ->and(custBundleEntries($this, 'it-CH')['invoicing.title'])->toBe('Fattura');

    expect(DB::table('tenant_applied_presets')->where('tenant_id', $this->tenant->id)->whereNull('rolled_back_at')->count())->toBe(0);
});

it('restores the manual texts an overwriting application removed, unless the key was edited again', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'crm.title', 'Adressen');
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Faktura');

    custApply($this, ['overwrite_manual_overrides' => true])->assertOk()->assertJsonPath('data.overwritten.de-CH', 2);

    $this->putJson(CUST_ADMIN_URL.'overrides', ['overrides' => [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Faktura neu']]])->assertOk();

    $this->postJson(CUST_ADMIN_URL.'presets/TEST_140/rollback')->assertOk()->assertJsonPath('data.restored.de-CH', 1);

    $entries = custBundleEntries($this);

    expect($entries['crm.title'])->toBe('Adressen')
        ->and($entries['invoicing.title'])->toBe('Faktura neu');
});

it('answers 404 for an unknown preset and for a preset that is not applied', function (): void {
    custApply($this, [], 'NOPE_999')->assertNotFound()->assertJsonPath('success', false);
    $this->postJson(CUST_ADMIN_URL.'presets/NOPE_999/rollback')->assertNotFound();
    $this->postJson(CUST_ADMIN_URL.'presets/TEST_140/rollback')->assertNotFound();
    $this->getJson(CUST_ADMIN_URL.'presets/NOPE_999/preview')->assertNotFound();
});

it('replaces the previous application when a preset is applied again', function (): void {
    custApply($this)->assertOk();
    custApply($this)->assertOk();

    expect(DB::table('tenant_applied_presets')->where('tenant_id', $this->tenant->id)->whereNull('rolled_back_at')->count())->toBe(1)
        ->and(DB::table('tenant_applied_presets')->where('tenant_id', $this->tenant->id)->count())->toBe(2)
        ->and(custBundleEntries($this)['invoicing.title'])->toBe('Honorarnote');
});

it('finds a preset whatever the case of its code', function (): void {
    custApply($this, [], 'test_140')->assertOk()->assertJsonPath('data.preset', 'TEST_140');
});

it('previews the diff of a preset without changing anything', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'crm.title', 'Adressen');

    $rows = collect($this->getJson(CUST_ADMIN_URL.'presets/TEST_140/preview?locale=de-CH')->assertOk()->json('data'))->keyBy('resource_key');

    expect($rows['invoicing.title']['status'])->toBe('will_apply')
        ->and($rows['invoicing.title']['current_value'])->toBe('Rechnung')
        ->and($rows['invoicing.title']['preset_value'])->toBe('Honorarnote')
        ->and($rows['crm.title']['status'])->toBe('manual_override')
        ->and($rows['crm.title']['manual_value'])->toBe('Adressen')
        ->and($rows['statutory.ch.vat_suffix']['status'])->toBe('fiscal_protected')
        ->and($rows['gl.vat_label']['status'])->toBe('fiscal_acknowledgement_required')
        ->and($rows['unknown.key']['status'])->toBe('unknown_key')
        ->and($rows['invoicing.greeting']['status'])->toBe('invalid_placeholders');

    expect(DB::table('tenant_applied_presets')->count())->toBe(0);
});

it('does not apply a preset of one company to another', function (): void {
    custApply($this)->assertOk();

    locActor($this, 'owner', $this->otherTenant);

    expect(custBundleEntries($this)['invoicing.title'])->toBe('Rechnung');
    expect(collect($this->getJson(CUST_ADMIN_URL.'presets')->json('data'))->firstWhere('vertical_code', 'TEST_140')['applied'])->toBeFalse();
});

it('limits the preset actions to the administrators', function (): void {
    locActor($this, 'member');

    custApply($this)->assertForbidden();
    $this->getJson(CUST_ADMIN_URL.'presets')->assertForbidden();
});

it('broadcasts the change of a preset to the tenant channel', function (): void {
    Event::fake([TenantTranslationsBroadcast::class]);

    custApply($this)->assertOk();

    Event::assertDispatched(TenantTranslationsBroadcast::class, fn (TenantTranslationsBroadcast $broadcast): bool => $broadcast->tenantId === $this->tenant->id
        && in_array('de-CH', $broadcast->localeCodes, true)
        && in_array('invoicing.title', $broadcast->updatedKeys, true));
});
