<?php

declare(strict_types=1);
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;

require_once __DIR__.'/CustomizerSupport.php';

beforeEach(function (): void {
    locSetUp($this);
    custSeedDictionary();
});

function custSave(object $test, string $key, string $locale, string $value): void
{
    $test->putJson(CUST_ADMIN_URL.'overrides', ['overrides' => [['resource_key' => $key, 'locale_code' => $locale, 'value' => $value]]])->assertOk();
}

function custReset(object $test, string $key): void
{
    $test->deleteJson(CUST_ADMIN_URL.'overrides', ['keys' => [$key], 'locale_codes' => ['de-CH']])->assertOk();
}

it('serves the bundle in the envelope of the API with the version hash as ETag', function (): void {
    $response = $this->getJson(CUST_BUNDLE_URL.'de-CH')->assertOk()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.locale', 'de-CH')
        ->assertJsonPath('data.mode', 'full')
        ->assertJsonPath('data.full_resync_required', false)
        ->assertHeader('ETag');

    $hash = $response->json('data.version_hash');

    expect($response->headers->get('ETag'))->toBe('"'.$hash.'"')
        ->and($response->headers->get('Cache-Control'))->toContain('no-cache')
        ->and($response->headers->get('Vary'))->toContain('X-Tenant-Id')
        ->and($response->json('data.entries')['invoicing.title'])->toBe('Rechnung')
        ->and($response->json('data.entries')['invoicing.subtitle'])->toBe('Sales invoices')
        ->and($response->json('data.entries')['statutory.ch.vat_suffix'])->toBe('MWST');
});

it('answers 304 Not Modified when the client holds the current version', function (): void {
    $etag = $this->getJson(CUST_BUNDLE_URL.'de-CH')->headers->get('ETag');

    $this->getJson(CUST_BUNDLE_URL.'de-CH', ['If-None-Match' => $etag])->assertStatus(304)->assertHeader('ETag', $etag);
    $this->getJson(CUST_BUNDLE_URL.'de-CH', ['If-None-Match' => 'W/'.$etag])->assertStatus(304);
    $this->getJson(CUST_BUNDLE_URL.'de-CH', ['If-None-Match' => '"stale"'])->assertOk();
});

it('answers 304 after a change only for the new ETag', function (): void {
    $old = $this->getJson(CUST_BUNDLE_URL.'de-CH')->headers->get('ETag');

    custSave($this, 'invoicing.title', 'de-CH', 'Honorarnote');

    $new = $this->getJson(CUST_BUNDLE_URL.'de-CH', ['If-None-Match' => $old])->assertOk()->headers->get('ETag');

    $this->getJson(CUST_BUNDLE_URL.'de-CH', ['If-None-Match' => $new])->assertStatus(304);
});

it('accepts en-US, the neutral en and the underscore form, and refuses an unknown locale', function (): void {
    expect($this->getJson(CUST_BUNDLE_URL.'en-US')->assertOk()->json('data.locale'))->toBe('en-US')
        ->and($this->getJson(CUST_BUNDLE_URL.'en')->assertOk()->json('data.locale'))->toBe('en-US')
        ->and($this->getJson(CUST_BUNDLE_URL.'DE_ch')->assertOk()->json('data.locale'))->toBe('de-CH');

    $this->getJson(CUST_BUNDLE_URL.'es-ES')->assertNotFound()->assertJsonPath('success', false);
});

it('serves a plain language through the dictionary of the engine with the same ETag contract', function (): void {
    locText($this->tenant->id, 'de', 'crm.title', 'Adressen (Sprache)');

    $response = $this->getJson(CUST_BUNDLE_URL.'de')->assertOk()->assertJsonPath('data.locale', 'de');

    expect($response->json('data.entries')['crm.title'])->toBe('Adressen (Sprache)');

    $this->getJson(CUST_BUNDLE_URL.'de', ['If-None-Match' => $response->headers->get('ETag')])->assertStatus(304);
});

it('serves the system texts only, publicly cacheable, to a guest and to a non member', function (): void {
    custSave($this, 'invoicing.title', 'de-CH', 'Honorarnote');

    $this->withHeader('X-Tenant-Id', $this->otherTenant->id);
    $response = $this->getJson(CUST_BUNDLE_URL.'de-CH')->assertOk();

    expect($response->json('data.entries')['invoicing.title'])->toBe('Rechnung')
        ->and($response->headers->get('Cache-Control'))->toContain('max-age=300')
        ->and($response->headers->get('Cache-Control'))->toContain('public');
});

it('layers the regional spelling: de-CH has no sharp s while de keeps it', function (): void {
    locSystemText('de', 'crm.street', 'Straße');

    expect($this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.entries')['crm.street'])->toBe('Strasse')
        ->and($this->getJson(CUST_BUNDLE_URL.'de')->json('data.entries')['crm.street'])->toBe('Straße');
});

it('serves the delta since the version the client holds: added, updated and deleted', function (): void {
    $v0 = $this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.version_hash');

    custSave($this, 'invoicing.title', 'de-CH', 'Honorarnote');
    $v1 = $this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.version_hash');

    $delta = $this->getJson(CUST_BUNDLE_URL.'de-CH?since_version='.$v0)->assertOk()
        ->assertJsonPath('data.mode', 'delta')
        ->assertJsonPath('data.current_version_hash', $v1);

    expect($delta->json('data.added'))->toBe(['invoicing.title' => 'Honorarnote'])
        ->and($delta->json('data.updated'))->toBe([])
        ->and($delta->json('data.deleted'))->toBe([])
        ->and($delta->json())->not->toHaveKey('data.entries');

    custSave($this, 'crm.title', 'de-CH', 'Adressen');
    $v2 = $this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.version_hash');

    expect($this->getJson(CUST_BUNDLE_URL.'de-CH?since_version='.$v1)->json('data.added'))->toBe(['crm.title' => 'Adressen']);

    custSave($this, 'invoicing.title', 'de-CH', 'Honorarnote neu');
    $v3 = $this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.version_hash');

    $updated = $this->getJson(CUST_BUNDLE_URL.'de-CH?since_version='.$v2)->json('data');

    expect($updated['updated'])->toBe(['invoicing.title' => 'Honorarnote neu'])
        ->and($updated['added'])->toBe([]);

    custReset($this, 'crm.title');

    $deleted = $this->getJson(CUST_BUNDLE_URL.'de-CH?since_version='.$v3)->json('data');

    expect($deleted['deleted'])->toBe(['crm.title'])
        ->and($deleted['added'])->toBe([]);

    // Everything since the very first version in one answer
    $all = $this->getJson(CUST_BUNDLE_URL.'de-CH?since_version='.$v0)->json('data');

    expect($all['added'])->toBe(['invoicing.title' => 'Honorarnote neu'])
        ->and($all['deleted'])->toBe([]);
});

it('answers an empty delta for the current version', function (): void {
    custSave($this, 'invoicing.title', 'de-CH', 'Honorarnote');
    $current = $this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.version_hash');

    $data = $this->getJson(CUST_BUNDLE_URL.'de-CH?since_version='.$current)->assertOk()->json('data');

    expect($data['mode'])->toBe('delta')
        ->and($data['added'])->toBe([])
        ->and($data['updated'])->toBe([])
        ->and($data['deleted'])->toBe([]);
});

it('asks for a full resync when the version is unknown', function (): void {
    $response = $this->getJson(CUST_BUNDLE_URL.'de-CH?since_version=never-seen')->assertOk()
        ->assertJsonPath('data.mode', 'full')
        ->assertJsonPath('data.full_resync_required', true);

    expect($response->json('data.entries'))->toHaveKey('invoicing.title');
});

it('asks for a full resync when the system dictionary changed after the version of the client', function (): void {
    $v0 = $this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.version_hash');

    locSystemText('de', 'crm.new_key', 'Neu');
    app(DictionaryCache::class)->flushSystem();

    $this->getJson(CUST_BUNDLE_URL.'de-CH?since_version='.$v0)->assertOk()->assertJsonPath('data.full_resync_required', true);
});

it('serves a delta by timestamp', function (): void {
    $this->getJson(CUST_BUNDLE_URL.'de-CH')->assertOk();
    custSave($this, 'invoicing.title', 'de-CH', 'Honorarnote');

    $future = $this->getJson(CUST_BUNDLE_URL.'de-CH?since_timestamp='.(time() + 3600))->assertOk()->json('data');
    $ancient = $this->getJson(CUST_BUNDLE_URL.'de-CH?since_timestamp='.(time() - 86400 * 365))->assertOk()->json('data');
    $iso = $this->getJson(CUST_BUNDLE_URL.'de-CH?since_timestamp='.urlencode(now()->addHour()->toIso8601String()))->assertOk()->json('data');

    expect($future['mode'])->toBe('delta')
        ->and($future['added'])->toBe([])
        ->and($ancient['full_resync_required'])->toBeTrue()
        ->and($iso['mode'])->toBe('delta');
});

it('serves the metadata of the customised and protected texts to the administrators', function (): void {
    custSave($this, 'invoicing.title', 'de-CH', 'Honorarnote');

    $metadata = $this->getJson(CUST_BUNDLE_URL.'de-CH?include_metadata=true')->assertOk()
        ->assertHeader('Cache-Control')
        ->json('data.metadata');

    expect($metadata['invoicing.title'])->toMatchArray([
        'defaultSystemValue' => 'Rechnung',
        'customTenantValue' => 'Honorarnote',
        'isOverridden' => true,
        'origin' => 'override',
        'isFiscalProtected' => false,
        'protectionMode' => null,
        'moduleScope' => 'invoicing',
    ])
        ->and($metadata['gl.vat_label']['protectionMode'])->toBe('WARN')
        ->and($metadata['gl.vat_label']['isOverridden'])->toBeFalse()
        ->and($metadata['gl.vat_label']['isFiscalProtected'])->toBeTrue()
        ->and($metadata['statutory.ch.vat_suffix']['protectionMode'])->toBe('BLOCK')
        ->and($metadata['statutory.ch.vat_suffix']['protectionReasonKey'])->toBe('I18N_CUSTOMIZER.PROTECTION.REASON_STATUTORY')
        ->and($metadata)->not->toHaveKey('crm.title');
});

it('lists the placeholders of a customised text in the metadata', function (): void {
    custSave($this, 'invoicing.greeting', 'de-CH', '{{customerName}}: {count, plural, one {# Dossier} other {# Dossiers}}');

    $metadata = $this->getJson(CUST_BUNDLE_URL.'de-CH?include_metadata=true')->json('data.metadata');

    expect($metadata['invoicing.greeting']['placeholders'])->toHaveCount(2)
        ->and($metadata['invoicing.greeting']['placeholders'][0])->toBe('{{customerName}}');
});

it('refuses the metadata to a member who is not an administrator and to a guest', function (): void {
    locActor($this, 'member');

    $this->getJson(CUST_BUNDLE_URL.'de-CH?include_metadata=true')->assertForbidden();

    $this->withHeader('X-Tenant-Id', $this->otherTenant->id);

    $this->getJson(CUST_BUNDLE_URL.'de-CH?include_metadata=true')->assertForbidden();
});
