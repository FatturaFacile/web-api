<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;

require_once __DIR__.'/PrintDesignerSupport.php';

uses(RefreshDatabase::class);

test('a template is created with its first immutable version', function (): void {
    pdSetUp($this);

    $this->postJson(PD_API, pdPayload())
        ->assertCreated()
        ->assertJsonPath('data.version_number', 1)
        ->assertJsonPath('data.is_system', false)
        ->assertJsonCount(1, 'data.versions');
});

test('every update creates a new version and keeps the previous one', function (): void {
    pdSetUp($this);
    $id = pdCreate($this);

    $this->putJson(PD_API.'/'.$id, pdPayload(['layout_schema_json' => pdLayout([
        ['id' => 'date', 'type' => 'text', 'x' => 15, 'y' => 40, 'width' => 60, 'height' => 8, 'content' => '{{Document.Date}}'],
    ]), 'change_summary' => 'added the date']))
        ->assertOk()
        ->assertJsonPath('data.version_number', 2)
        ->assertJsonCount(2, 'data.versions');

    $this->getJson(PD_API.'/'.$id.'/versions/1')->assertOk()->assertJsonPath('data.version_number', 1);
});

test('a layout that breaks a rule answers 422 with the violations and their millimetre coordinates', function (): void {
    pdSetUp($this);
    $layout = pdSwissLayout();

    foreach ($layout['elements'] as $index => $element) {
        if ($element['type'] === 'swiss_qr_bill') {
            $layout['elements'][$index]['y'] = 180;
            $layout['elements'][$index]['height'] = 117;
        }
    }

    $response = $this->postJson(PD_API, pdPayload([
        'layout_schema_json' => $layout,
        'protected_zones' => [['zone_type' => 'swiss_qr_bill_bottom_105mm', 'perforation_scissors_line_enabled' => true]],
    ]))->assertStatus(422)->assertJsonPath('code', 'layout_not_compliant');

    $violations = collect($response->json('violations'));
    $geometry = $violations->firstWhere('code', 'qr_bill_zone_geometry');

    expect($geometry)->not->toBeNull()
        ->and($geometry['y'])->toBe(180)
        ->and($geometry['limit'])->toBe(192)
        ->and($geometry['message'])->not->toBe('qr_bill_zone_geometry');
});

test('a binding outside the whitelist and an injected expression are rejected', function (): void {
    pdSetUp($this);

    $this->postJson(PD_API, pdPayload(['layout_schema_json' => pdLayout([
        ['id' => 'secret', 'type' => 'text', 'x' => 15, 'y' => 40, 'width' => 60, 'height' => 8, 'content' => '{{Server.Secret}}'],
    ])]))->assertStatus(422)->assertJsonPath('code', 'layout_not_compliant');

    $this->postJson(PD_API, pdPayload(['layout_schema_json' => pdLayout([
        ['id' => 'hidden', 'type' => 'text', 'x' => 15, 'y' => 40, 'width' => 60, 'height' => 8, 'content' => 'x', 'visible_if' => 'system("id")'],
    ])]))->assertStatus(422);

    expect(PrintDocumentTemplate::query()->where('tenant_id', $this->tenant->id)->count())->toBe(0);
});

test('the validate endpoint reports the violations without storing anything', function (): void {
    pdSetUp($this);

    $this->postJson(PD_API.'/validate', pdPayload(['layout_schema_json' => pdLayout([
        ['id' => 'secret', 'type' => 'text', 'x' => 15, 'y' => 40, 'width' => 60, 'height' => 8, 'content' => '{{Server.Secret}}'],
    ])]))->assertOk()->assertJsonPath('data.valid', false);

    $this->postJson(PD_API.'/validate', pdPayload())->assertOk()->assertJsonPath('data.valid', true);

    expect(PrintDocumentTemplate::query()->where('tenant_id', $this->tenant->id)->count())->toBe(0);
});

test('making a template the default switches the default of its document type', function (): void {
    pdSetUp($this);
    $first = pdCreate($this, ['is_default_for_tenant' => true]);
    $second = pdCreate($this, ['name' => 'Second', 'is_default_for_tenant' => true]);

    expect(PrintDocumentTemplate::query()->findOrFail($first)->is_default_for_tenant)->toBeFalse()
        ->and(PrintDocumentTemplate::query()->findOrFail($second)->is_default_for_tenant)->toBeTrue();

    $this->postJson(PD_API.'/'.$first.'/set-default')->assertOk();

    expect(PrintDocumentTemplate::query()->findOrFail($first)->is_default_for_tenant)->toBeTrue()
        ->and(PrintDocumentTemplate::query()->findOrFail($second)->is_default_for_tenant)->toBeFalse();
});

test('the system templates are read-only but can be duplicated', function (): void {
    pdSetUp($this);
    $system = pdSystemTemplate('invoice_it_courtesy');

    $this->putJson(PD_API.'/'.$system->id, pdPayload())->assertForbidden()->assertJsonPath('code', 'system_template_read_only');
    $this->deleteJson(PD_API.'/'.$system->id)->assertForbidden();

    $copy = $this->postJson(PD_API.'/'.$system->id.'/duplicate')->assertCreated()->assertJsonPath('data.is_system', false);

    expect($copy->json('data.id'))->not->toBe($system->id);
});

test('the list shows the system templates and the templates of the tenant only', function (): void {
    pdSetUp($this);
    pdCreate($this, ['name' => 'Mine']);
    treasuryActor($this, 'accountant', $this->otherTenant);
    pdCreate($this, ['name' => 'Theirs']);

    treasuryActAs($this, $this->actor, $this->tenant);
    $names = collect($this->getJson(PD_API.'?per_page=100')->assertOk()->json('data'))->pluck('name');

    expect($names)->toContain('Mine')->and($names)->not->toContain('Theirs');
});

test('a template of another tenant is not reachable', function (): void {
    pdSetUp($this);
    $foreign = treasuryInTenant($this->otherTenant, fn (): PrintDocumentTemplate => PrintDocumentTemplate::withoutGlobalScopes()->create([
        'id' => (string) Str::uuid7(), 'tenant_id' => $this->otherTenant->id, 'name' => 'Theirs', 'document_type' => 'invoice', 'page_size' => 'a4', 'orientation' => 'portrait',
        'layout_schema_json' => pdLayout(), 'version_number' => 1,
    ]));

    $this->getJson(PD_API.'/'.$foreign->id)->assertNotFound();
    $this->putJson(PD_API.'/'.$foreign->id, pdPayload())->assertNotFound();
});

test('a role without the write grant cannot design templates', function (): void {
    pdSetUp($this, 'accountant_readonly');

    $this->postJson(PD_API, pdPayload())->assertForbidden();
});

test('the binding fields come grouped by category', function (): void {
    pdSetUp($this);

    $categories = collect($this->getJson(PD_API.'/binding-fields')->assertOk()->json('data'));

    expect($categories->pluck('key')->all())->toContain('header', 'customer', 'totals', 'transport', 'captions')
        ->and($categories->firstWhere('key', 'customer')['children'])->not->toBeEmpty();
});
