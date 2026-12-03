<?php

declare(strict_types=1);

use Database\Seeders\CertifiedMailReferenceSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchedMessage;
use Modules\CertifiedMailNlpGateway\Application\Services\TemplateService;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Direction;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReceipt;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReplyTemplate;

require_once __DIR__.'/CertifiedMailSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    cmSetUp($this);
    cmFakeVerifier();
    $this->account = cmAccount($this);
});

test('the pre-approved templates are seeded in the four languages and the Italian text serves it-IT and it-CH', function (): void {
    expect(CertifiedReplyTemplate::query()->where('code', 'opposizione_precetto_lp')->pluck('locale')->sort()->values()->all())->toBe(['de', 'en', 'fr', 'it']);
    $this->getJson(CM_API.'/reply-templates?jurisdiction=CH&locale=de')->assertOk()->assertJsonFragment(['code' => 'opposizione_precetto_lp'])->assertJsonMissing(['code' => 'sgravio_autotutela_cartella']);
    $this->getJson(CM_API.'/reply-templates?category=tax_assessment_cartella&locale=it')->assertOk()->assertJsonFragment(['code' => 'sgravio_autotutela_cartella']);

    // The seeder is idempotent.
    (new CertifiedMailReferenceSeeder)->run();
    expect(CertifiedReplyTemplate::query()->where('code', 'opposizione_precetto_lp')->count())->toBe(4);
});

test('a template is rendered with the case number, protocol, entity, authority, date and amount of the act', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $template = CertifiedReplyTemplate::query()->where('code', 'sgravio_autotutela_cartella')->where('locale', 'it')->firstOrFail();

    $rendered = $this->postJson(CM_API.'/reply-templates/'.$template->id.'/render', ['message_id' => $id])->assertOk()->json('data');

    expect($rendered['subject'])->toContain('097 2026 0012345678')
        ->and($rendered['body'])->toContain('opec292.20270115101500.0001.01.1.1@pec.aruba.it')->toContain('Studio Rossi Srl')->toContain('EUR 12.450,00')->toContain('18/01/2027')
        ->and($rendered['body'])->not->toContain('{{')
        ->and($rendered['variables']['case_number'])->toBe('097 2026 0012345678');
});

test('a company adds, changes and removes its own template while the system templates stay read-only', function (): void {
    $payload = [
        'code' => 'sollecito_interno', 'jurisdiction' => 'IT', 'locale' => 'it', 'name' => 'Sollecito', 'subject_template' => 'Sollecito {{case_number}}',
        'body_template' => 'Gentile {{entity_name}}, rif. {{protocol}}.', 'applicable_categories' => ['formal_notice_diffida'],
    ];
    $id = (string) $this->postJson(CM_API.'/reply-templates', $payload)->assertCreated()->assertJsonPath('data.is_system', false)->json('data.id');

    $this->putJson(CM_API.'/reply-templates/'.$id, ['name' => 'Sollecito 2'])->assertOk()->assertJsonPath('data.name', 'Sollecito 2');
    $this->postJson(CM_API.'/reply-templates', $payload)->assertUnprocessable()->assertJsonValidationErrors('code');
    $this->deleteJson(CM_API.'/reply-templates/'.$id)->assertOk();

    $system = CertifiedReplyTemplate::query()->where('is_system', true)->firstOrFail();
    $this->putJson(CM_API.'/reply-templates/'.$system->id, ['name' => 'Hacked'])->assertForbidden()->assertJsonPath('code', 'template_system_readonly');
    $this->deleteJson(CM_API.'/reply-templates/'.$system->id)->assertForbidden();
    expect($system->refresh()->name)->not->toBe('Hacked');
});

test('a certified reply leaves through the account of the act, is stored as an outbound message and moves the act to replied', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $connector = cmFakeConnector($this);

    $reply = $this->post(CM_API.'/messages/'.$id.'/reply', [
        'subject' => 'Istanza di sgravio', 'body' => 'In allegato la nostra istanza.', 'attachments' => [UploadedFile::fake()->createWithContent('istanza.pdf', '%PDF-1.4 istanza')],
    ], ['Accept' => 'application/json'])->assertCreated()->json('data');

    expect($connector->sent)->toHaveCount(1)
        ->and($connector->sent[0]->from)->toBe('studio.rossi@pec.example.it')->and($connector->sent[0]->to)->toBe(['protocollo@pec.agenziariscossione.gov.it'])
        ->and($connector->sent[0]->attachments[0]['name'])->toBe('istanza.pdf')->and($connector->sent[0]->inReplyTo)->toBe('inner-opec292.20270115101500.0001.01.1.1@pec.aruba.it');

    $outbound = CertifiedMessage::query()->findOrFail($reply['id']);
    expect($outbound->direction)->toBe(Direction::Outbound)->and($outbound->message_id)->toBe($connector->sent[0]->messageId)->and($outbound->attachments()->count())->toBe(1)
        ->and($outbound->eml_sha256)->toHaveLength(64);

    $original = CertifiedMessage::query()->findOrFail($id);
    expect($original->triage_status->value)->toBe('replied')->and($original->acknowledged_at)->not->toBeNull();
    $this->getJson(CM_API.'/messages?direction=outbound')->assertOk()->assertJsonCount(1, 'data');
});

test('the receipts that come back for a reply are attached to it', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $connector = cmFakeConnector($this);
    $reply = $this->post(CM_API.'/messages/'.$id.'/reply', ['subject' => 'Riscontro', 'body' => 'Presa visione.', 'to_addresses' => ['ufficio@pec.example.it']], ['Accept' => 'application/json'])->assertCreated()->json('data');

    expect($connector->sent[0]->to)->toBe(['ufficio@pec.example.it']);
    cmFakeConnector($this, [new FetchedMessage(cmPecReceipt('accettazione', $reply['message_id'], 'acc@pec.aruba.it'), 1), new FetchedMessage(cmPecReceipt('avvenuta-consegna', $reply['message_id'], 'del@pec.aruba.it'), 2)]);
    $this->postJson(CM_API.'/accounts/'.$this->account->id.'/sync')->assertOk()->assertJsonPath('data.receipts', 2);

    expect(CertifiedReceipt::query()->where('certified_message_id', $reply['id'])->count())->toBe(2);
    $this->getJson(CM_API.'/messages/'.$reply['id'])->assertOk()->assertJsonPath('data.receipt_status', 'avvenuta_consegna');
});

test('a reply needs a subject, a body and an active mailbox', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    cmFakeConnector($this);

    $this->postJson(CM_API.'/messages/'.$id.'/reply', ['subject' => '', 'body' => ''])->assertUnprocessable()->assertJsonValidationErrors(['subject', 'body']);

    $this->account->forceFill(['is_active' => false])->save();
    $this->postJson(CM_API.'/messages/'.$id.'/reply', ['subject' => 'Riscontro', 'body' => 'Testo'])->assertUnprocessable()->assertJsonPath('code', 'account_inactive');
});

test('the template variables are interpolated and unknown ones are emptied', function (): void {
    expect(app(TemplateService::class)->interpolate('Rif. {{case_number}} / {{ protocol }} / {{nothing}}.', ['case_number' => '77', 'protocol' => 'P1']))->toBe('Rif. 77 / P1 / .');
});
