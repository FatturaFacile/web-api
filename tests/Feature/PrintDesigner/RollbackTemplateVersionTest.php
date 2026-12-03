<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PrintDesigner\Models\PrintDocumentTemplateVersion;

require_once __DIR__.'/PrintDesignerSupport.php';

uses(RefreshDatabase::class);

test('a rollback restores the layout of an old version as a new version', function (): void {
    pdSetUp($this);
    $id = pdCreate($this);

    $this->putJson(PD_API.'/'.$id, pdPayload(['layout_schema_json' => pdLayout([
        ['id' => 'date', 'type' => 'text', 'x' => 15, 'y' => 40, 'width' => 60, 'height' => 8, 'content' => '{{Document.Date}}'],
    ])]))->assertOk()->assertJsonPath('data.version_number', 2);

    $response = $this->postJson(PD_API.'/'.$id.'/versions/1/rollback', ['change_summary' => 'back to the first layout'])
        ->assertOk()
        ->assertJsonPath('data.version_number', 3)
        ->assertJsonCount(3, 'data.versions');

    expect($response->json('data.layout_schema_json.elements'))->toHaveCount(1);

    // History is append-only: versions 1 and 2 are still there.
    $this->getJson(PD_API.'/'.$id.'/versions')->assertOk()->assertJsonCount(3, 'data');
});

test('an unknown version answers 404 with a problem code', function (): void {
    pdSetUp($this);
    $id = pdCreate($this);

    $this->postJson(PD_API.'/'.$id.'/versions/9/rollback')->assertNotFound()->assertJsonPath('code', 'version_not_found');
});

test('a system template cannot be rolled back', function (): void {
    pdSetUp($this);
    $system = pdSystemTemplate('invoice_it_courtesy');

    $this->postJson(PD_API.'/'.$system->id.'/versions/1/rollback')->assertForbidden()->assertJsonPath('code', 'system_template_read_only');
});

test('a rollback to a version that is no longer compliant is refused with the violations', function (): void {
    pdSetUp($this);
    $id = pdCreate($this, [
        'layout_schema_json' => pdSwissLayout(),
        'protected_zones' => [['zone_type' => 'swiss_qr_bill_bottom_105mm', 'perforation_scissors_line_enabled' => true]],
    ]);

    // Corrupt the stored first version, as an older, looser rule set would have allowed it.
    $version = PrintDocumentTemplateVersion::query()->where('template_id', $id)->where('version_number', 1)->firstOrFail();
    $layout = $version->layout_schema_json;

    foreach ($layout['elements'] as $index => $element) {
        if ($element['type'] === 'swiss_qr_bill') {
            $layout['elements'][$index]['y'] = 150;
        }
    }

    $version->forceFill(['layout_schema_json' => $layout])->save();

    $this->postJson(PD_API.'/'.$id.'/versions/1/rollback')
        ->assertStatus(422)
        ->assertJsonPath('code', 'layout_not_compliant');
});
