<?php

declare(strict_types=1);

use App\Models\Tenant;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/LocalizationSupport.php';

/**
 * The dictionary of the customizer tests: plain texts, a text with placeholders, a statutory text (locked), a fiscal label
 * (WARN_UI_ONLY) and the five locales served from English, German, French and Italian system rows.
 */
function custSeedDictionary(): void
{
    locSeedDictionary();

    locSystemText('en', 'invoicing.greeting', 'Hello {{customerName}}, you have {count, plural, one {# item} other {# items}}');
    locSystemText('de', 'invoicing.greeting', 'Hallo {{customerName}}, Sie haben {count, plural, one {# Position} other {# Positionen}}');
    locSystemText('fr', 'invoicing.greeting', 'Bonjour {{customerName}}, vous avez {count, plural, one {# article} other {# articles}}');
    locSystemText('it', 'invoicing.greeting', 'Ciao {{customerName}}, hai {count, plural, one {# articolo} other {# articoli}}');
    locSystemText('en', 'crm.status', 'Status');
    locSystemText('it', 'crm.status', 'Stato');
    locSystemText('fr', 'crm.status', 'Statut');
    locSystemText('it', 'invoicing.title', 'Fattura');
    locSystemText('fr', 'invoicing.title', 'Facture');
    locSystemText('it', 'crm.title', 'Contatti');
    locSystemText('en', 'gl.vat_label', 'VAT method');
    locSystemText('de', 'gl.vat_label', 'MWST-Methode');
    locSystemText('it', 'gl.vat_label', 'Metodo IVA');
    locSystemText('fr', 'gl.vat_label', 'Méthode TVA');
    locSystemText('it', 'statutory.ch.vat_suffix', 'IVA', true);
    locSystemText('fr', 'statutory.ch.vat_suffix', 'TVA', true);

    DB::table('translations')->whereNull('tenant_id')->where('key', 'gl.vat_label')->update([
        'protection_mode' => 'WARN_UI_ONLY',
        'protection_reason_key' => 'I18N_CUSTOMIZER.PROTECTION.REASON_FISCAL_LABEL',
    ]);
    DB::table('translations')->whereNull('tenant_id')->where('key', 'statutory.ch.vat_suffix')->update([
        'protection_mode' => 'HARD_BLOCK',
        'protection_reason_key' => 'I18N_CUSTOMIZER.PROTECTION.REASON_STATUTORY',
    ]);
}

/**
 * @param  array<string, array<string, string>>  $dictionaries  locale code => { key => text }
 */
function custPreset(string $code, array $dictionaries, bool $autoApply = false): string
{
    $id = (string) Str::uuid7();
    $json = (string) json_encode($dictionaries, JSON_UNESCAPED_UNICODE);

    DB::table('vertical_terminology_presets')->insert([
        'id' => $id,
        'tenant_id' => null,
        'vertical_code' => $code,
        'name_key' => "I18N_CUSTOMIZER.PRESETS.{$code}.NAME",
        'description_key' => "I18N_CUSTOMIZER.PRESETS.{$code}.DESCRIPTION",
        'locale_dictionaries_json' => $json,
        'auto_apply_on_module_activation' => $autoApply,
        'version_hash' => hash('sha256', $json),
        'created_at' => now(),
        'updated_at' => now(),
    ]);

    return $id;
}

function custOverrideRow(Tenant $tenant, string $locale, string $key, string $value, string $source = 'manual'): void
{
    DB::table('tenant_translation_overrides')->insert([
        'id' => (string) Str::uuid7(),
        'tenant_id' => $tenant->id,
        'locale_code' => $locale,
        'resource_key' => $key,
        'default_system_value' => null,
        'custom_tenant_value' => $value,
        'module_scope' => explode('.', $key, 2)[0],
        'source' => $source,
        'updated_by_user_id' => null,
        'version_hash' => hash('sha256', $tenant->id.$locale.$key.$value),
        'created_at' => now(),
        'updated_at' => now(),
    ]);
}

/**
 * The stored override text of a tenant, or null.
 */
function custStoredOverride(Tenant $tenant, string $locale, string $key): ?string
{
    $value = DB::table('tenant_translation_overrides')->where('tenant_id', $tenant->id)->where('locale_code', $locale)->where('resource_key', $key)->value('custom_tenant_value');

    return $value === null ? null : (string) $value;
}

const CUST_BUNDLE_URL = '/api/v1/i18n/bundles/';
const CUST_ADMIN_URL = '/api/v1/i18n/admin/';
