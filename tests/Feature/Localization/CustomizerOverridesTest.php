<?php

declare(strict_types=1);

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Event;
use Illuminate\Testing\TestResponse;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Events\TenantTranslationUpdatedDomainEvent;
use Modules\Platform\Localization\Customizer\Infrastructure\Broadcast\BroadcastTenantTranslationUpdate;
use Modules\Platform\Localization\Customizer\Infrastructure\Broadcast\TenantTranslationsBroadcast;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\SystemTranslationReader;

require_once __DIR__.'/CustomizerSupport.php';

beforeEach(function (): void {
    locSetUp($this);
    custSeedDictionary();
});

function custUpsert(object $test, array $overrides, array $extra = []): TestResponse
{
    return $test->putJson(CUST_ADMIN_URL.'overrides', ['overrides' => $overrides] + $extra);
}

it('saves overrides across locales in one transaction and keeps the system default as a snapshot', function (): void {
    custUpsert($this, [
        ['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Honorarnote'],
        ['resource_key' => 'invoicing.title', 'locale_code' => 'it-CH', 'value' => 'Parcella'],
        ['resource_key' => 'crm.title', 'locale_code' => 'en-US', 'value' => 'Clients'],
    ])->assertOk()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.saved', 3)
        ->assertJsonPath('data.reset', 0);

    $row = DB::table('tenant_translation_overrides')->where('tenant_id', $this->tenant->id)->where('locale_code', 'de-CH')->where('resource_key', 'invoicing.title')->first();

    expect(custStoredOverride($this->tenant, 'it-CH', 'invoicing.title'))->toBe('Parcella')
        ->and(custStoredOverride($this->tenant, 'en-US', 'crm.title'))->toBe('Clients')
        ->and($row->custom_tenant_value)->toBe('Honorarnote')
        ->and($row->default_system_value)->toBe('Rechnung')
        ->and($row->module_scope)->toBe('invoicing')
        ->and($row->updated_by_user_id)->toBe((string) $this->owner->id)
        ->and($row->version_hash)->toHaveLength(64);

    $bundle = $this->getJson(CUST_BUNDLE_URL.'de-CH')->assertOk()->json('data.entries');

    expect($bundle['invoicing.title'])->toBe('Honorarnote')
        ->and($bundle['crm.title'])->toBe('Kontakte');
    expect($this->getJson(CUST_BUNDLE_URL.'it-CH')->json('data.entries')['invoicing.title'])->toBe('Parcella')
        ->and($this->getJson(CUST_BUNDLE_URL.'en-US')->json('data.entries')['crm.title'])->toBe('Clients');
});

it('invalidates the cached bundle and the legacy dictionary after a save', function (): void {
    $before = $this->getJson(CUST_BUNDLE_URL.'de-CH')->assertOk();
    $oldEtag = $before->headers->get('ETag');

    custUpsert($this, [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Honorarnote']])->assertOk();

    $after = $this->getJson(CUST_BUNDLE_URL.'de-CH', ['If-None-Match' => $oldEtag])->assertOk();

    expect($after->headers->get('ETag'))->not->toBe($oldEtag)
        ->and($after->json('data.version_hash'))->not->toBe($before->json('data.version_hash'));

    $this->getJson('/api/v1/i18n/dictionary?locale=de-CH')->assertOk()->assertJsonPath('data.entries.invoicing.title', 'Honorarnote');

    $row = DB::table('translation_bundle_caches')->where('tenant_id', $this->tenant->id)->where('locale_code', 'de-CH')->first();

    expect($row)->not->toBeNull()
        ->and($row->etag_hash)->toBe($after->json('data.version_hash'))
        ->and($row->last_invalidated_at)->not->toBeNull()
        ->and(json_decode($row->delta_manifest_json, true)['keys'])->toHaveKey('invoicing.title');
});

it('removes an override whose text equals the system default', function (): void {
    custUpsert($this, [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Honorarnote']])->assertOk();
    custUpsert($this, [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Rechnung']])->assertOk()->assertJsonPath('data.reset', 1);

    expect(custStoredOverride($this->tenant, 'de-CH', 'invoicing.title'))->toBeNull();
});

it('refuses a text that loses a placeholder and saves nothing of the batch', function (): void {
    custUpsert($this, [
        ['resource_key' => 'crm.title', 'locale_code' => 'de-CH', 'value' => 'Adressen'],
        ['resource_key' => 'invoicing.greeting', 'locale_code' => 'de-CH', 'value' => 'Hallo'],
    ])->assertStatus(422)
        ->assertJsonPath('success', false)
        ->assertJsonPath('rejected.0.reason', 'invalid_placeholders')
        ->assertJsonFragment(['code' => 'missing_placeholder']);

    expect(custStoredOverride($this->tenant, 'de-CH', 'crm.title'))->toBeNull();
});

it('accepts a reworded text that keeps the placeholders, ICU plural included', function (): void {
    custUpsert($this, [[
        'resource_key' => 'invoicing.greeting',
        'locale_code' => 'de-CH',
        'value' => '{{customerName}}: {count, plural, one {# Dossier} other {# Dossiers}}',
    ]])->assertOk();

    expect($this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.entries')['invoicing.greeting'])->toContain('Dossiers');
});

it('refuses an unknown key, an empty text and an unsupported locale', function (): void {
    custUpsert($this, [['resource_key' => 'nothing.here', 'locale_code' => 'de-CH', 'value' => 'x']])->assertStatus(422)->assertJsonPath('rejected.0.reason', 'unknown_key');
    custUpsert($this, [['resource_key' => 'crm.title', 'locale_code' => 'de-CH', 'value' => '   ']])->assertStatus(422);
    custUpsert($this, [['resource_key' => 'crm.title', 'locale_code' => 'es-ES', 'value' => 'Contactos']])->assertStatus(422);
});

it('blocks a statutory text (HARD_BLOCK) with 403 whatever the acknowledgement', function (): void {
    custUpsert($this, [['resource_key' => 'statutory.ch.vat_suffix', 'locale_code' => 'de-CH', 'value' => 'Steuer']], ['acknowledge_fiscal_warning' => true])
        ->assertForbidden()
        ->assertJsonPath('rejected.0.reason', 'fiscal_protected')
        ->assertJsonPath('rejected.0.fiscal_protection_mode', 'BLOCK');

    expect(custStoredOverride($this->tenant, 'de-CH', 'statutory.ch.vat_suffix'))->toBeNull();
});

it('lets a fiscal label (WARN_UI_ONLY) be customised only after the acknowledgement, and prints keep the system text', function (): void {
    $row = ['resource_key' => 'gl.vat_label', 'locale_code' => 'de-CH', 'value' => 'Steuerverfahren'];

    custUpsert($this, [$row])->assertStatus(422)->assertJsonPath('rejected.0.reason', 'fiscal_acknowledgement_required');
    expect(custStoredOverride($this->tenant, 'de-CH', 'gl.vat_label'))->toBeNull();

    custUpsert($this, [$row], ['acknowledge_fiscal_warning' => true])->assertOk();

    expect($this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.entries')['gl.vat_label'])->toBe('Steuerverfahren')
        ->and(app(SystemTranslationReader::class)->value('gl.vat_label', CustomizerLocale::DeCh))->toBe('MWST-Methode');
});

it('accepts the camelCase flag of the issue', function (): void {
    custUpsert($this, [['resource_key' => 'gl.vat_label', 'locale_code' => 'it-IT', 'value' => 'Regime IVA']], ['acknowledgeFiscalWarning' => true])->assertOk();

    expect(custStoredOverride($this->tenant, 'it-IT', 'gl.vat_label'))->toBe('Regime IVA');
});

it('never serves an override of a statutory key, even if the row exists', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'statutory.ch.vat_suffix', 'Steuer');

    expect($this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.entries')['statutory.ch.vat_suffix'])->toBe('MWST');
});

it('limits the writes to the administrators of the company', function (): void {
    locActor($this, 'member');

    custUpsert($this, [['resource_key' => 'crm.title', 'locale_code' => 'de-CH', 'value' => 'Adressen']])->assertForbidden();
    $this->getJson(CUST_ADMIN_URL.'entries')->assertForbidden();
    $this->deleteJson(CUST_ADMIN_URL.'overrides', ['all' => true])->assertForbidden();

    locActor($this, 'erp_consultant');

    custUpsert($this, [['resource_key' => 'crm.title', 'locale_code' => 'de-CH', 'value' => 'Adressen']])->assertOk();
});

it('isolates the overrides of a company from another one', function (): void {
    custOverrideRow($this->otherTenant, 'de-CH', 'invoicing.title', 'Beta Text');
    custUpsert($this, [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Alfa Text']])->assertOk();

    expect($this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.entries')['invoicing.title'])->toBe('Alfa Text');

    $this->deleteJson(CUST_ADMIN_URL.'overrides', ['all' => true])->assertOk()->assertJsonPath('data.deleted', 1);

    expect(custStoredOverride($this->otherTenant, 'de-CH', 'invoicing.title'))->toBe('Beta Text');

    $this->getJson(CUST_ADMIN_URL.'entries?search=Beta')->assertOk()->assertJsonPath('meta.total', 0);
});

it('does not let a member of one company write into another company', function (): void {
    $this->withHeader('X-Tenant-Id', $this->otherTenant->id);

    custUpsert($this, [['resource_key' => 'crm.title', 'locale_code' => 'de-CH', 'value' => 'Adressen']])->assertForbidden();

    expect(DB::table('tenant_translation_overrides')->where('tenant_id', $this->otherTenant->id)->count())->toBe(0);
});

it('does not serve the overrides of a company to a guest or to a non member', function (): void {
    custUpsert($this, [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Alfa Text']])->assertOk();

    $this->withHeader('X-Tenant-Id', $this->otherTenant->id);

    expect($this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.entries')['invoicing.title'])->toBe('Rechnung');
});

it('resets a single key for one locale or for all of them', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote');
    custOverrideRow($this->tenant, 'it-CH', 'invoicing.title', 'Parcella');
    custOverrideRow($this->tenant, 'en-US', 'invoicing.title', 'Fee note');

    $this->deleteJson(CUST_ADMIN_URL.'overrides', ['keys' => ['invoicing.title'], 'locale_codes' => ['de-CH']])->assertOk()->assertJsonPath('data.deleted', 1);

    expect(custStoredOverride($this->tenant, 'de-CH', 'invoicing.title'))->toBeNull()
        ->and(custStoredOverride($this->tenant, 'it-CH', 'invoicing.title'))->toBe('Parcella');

    $this->deleteJson(CUST_ADMIN_URL.'overrides', ['keys' => ['invoicing.title']])->assertOk()->assertJsonPath('data.deleted', 2);

    expect($this->getJson(CUST_BUNDLE_URL.'it-CH')->json('data.entries')['invoicing.title'])->toBe('Fattura');
});

it('resets a whole module scope', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote');
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.subtitle', 'Honorare');
    custOverrideRow($this->tenant, 'de-CH', 'crm.title', 'Adressen');

    $this->deleteJson(CUST_ADMIN_URL.'overrides', ['module_scope' => 'invoicing'])->assertOk()->assertJsonPath('data.deleted', 2);

    expect(custStoredOverride($this->tenant, 'de-CH', 'crm.title'))->toBe('Adressen')
        ->and(DB::table('tenant_translation_overrides')->where('tenant_id', $this->tenant->id)->count())->toBe(1);
});

it('refuses a reset without keys, module or all', function (): void {
    $this->deleteJson(CUST_ADMIN_URL.'overrides', [])->assertStatus(422);
});

it('broadcasts the change on the private tenant channel and raises the domain event', function (): void {
    Event::fake([TenantTranslationsBroadcast::class, TenantTranslationUpdatedDomainEvent::class]);

    custUpsert($this, [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Honorarnote']])->assertOk();

    $tenantId = $this->tenant->id;

    Event::assertDispatched(TenantTranslationUpdatedDomainEvent::class, fn (TenantTranslationUpdatedDomainEvent $event): bool => $event->tenantId === $tenantId && $event->localeCodes === ['de-CH'] && $event->updatedKeys === ['invoicing.title']);

    // The listener of the domain event is faked with it: the broadcast is exercised through the listener directly.
    $event = new TenantTranslationUpdatedDomainEvent($tenantId, ['de-CH', 'it-CH'], ['invoicing.title'], ['de-CH' => 'h1', 'it-CH' => 'h2'], ['de-CH' => '"h1"', 'it-CH' => '"h2"']);
    app(BroadcastTenantTranslationUpdate::class)->handle($event);

    Event::assertDispatched(TenantTranslationsBroadcast::class, function (TenantTranslationsBroadcast $broadcast) use ($tenantId): bool {
        $payload = $broadcast->broadcastWith();

        return $broadcast->broadcastOn()->name === 'private-tenant.'.$tenantId.'.translations'
            && $broadcast->broadcastAs() === 'translations.updated'
            && $payload['localeCodes'] === ['de-CH', 'it-CH']
            && $payload['updatedKeys'] === ['invoicing.title']
            && $payload['newETag'] === '"h1"'
            && $payload['versionHash'] === 'h1'
            && $payload['etags']['it-CH'] === '"h2"';
    });
});

it('broadcasts after a real save with the new ETag of the bundle', function (): void {
    Event::fake([TenantTranslationsBroadcast::class]);

    custUpsert($this, [['resource_key' => 'invoicing.title', 'locale_code' => 'de-CH', 'value' => 'Honorarnote']])->assertOk();

    $etag = $this->getJson(CUST_BUNDLE_URL.'de-CH')->headers->get('ETag');

    Event::assertDispatched(TenantTranslationsBroadcast::class, fn (TenantTranslationsBroadcast $broadcast): bool => $broadcast->broadcastWith()['newETag'] === $etag && $broadcast->broadcastWith()['localeCodes'] === ['de-CH']);
});

it('lists the dictionary for the explorer with the five locales side by side', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote');

    $response = $this->getJson(CUST_ADMIN_URL.'entries?search=invoicing.title')->assertOk()->assertJsonPath('meta.total', 1);
    $row = $response->json('data.0');

    expect($row['resource_key'])->toBe('invoicing.title')
        ->and($row['module_scope'])->toBe('invoicing')
        ->and(array_keys($row['locales']))->toBe(['it-CH', 'it-IT', 'de-CH', 'fr-CH', 'en-US'])
        ->and($row['locales']['de-CH']['system'])->toBe('Rechnung')
        ->and($row['locales']['de-CH']['custom'])->toBe('Honorarnote')
        ->and($row['locales']['de-CH']['origin'])->toBe('override')
        ->and($row['locales']['it-CH']['origin'])->toBe('system')
        ->and($row['is_overridden'])->toBeTrue();
});

it('filters the explorer by custom text, module, overridden and fiscal protection', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote');

    $this->getJson(CUST_ADMIN_URL.'entries?search=Honorarnote')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(CUST_ADMIN_URL.'entries?module_scope=crm')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(CUST_ADMIN_URL.'entries?overridden_only=1')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(CUST_ADMIN_URL.'entries?overridden_only=1&locale=it-CH')->assertOk()->assertJsonPath('meta.total', 0);

    $fiscal = $this->getJson(CUST_ADMIN_URL.'entries?fiscal_protected=1')->assertOk();

    expect(collect($fiscal->json('data'))->pluck('resource_key')->all())->toContain('statutory.ch.vat_suffix', 'gl.vat_label')
        ->and(collect($fiscal->json('data'))->firstWhere('resource_key', 'gl.vat_label')['protection_mode'])->toBe('WARN')
        ->and(collect($fiscal->json('data'))->firstWhere('resource_key', 'statutory.ch.vat_suffix')['protection_mode'])->toBe('BLOCK');
});

it('reports the placeholders of a key to the editor', function (): void {
    $row = $this->getJson(CUST_ADMIN_URL.'entries?key=invoicing.greeting&locale=de-CH')->assertOk()->json('data.0');

    expect(array_column($row['placeholders'], 'name'))->toBe(['customerName', 'count'])
        ->and(array_keys($row['locales']))->toBe(['de-CH']);
});

it('serves the realtime connection settings with the channel of the company', function (): void {
    $this->getJson('/api/v1/i18n/realtime')->assertOk()
        ->assertJsonPath('data.channel', 'tenant.'.$this->tenant->id.'.translations')
        ->assertJsonPath('data.event', 'translations.updated');
});
