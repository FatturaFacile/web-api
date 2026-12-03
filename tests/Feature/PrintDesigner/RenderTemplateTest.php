<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Invoice;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\PrintDesigner\Application\Rendering\HtmlLayoutComposer;
use Modules\PrintDesigner\Application\Rendering\RenderContextFactory;
use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Infrastructure\SampleDocumentFactory;

require_once __DIR__.'/PrintDesignerSupport.php';

uses(RefreshDatabase::class);

test('the sample preview renders a PDF in each recipient language', function (string $language): void {
    pdSetUp($this);
    $system = pdSystemTemplate('invoice_it_courtesy');

    $response = $this->postJson(PD_API.'/'.$system->id.'/preview', ['language' => $language])
        ->assertOk()
        ->assertJsonPath('data.format', 'pdf')
        ->assertJsonPath('data.language', $language)
        ->assertJsonPath('data.encoding', 'base64');

    expect(base64_decode((string) $response->json('data.content'), true))->toStartWith('%PDF-');
})->with(['it', 'de', 'fr', 'en']);

test('the language of a real invoice is the one of the recipient, not the one of the operator', function (): void {
    pdSetUp($this);
    $system = pdSystemTemplate('invoice_it_courtesy');

    $invoice = treasuryInTenant($this->tenant, function (): Invoice {
        $contact = Contact::factory()->create(['tenant_id' => $this->tenant->id, 'document_language' => 'fr', 'country' => 'CH']);

        return Invoice::factory()->create(['tenant_id' => $this->tenant->id, 'contact_id' => $contact->id]);
    });

    $this->postJson(PD_API.'/'.$system->id.'/preview', ['document_id' => $invoice->id])
        ->assertOk()
        ->assertJsonPath('data.language', 'fr');
});

test('a document of another tenant is not found', function (): void {
    pdSetUp($this);
    $system = pdSystemTemplate('invoice_it_courtesy');

    $invoice = treasuryInTenant($this->otherTenant, function (): Invoice {
        $contact = Contact::factory()->create(['tenant_id' => $this->otherTenant->id]);

        return Invoice::factory()->create(['tenant_id' => $this->otherTenant->id, 'contact_id' => $contact->id]);
    });

    $this->postJson(PD_API.'/'.$system->id.'/preview', ['document_id' => $invoice->id])->assertNotFound();
    $this->postJson(PD_API.'/'.$system->id.'/preview', ['document_id' => (string) Str::uuid()])->assertNotFound();
});

test('a label template renders ZPL', function (): void {
    pdSetUp($this);
    $label = pdSystemTemplate('zpl_shipping_label_100x150');

    $response = $this->postJson(PD_API.'/'.$label->id.'/preview', ['format' => 'zpl'])
        ->assertOk()
        ->assertJsonPath('data.format', 'zpl')
        ->assertJsonPath('data.encoding', 'text');

    expect($response->json('data.content'))->toStartWith('^XA')->and($response->json('data.content'))->toContain('^XZ');
});

test('ESC/POS is refused on a sheet that is not a thermal receipt', function (): void {
    pdSetUp($this);
    $system = pdSystemTemplate('invoice_it_courtesy');

    $this->postJson(PD_API.'/'.$system->id.'/preview', ['format' => 'escpos'])->assertStatus(422)->assertJsonPath('code', 'escpos_requires_thermal');
});

test('an unsaved draft is previewed without being stored', function (): void {
    pdSetUp($this);
    $id = pdCreate($this);

    $this->postJson(PD_API.'/'.$id.'/preview', ['draft' => ['layout_schema_json' => pdLayout([
        ['id' => 'extra', 'type' => 'text', 'x' => 15, 'y' => 40, 'width' => 60, 'height' => 8, 'content' => 'Draft only'],
    ])]])->assertOk();

    $this->getJson(PD_API.'/'.$id)->assertOk()->assertJsonPath('data.version_number', 1);
});

test('a Swiss invoice with many lines keeps the payment part on a clean last page with carry-forward', function (): void {
    pdSetUp($this);
    $template = pdSystemTemplate('invoice_swiss_qr');
    $draft = TemplateDraft::fromTemplate($template);

    $short = app(HtmlLayoutComposer::class)->compose($draft, app(RenderContextFactory::class)->make(app(SampleDocumentFactory::class)->make(DocumentType::INVOICE, 'de', null, 4), $draft));
    $long = app(HtmlLayoutComposer::class)->compose($draft, app(RenderContextFactory::class)->make(app(SampleDocumentFactory::class)->make(DocumentType::INVOICE, 'de', null, 40), $draft));

    expect($short->pageCount)->toBe(1)
        ->and($long->pageCount)->toBeGreaterThan(1);

    $pages = array_slice(explode('<div class="page"', $long->html), 1);

    expect(substr_count($long->html, 'class="qr-bill"'))->toBe(1)
        ->and(str_contains((string) end($pages), 'class="qr-bill"'))->toBeTrue()
        ->and($long->html)->toContain('Übertrag');
});
