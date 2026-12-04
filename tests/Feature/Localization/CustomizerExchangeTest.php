<?php

declare(strict_types=1);

use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Testing\TestResponse;

require_once __DIR__.'/CustomizerSupport.php';

beforeEach(function (): void {
    locSetUp($this);
    custSeedDictionary();
});

function custImport(object $test, string $name, string $content, array $extra = [], string $url = CUST_ADMIN_URL.'import'): TestResponse
{
    return $test->post($url, ['file' => UploadedFile::fake()->createWithContent($name, $content)] + $extra, ['Accept' => 'application/json']);
}

function custImportJson(array $rows): string
{
    return (string) json_encode($rows, JSON_UNESCAPED_UNICODE);
}

function custMixedRows(): array
{
    return [
        ['locale_code' => 'de-CH', 'resource_key' => 'invoicing.title', 'value' => 'Honorarnote'],
        ['locale_code' => 'de-CH', 'resource_key' => 'invoicing.greeting', 'value' => 'Hallo'],
        ['locale_code' => 'de-CH', 'resource_key' => 'statutory.ch.vat_suffix', 'value' => 'Steuer'],
        ['locale_code' => 'de-CH', 'resource_key' => 'gl.vat_label', 'value' => 'Steuerart'],
        ['locale_code' => 'de-CH', 'resource_key' => 'nothing.here', 'value' => 'x'],
        ['locale_code' => 'es-ES', 'resource_key' => 'crm.title', 'value' => 'Contactos'],
        ['locale_code' => 'it-CH', 'resource_key' => 'crm.title', 'value' => 'Rubrica'],
    ];
}

it('exports the overrides as JSON with the system default as source', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote');
    DB::table('tenant_translation_overrides')->where('resource_key', 'invoicing.title')->update(['default_system_value' => 'Rechnung']);
    custOverrideRow($this->tenant, 'it-CH', 'crm.title', 'Rubrica');
    custOverrideRow($this->otherTenant, 'de-CH', 'crm.title', 'Beta');

    $response = $this->get(CUST_ADMIN_URL.'export?format=json', ['Accept' => 'application/json'])->assertOk()->assertHeader('Content-Disposition');
    $data = json_decode($response->getContent(), true);

    expect($response->headers->get('Content-Type'))->toContain('application/json')
        ->and($data['tenant_id'])->toBe($this->tenant->id)
        ->and($data['locales']['de-CH']['invoicing.title']['target'])->toBe('Honorarnote')
        ->and($data['locales']['de-CH']['invoicing.title']['source'])->toBe('Rechnung')
        ->and($data['locales']['it-CH']['crm.title']['target'])->toBe('Rubrica')
        ->and(json_encode($data))->not->toContain('Beta');
});

it('filters the export by locale and module', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote');
    custOverrideRow($this->tenant, 'it-CH', 'invoicing.title', 'Parcella');
    custOverrideRow($this->tenant, 'de-CH', 'crm.title', 'Adressen');

    $byLocale = json_decode($this->get(CUST_ADMIN_URL.'export?format=json&locale=de-CH')->getContent(), true);
    $byModule = json_decode($this->get(CUST_ADMIN_URL.'export?format=json&module=crm')->getContent(), true);

    expect(array_keys($byLocale['locales']))->toBe(['de-CH'])
        ->and(array_keys($byLocale['locales']['de-CH']))->toBe(['crm.title', 'invoicing.title'])
        ->and(array_keys($byModule['locales']))->toBe(['de-CH'])
        ->and(array_keys($byModule['locales']['de-CH']))->toBe(['crm.title']);
});

it('exports a CSV in UTF-8 with a byte order mark for Excel', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote für "Kunden", ä');

    $content = $this->get(CUST_ADMIN_URL.'export?format=csv')->assertOk()->getContent();

    expect(str_starts_with($content, "\xEF\xBB\xBF"))->toBeTrue()
        ->and($content)->toContain('locale,key,module,source,target')
        ->and($content)->toContain('"Honorarnote für ""Kunden"", ä"');
});

it('exports XLIFF 1.2 with the system default as source and the company text as target', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote & Co');
    DB::table('tenant_translation_overrides')->update(['default_system_value' => 'Rechnung']);
    custOverrideRow($this->tenant, 'it-CH', 'crm.title', 'Rubrica');

    $xml = $this->get(CUST_ADMIN_URL.'export?format=xliff')->assertOk()->getContent();
    $document = new DOMDocument;

    expect($document->loadXML($xml))->toBeTrue()
        ->and($document->documentElement->getAttribute('version'))->toBe('1.2');

    $files = $document->getElementsByTagName('file');
    $targets = [];

    foreach ($files as $file) {
        $targets[$file->getAttribute('target-language')] = $file;
    }

    $unit = $targets['de-CH']->getElementsByTagName('trans-unit')->item(0);

    expect(array_keys($targets))->toBe(['de-CH', 'it-CH'])
        ->and($targets['de-CH']->getAttribute('source-language'))->toBe('en-US')
        ->and($unit->getAttribute('id'))->toBe('invoicing.title')
        ->and($unit->getElementsByTagName('source')->item(0)->textContent)->toBe('Rechnung')
        ->and($unit->getElementsByTagName('target')->item(0)->textContent)->toBe('Honorarnote & Co');
});

it('exports XLIFF 2.0 for one locale and asks for the locale', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote');

    $this->get(CUST_ADMIN_URL.'export?format=xliff&xliff_version=2.0', ['Accept' => 'application/json'])->assertStatus(422);

    $xml = $this->get(CUST_ADMIN_URL.'export?format=xliff&xliff_version=2.0&locale=de-CH')->assertOk()->getContent();
    $document = new DOMDocument;
    $document->loadXML($xml);

    expect($document->documentElement->getAttribute('version'))->toBe('2.0')
        ->and($document->documentElement->getAttribute('trgLang'))->toBe('de-CH')
        ->and($document->documentElement->getAttribute('srcLang'))->toBe('en-US')
        ->and($document->getElementsByTagName('unit')->item(0)->getAttribute('id'))->toBe('invoicing.title');
});

it('exports the whole dictionary with scope all, for a translator', function (): void {
    $data = json_decode($this->get(CUST_ADMIN_URL.'export?format=json&scope=all&locale=de-CH')->getContent(), true);

    expect($data['locales']['de-CH']['invoicing.title'])->toMatchArray(['source' => 'Rechnung', 'target' => 'Rechnung', 'module' => 'invoicing'])
        ->and($data['locales']['de-CH'])->toHaveKey('crm.title');
});

it('refuses an unknown export format and a non administrator', function (): void {
    $this->get(CUST_ADMIN_URL.'export?format=pdf', ['Accept' => 'application/json'])->assertStatus(422);

    locActor($this, 'member');

    $this->get(CUST_ADMIN_URL.'export?format=json', ['Accept' => 'application/json'])->assertForbidden();
});

it('serves the export and the import also at the paths of the issue', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote');

    $this->get('/api/v1/i18n/overrides/export?format=csv')->assertOk();

    custImport($this, 'rows.json', custImportJson([['locale_code' => 'de-CH', 'resource_key' => 'crm.title', 'value' => 'Adressen']]), ['dry_run' => false], '/api/v1/i18n/overrides/import')->assertOk();

    expect(custStoredOverride($this->tenant, 'de-CH', 'crm.title'))->toBe('Adressen');
});

it('previews an import without writing: valid rows, fiscal warnings and rejected rows with their reasons', function (): void {
    $response = custImport($this, 'rows.json', custImportJson(custMixedRows()))->assertOk()
        ->assertJsonPath('data.dry_run', true)
        ->assertJsonPath('data.summary.total', 7)
        ->assertJsonPath('data.summary.valid', 2)
        ->assertJsonPath('data.summary.warnings', 1)
        ->assertJsonPath('data.summary.rejected', 4)
        ->assertJsonPath('data.summary.applied', 0);

    $reasons = collect($response->json('data.rejected'))->pluck('reason', 'resource_key')->all();
    $warning = $response->json('data.warnings.0');

    expect($reasons)->toMatchArray([
        'invoicing.greeting' => 'invalid_placeholders',
        'statutory.ch.vat_suffix' => 'fiscal_protected',
        'nothing.here' => 'unknown_key',
        'crm.title' => 'unsupported_locale',
    ])
        ->and($warning['resource_key'])->toBe('gl.vat_label')
        ->and($warning['reason'])->toBe('fiscal_acknowledgement_required')
        ->and($warning['will_apply'])->toBeFalse()
        ->and(collect($response->json('data.valid'))->pluck('resource_key')->all())->toBe(['invoicing.title', 'crm.title'])
        ->and(DB::table('tenant_translation_overrides')->count())->toBe(0);
});

it('commits the valid rows atomically and reports the rejected ones', function (): void {
    $response = custImport($this, 'rows.json', custImportJson(custMixedRows()), ['dry_run' => '0'])->assertOk()
        ->assertJsonPath('data.dry_run', false)
        ->assertJsonPath('data.summary.applied', 2);

    expect(custStoredOverride($this->tenant, 'de-CH', 'invoicing.title'))->toBe('Honorarnote')
        ->and(custStoredOverride($this->tenant, 'it-CH', 'crm.title'))->toBe('Rubrica')
        ->and(custStoredOverride($this->tenant, 'de-CH', 'gl.vat_label'))->toBeNull()
        ->and(custStoredOverride($this->tenant, 'de-CH', 'statutory.ch.vat_suffix'))->toBeNull()
        ->and(DB::table('tenant_translation_overrides')->where('tenant_id', $this->tenant->id)->value('source'))->toBe('import')
        ->and($response->json('data.bundles'))->toHaveKeys(['de-CH', 'it-CH']);

    expect($this->getJson(CUST_BUNDLE_URL.'de-CH')->json('data.entries')['invoicing.title'])->toBe('Honorarnote');
});

it('applies an acknowledged fiscal label but never a statutory text', function (): void {
    custImport($this, 'rows.json', custImportJson(custMixedRows()), ['dry_run' => '0', 'acknowledge_fiscal_warning' => '1'])->assertOk()
        ->assertJsonPath('data.summary.applied', 3);

    expect(custStoredOverride($this->tenant, 'de-CH', 'gl.vat_label'))->toBe('Steuerart')
        ->and(custStoredOverride($this->tenant, 'de-CH', 'statutory.ch.vat_suffix'))->toBeNull();
});

it('refuses the whole import in strict mode when a row is rejected', function (): void {
    custImport($this, 'rows.json', custImportJson(custMixedRows()), ['dry_run' => '0', 'strict' => '1'])->assertStatus(422)->assertJsonStructure(['rejected']);

    expect(DB::table('tenant_translation_overrides')->count())->toBe(0);
});

it('lets a later row win over an earlier one for the same locale and key', function (): void {
    custImport($this, 'rows.json', custImportJson([
        ['locale_code' => 'de-CH', 'resource_key' => 'crm.title', 'value' => 'Erste'],
        ['locale_code' => 'de-CH', 'resource_key' => 'crm.title', 'value' => 'Zweite'],
    ]), ['dry_run' => '0'])->assertOk()->assertJsonPath('data.summary.total', 1);

    expect(custStoredOverride($this->tenant, 'de-CH', 'crm.title'))->toBe('Zweite');
});

it('imports the JSON of the export shape', function (): void {
    $json = (string) json_encode(['locales' => ['de-CH' => ['crm.title' => ['source' => 'Kontakte', 'target' => 'Adressen']], 'en-US' => ['crm.title' => 'Clients']]]);

    custImport($this, 'export.json', $json, ['dry_run' => '0'])->assertOk()->assertJsonPath('data.summary.applied', 2);

    expect(custStoredOverride($this->tenant, 'de-CH', 'crm.title'))->toBe('Adressen')
        ->and(custStoredOverride($this->tenant, 'en-US', 'crm.title'))->toBe('Clients');
});

it('imports a CSV, comma or semicolon separated, with or without a byte order mark', function (): void {
    custImport($this, 'rows.csv', "\xEF\xBB\xBFlocale,key,target\nde-CH,crm.title,Adressen\n", ['dry_run' => '0'])->assertOk()->assertJsonPath('data.summary.applied', 1);
    custImport($this, 'rows.csv', "locale;key;target\nit-CH;crm.title;\"Rubrica; nuova\"\n", ['dry_run' => '0'])->assertOk()->assertJsonPath('data.summary.applied', 1);

    expect(custStoredOverride($this->tenant, 'de-CH', 'crm.title'))->toBe('Adressen')
        ->and(custStoredOverride($this->tenant, 'it-CH', 'crm.title'))->toBe('Rubrica; nuova');
});

it('imports XLIFF 1.2 and 2.0', function (): void {
    $xliff12 = '<?xml version="1.0" encoding="UTF-8"?><xliff version="1.2" xmlns="urn:oasis:names:tc:xliff:document:1.2"><file original="x" datatype="plaintext" source-language="en-US" target-language="de-CH"><body><trans-unit id="crm.title"><source>Kontakte</source><target>Adressen</target></trans-unit></body></file></xliff>';
    $xliff20 = '<?xml version="1.0" encoding="UTF-8"?><xliff version="2.0" xmlns="urn:oasis:names:tc:xliff:document:2.0" srcLang="en-US" trgLang="it-CH"><file id="f"><unit id="crm.title"><segment><source>Contatti</source><target>Rubrica</target></segment></unit></file></xliff>';

    custImport($this, 'a.xlf', $xliff12, ['dry_run' => '0'])->assertOk()->assertJsonPath('data.summary.applied', 1);
    custImport($this, 'b.xlf', $xliff20, ['dry_run' => '0'])->assertOk()->assertJsonPath('data.summary.applied', 1);

    expect(custStoredOverride($this->tenant, 'de-CH', 'crm.title'))->toBe('Adressen')
        ->and(custStoredOverride($this->tenant, 'it-CH', 'crm.title'))->toBe('Rubrica');
});

it('round-trips an export through an import without changing anything', function (): void {
    custOverrideRow($this->tenant, 'de-CH', 'invoicing.title', 'Honorarnote');

    $json = $this->get(CUST_ADMIN_URL.'export?format=json')->getContent();

    custImport($this, 'export.json', $json, ['dry_run' => '0'])->assertOk()->assertJsonPath('data.summary.applied', 0);

    expect(custStoredOverride($this->tenant, 'de-CH', 'invoicing.title'))->toBe('Honorarnote');
});

it('refuses a file it cannot read', function (): void {
    custImport($this, 'broken.json', '{not json')->assertStatus(422)->assertJsonPath('reason', 'malformed_json');
    custImport($this, 'broken.xlf', '<xliff><file')->assertStatus(422)->assertJsonPath('reason', 'malformed_xml');
    custImport($this, 'columns.csv', "a,b\n1,2\n")->assertStatus(422)->assertJsonPath('reason', 'missing_columns');
});

it('refuses an XLIFF with a document type declaration (entity expansion)', function (): void {
    $xml = '<?xml version="1.0"?><!DOCTYPE xliff [<!ENTITY x "boom">]><xliff version="1.2"><file target-language="de-CH"><body><trans-unit id="crm.title"><target>&x;</target></trans-unit></body></file></xliff>';

    custImport($this, 'evil.xlf', $xml)->assertStatus(422)->assertJsonPath('reason', 'doctype_not_allowed');
});

it('does not import into another company and limits the import to administrators', function (): void {
    custOverrideRow($this->otherTenant, 'de-CH', 'crm.title', 'Beta');

    custImport($this, 'rows.json', custImportJson([['locale_code' => 'de-CH', 'resource_key' => 'crm.title', 'value' => 'Alfa']]), ['dry_run' => '0'])->assertOk();

    expect(custStoredOverride($this->otherTenant, 'de-CH', 'crm.title'))->toBe('Beta')
        ->and(custStoredOverride($this->tenant, 'de-CH', 'crm.title'))->toBe('Alfa');

    locActor($this, 'member');

    custImport($this, 'rows.json', custImportJson([['locale_code' => 'de-CH', 'resource_key' => 'crm.title', 'value' => 'Neu']]))->assertForbidden();
});
