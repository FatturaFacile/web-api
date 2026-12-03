<?php

declare(strict_types=1);

use Database\Seeders\CustomFieldsPrintTemplateSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\CustomFields\Application\Print\PrintTemplateResolver;
use Modules\CustomFields\Models\PrintTemplate;

require_once __DIR__.'/CustomFieldsSupport.php';

uses(RefreshDatabase::class);

test('the system templates are seeded once, read only and visible to every company', function (): void {
    cfSetUp($this);
    (new CustomFieldsPrintTemplateSeeder)->run();

    $templates = $this->getJson(CF_API.'/print-templates')->assertOk()->json('data');
    $codes = collect($templates)->where('is_system', true)->pluck('code')->all();

    expect($codes)->toEqualCanonicalizing(['standard-clean-invoice', 'modern-branded-qr-invoice', 'standard-quote', 'standard-delivery-note'])
        ->and(DB::table('print_templates')->whereNull('tenant_id')->count())->toBe(4);

    $system = collect($templates)->firstWhere('code', 'standard-clean-invoice');

    $this->putJson(CF_API.'/print-templates/'.$system['id'], cfTemplatePayload())->assertUnprocessable()->assertJsonValidationErrors(['template']);
    $this->deleteJson(CF_API.'/print-templates/'.$system['id'])->assertUnprocessable();

    treasuryActor($this, 'admin', $this->otherTenant);
    expect(collect($this->getJson(CF_API.'/print-templates')->assertOk()->json('data'))->where('is_system', true))->toHaveCount(4);
});

test('the modern system invoice carries the Swiss QR bill block and a google font', function (): void {
    cfSetUp($this);

    $template = PrintTemplate::query()->where('code', 'modern-branded-qr-invoice')->firstOrFail();

    expect(collect($template->blocks)->pluck('type')->all())->toContain('swiss_qr_bill')
        ->and($template->fonts['source'] ?? null)->toBe('google');
});

test('a template is created, edited with a new version, duplicated and deleted', function (): void {
    cfSetUp($this);

    $created = $this->postJson(CF_API.'/print-templates', cfTemplatePayload(['name' => 'Fattura premium', 'brand' => 'Premium', 'language' => 'it']))
        ->assertCreated()
        ->assertJsonPath('data.is_system', false)
        ->assertJsonPath('data.version', 1)
        ->assertJsonPath('data.code', 'fattura-premium')
        ->json('data');

    $this->putJson(CF_API.'/print-templates/'.$created['id'], cfTemplatePayload(['name' => 'Fattura premium v2', 'page_format' => 'A5', 'orientation' => 'landscape']))
        ->assertOk()
        ->assertJsonPath('data.version', 2)
        ->assertJsonPath('data.page_format', 'A5')
        ->assertJsonPath('data.orientation', 'landscape')
        ->assertJsonPath('data.code', 'fattura-premium');

    $copy = $this->postJson(CF_API.'/print-templates/'.$created['id'].'/duplicate')->assertCreated()->json('data');

    expect($copy['id'])->not->toBe($created['id'])
        ->and($copy['code'])->not->toBe($created['code'])
        ->and($copy['is_default'])->toBeFalse()
        ->and($copy['is_system'])->toBeFalse();

    $this->deleteJson(CF_API.'/print-templates/'.$copy['id'])->assertOk();
    $this->getJson(CF_API.'/print-templates/'.$copy['id'])->assertNotFound();
});

test('the template payload is validated: blocks, colours, fonts and page setup', function (): void {
    cfSetUp($this);

    $this->postJson(CF_API.'/print-templates', cfTemplatePayload(['blocks' => [['id' => 'x', 'type' => 'shell_exec']]]))->assertUnprocessable()->assertJsonValidationErrors(['blocks.0.type']);
    $this->postJson(CF_API.'/print-templates', cfTemplatePayload(['palette' => ['primary' => 'red']]))->assertUnprocessable()->assertJsonValidationErrors(['palette.primary']);
    $this->postJson(CF_API.'/print-templates', cfTemplatePayload(['fonts' => ['body' => 'Arial;}</style><script>', 'source' => 'system']]))->assertUnprocessable()->assertJsonValidationErrors(['fonts.body']);
    $this->postJson(CF_API.'/print-templates', cfTemplatePayload(['page_format' => 'B7']))->assertUnprocessable()->assertJsonValidationErrors(['page_format']);
    $this->postJson(CF_API.'/print-templates', cfTemplatePayload(['margins' => ['top' => 500]]))->assertUnprocessable()->assertJsonValidationErrors(['margins.top']);
    $this->postJson(CF_API.'/print-templates', cfTemplatePayload(['document_type' => 'receipt']))->assertUnprocessable()->assertJsonValidationErrors(['document_type']);
    $this->postJson(CF_API.'/print-templates', cfTemplatePayload(['blocks' => []]))->assertUnprocessable();
});

test('only one template is the default for a document type, language, brand and product line', function (): void {
    cfSetUp($this);

    $first = cfCreateTemplate($this, ['name' => 'First', 'language' => 'it', 'is_default' => true]);
    $second = cfCreateTemplate($this, ['name' => 'Second', 'language' => 'it']);
    $otherLanguage = cfCreateTemplate($this, ['name' => 'Deutsch', 'language' => 'de', 'is_default' => true]);

    $this->postJson(CF_API.'/print-templates/'.$second['id'].'/default')->assertOk()->assertJsonPath('data.is_default', true);

    expect(PrintTemplate::query()->find($first['id'])->is_default)->toBeFalse()
        ->and(PrintTemplate::query()->find($second['id'])->is_default)->toBeTrue()
        ->and(PrintTemplate::query()->find($otherLanguage['id'])->is_default)->toBeTrue();
});

test('the template of a document is resolved by brand, product line and language with the default as tie breaker', function (): void {
    cfSetUp($this);
    $resolver = app(PrintTemplateResolver::class);

    $generic = cfCreateTemplate($this, ['name' => 'Generic', 'is_default' => true]);
    $italian = cfCreateTemplate($this, ['name' => 'Italian', 'language' => 'it']);
    $brand = cfCreateTemplate($this, ['name' => 'Brand', 'brand' => 'Alpine']);
    $brandItalian = cfCreateTemplate($this, ['name' => 'Brand italian', 'brand' => 'Alpine', 'language' => 'it']);
    cfCreateTemplate($this, ['name' => 'Quote only', 'document_type' => 'quote']);

    expect($resolver->resolve('invoice', 'de')?->id)->toBe($generic['id'])
        ->and($resolver->resolve('invoice', 'it')?->id)->toBe($italian['id'])
        ->and($resolver->resolve('invoice', 'de', 'Alpine')?->id)->toBe($brand['id'])
        ->and($resolver->resolve('invoice', 'it', 'Alpine')?->id)->toBe($brandItalian['id'])
        // A template tied to another brand never applies.
        ->and($resolver->resolve('invoice', 'it', 'Other brand')?->id)->toBe($italian['id'])
        ->and($resolver->resolve('quote', 'it')?->name)->toBe('Quote only');
});

test('inactive templates are never resolved and templates of other companies are invisible', function (): void {
    cfSetUp($this);
    $template = cfCreateTemplate($this, ['name' => 'Mine', 'language' => 'fr']);
    $resolver = app(PrintTemplateResolver::class);

    $this->putJson(CF_API.'/print-templates/'.$template['id'], cfTemplatePayload(['name' => 'Mine', 'language' => 'fr', 'is_active' => false]))->assertOk();
    expect($resolver->resolve('invoice', 'fr', null, null, false))->toBeNull();

    treasuryActor($this, 'admin', $this->otherTenant);
    $this->getJson(CF_API.'/print-templates/'.$template['id'])->assertNotFound();
    $this->putJson(CF_API.'/print-templates/'.$template['id'], cfTemplatePayload())->assertNotFound();
    expect(collect($this->getJson(CF_API.'/print-templates')->json('data'))->where('is_system', false))->toBeEmpty();
});

test('a template exports as a versioned envelope and imports into another company', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'cost_centre']);
    $template = cfCreateTemplate($this, [
        'name' => 'Portable',
        'blocks' => [
            ['id' => 'c1', 'type' => 'customer_details', 'props' => ['custom_fields' => ['cost_centre']]],
            ['id' => 'c2', 'type' => 'rich_text', 'props' => ['html' => '<p>Thank you {{ customer.name }}</p>']],
        ],
    ]);

    $envelope = $this->getJson(CF_API.'/print-templates/'.$template['id'].'/export')->assertOk()->json('data');

    expect($envelope['format'])->toBe('fatturafacile.print-template')
        ->and($envelope['schema_version'])->toBe(1)
        ->and($envelope['template']['name'])->toBe('Portable')
        ->and($envelope['template'])->not->toHaveKeys(['id', 'tenant_id'])
        ->and(json_encode($envelope['custom_field_bindings']))->toContain('cost_centre');

    treasuryActor($this, 'admin', $this->otherTenant);

    $imported = $this->postJson(CF_API.'/print-templates/import', ['envelope' => $envelope, 'strategy' => 'rename'])
        ->assertCreated()
        ->assertJsonPath('data.status', 'created')
        ->assertJsonPath('data.template.name', 'Portable')
        ->json('data');

    // The custom field of the first company does not exist here, so the import warns about it.
    expect($imported['warnings'])->not->toBeEmpty()
        ->and($imported['template']['is_default'])->toBeFalse();
});

test('importing over an existing code skips, renames or replaces as asked', function (): void {
    cfSetUp($this);
    $template = cfCreateTemplate($this, ['name' => 'Same code', 'code' => 'same-code']);
    $envelope = $this->getJson(CF_API.'/print-templates/'.$template['id'].'/export')->json('data');
    $envelope['template']['name'] = 'Changed name';

    $this->postJson(CF_API.'/print-templates/import', ['envelope' => $envelope, 'strategy' => 'skip'])->assertOk()->assertJsonPath('data.status', 'skipped')->assertJsonPath('data.template.name', 'Same code');

    $this->postJson(CF_API.'/print-templates/import', ['envelope' => $envelope, 'strategy' => 'replace'])
        ->assertOk()
        ->assertJsonPath('data.status', 'replaced')
        ->assertJsonPath('data.template.name', 'Changed name')
        ->assertJsonPath('data.template.id', $template['id']);

    $renamed = $this->postJson(CF_API.'/print-templates/import', ['envelope' => $envelope, 'strategy' => 'rename'])->assertCreated()->json('data.template');

    expect($renamed['id'])->not->toBe($template['id'])->and($renamed['code'])->not->toBe('same-code');
    expect(PrintTemplate::query()->where('is_system', false)->count())->toBe(2);
});

test('an import with a wrong format, a newer version or an invalid template is refused', function (): void {
    cfSetUp($this);
    $template = cfCreateTemplate($this);
    $envelope = $this->getJson(CF_API.'/print-templates/'.$template['id'].'/export')->json('data');

    $this->postJson(CF_API.'/print-templates/import', ['envelope' => [...$envelope, 'format' => 'something.else']])->assertUnprocessable()->assertJsonValidationErrors(['envelope']);
    $this->postJson(CF_API.'/print-templates/import', ['envelope' => [...$envelope, 'schema_version' => 99]])->assertUnprocessable()->assertJsonValidationErrors(['envelope']);

    $broken = $envelope;
    $broken['template']['blocks'] = [['id' => 'z', 'type' => 'shell_exec']];
    $this->postJson(CF_API.'/print-templates/import', ['envelope' => $broken])->assertUnprocessable()->assertJsonValidationErrors(['envelope']);
});

test('a template is previewed as a real pdf from sample data without being saved', function (): void {
    cfSetUp($this);

    $response = $this->postJson(CF_API.'/print-templates/preview', ['document_type' => 'invoice', 'template' => cfTemplatePayload(), 'locale' => 'it'])->assertOk();

    expect($response->headers->get('Content-Type'))->toContain('application/pdf')
        ->and(substr((string) $response->getContent(), 0, 5))->toBe('%PDF-');
});

test('the preview of the html shows the sample data and the sanitised custom blocks', function (): void {
    cfSetUp($this);
    $payload = cfTemplatePayload([
        'blocks' => [
            ['id' => 'h1', 'type' => 'rich_text', 'props' => ['html' => '<p onclick="steal()">Hello {{ customer.name }}</p><script>alert(1)</script>']],
            ['id' => 'h2', 'type' => 'custom_html', 'props' => ['html' => '<iframe src="https://evil.test"></iframe><b>kept</b>']],
        ],
        'custom_css' => '@import url(https://evil.test/x.css); .x { color: red; }',
    ]);

    $html = $this->postJson(CF_API.'/print-templates/preview', ['document_type' => 'invoice', 'template' => $payload, 'format' => 'html'])->assertOk()->getContent();

    expect($html)->toContain('Hello')
        ->toContain('<b>kept</b>')
        ->not->toContain('<script')
        ->not->toContain('onclick')
        ->not->toContain('<iframe')
        ->not->toContain('@import');
});

test('the swiss qr bill block renders the payment slip in the preview of a template that has it', function (): void {
    cfSetUp($this);
    $payload = cfTemplatePayload(['blocks' => [['id' => 'q1', 'type' => 'swiss_qr_bill', 'props' => ['show_scissors' => true, 'page_break_before' => true]]]]);

    $html = $this->postJson(CF_API.'/print-templates/preview', ['document_type' => 'invoice', 'template' => $payload, 'format' => 'html', 'locale' => 'de'])->assertOk()->getContent();

    expect($html)->toContain('qr')
        ->and(strtolower($html))->toContain('page-break-before');
});

test('a quote template can not hold the blocks of an invoice only', function (): void {
    cfSetUp($this);

    $this->postJson(CF_API.'/print-templates', cfTemplatePayload(['document_type' => 'quote', 'blocks' => [['id' => 'q', 'type' => 'swiss_qr_bill']]]))
        ->assertUnprocessable();
});

test('members read the templates but can not change them', function (): void {
    cfSetUp($this);
    $template = cfCreateTemplate($this);

    treasuryActor($this, 'member');

    $this->getJson(CF_API.'/print-templates')->assertOk();
    $this->postJson(CF_API.'/print-templates', cfTemplatePayload())->assertForbidden();
    $this->putJson(CF_API.'/print-templates/'.$template['id'], cfTemplatePayload())->assertForbidden();
    $this->deleteJson(CF_API.'/print-templates/'.$template['id'])->assertForbidden();
});
