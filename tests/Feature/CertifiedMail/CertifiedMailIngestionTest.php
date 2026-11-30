<?php

declare(strict_types=1);

use App\Contracts\Security\HostResolver;
use App\Models\Contact;
use App\Models\LegalCase;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Storage;
use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSession;
use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSessionFactory;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchedMessage;
use Modules\CertifiedMailNlpGateway\Application\Services\ConnectorRegistry;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Direction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ProviderType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ReceiptType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Infrastructure\Mime\MimeEnvelopeParser;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReceipt;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;
use Modules\CRM\Models\Activity;
use Tests\Support\StaticHostResolver;

require_once __DIR__.'/CertifiedMailSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    cmSetUp($this);
    cmFakeVerifier();
    $this->account = cmAccount($this);
});

test('the PEC envelope is taken apart: transport headers, daticert.xml, postacert.eml, signature and the files of the sender', function (): void {
    $envelope = (new MimeEnvelopeParser)->parse(cmPecEnvelope(['attachments' => ['cartella.txt' => ['text/plain', 'Cartella di pagamento']]]));

    expect($envelope->certified)->toBeTrue()->and($envelope->signed)->toBeTrue()
        ->and($envelope->messageId)->toBe('opec292.20270115101500.0001.01.1.1@pec.aruba.it')
        ->and($envelope->subject)->toBe('Notifica cartella di pagamento')->and($envelope->from)->toBe('protocollo@pec.agenziariscossione.gov.it')
        ->and($envelope->daticertXml)->toContain('<postacert')->and($envelope->postacert)->toContain('Subject: Notifica cartella di pagamento')
        ->and($envelope->signature)->toBe('p7s-bytes')
        ->and($envelope->bodyText)->toContain('cartella di pagamento')
        ->and($envelope->attachments)->toHaveCount(1)->and($envelope->attachments[0]['name'])->toBe('cartella.txt');
});

test('a sync stores the act with its envelope hashes, signature verdict, NLP reading, receipt and peremptory deadline', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $message = CertifiedMessage::query()->with(['receipts', 'deadlines'])->findOrFail($id);

    expect($message->direction)->toBe(Direction::Inbound)->and($message->provider_type)->toBe(ProviderType::PecIt)
        ->and($message->act_category)->toBe(ActCategory::TaxAssessmentCartella)->and($message->language)->toBe('it')
        ->and($message->amount)->toBe('12450.00')->and($message->currency)->toBe('EUR')->and($message->tax_id)->toBe('IT01234567897')
        ->and($message->signature_status)->toBe(SignatureStatus::Valid)->and($message->signature_details['signer_dn'])->toContain('Aruba')
        ->and($message->eml_sha256)->toHaveLength(64)->and($message->postacert_sha256)->toHaveLength(64)->and($message->daticert_sha256)->toHaveLength(64)->and($message->signature_sha256)->toHaveLength(64)
        ->and($message->pec_message_id)->toBe('opec292.20270115101500.0001.01.1.1@pec.aruba.it')
        ->and($message->daticert['gestore_emittente'])->toBe('Aruba PEC S.p.A.')
        ->and($message->received_at->utc()->toIso8601String())->toBe('2027-01-15T09:15:00+00:00')
        ->and(Storage::disk('local')->exists((string) $message->eml_path))->toBeTrue()
        ->and(hash('sha256', (string) Storage::disk('local')->get((string) $message->eml_path)))->toBe($message->eml_sha256);

    // The legal delivery receipt is the notification date: the 60 days of the cartella run from 15 January 2027.
    expect($message->receipts)->toHaveCount(1)->and($message->receipts[0]->receipt_type)->toBe(ReceiptType::AvvenutaConsegna)->and($message->receipt_status)->toBe('avvenuta_consegna');
    $deadline = $message->deadlines->first();
    expect($deadline->start_date->toDateString())->toBe('2027-01-15')->and($deadline->due_at->toDateString())->toBe('2027-03-16')
        ->and($deadline->rule_code)->toBe('explicit_clause')->and($deadline->urgency_level)->toBe(UrgencyLevel::NormalGreen)
        ->and($message->urgency_level)->toBe(UrgencyLevel::NormalGreen)->and($message->next_due_at->toDateString())->toBe('2027-03-16');

    // A high priority ERP task carries the deadline.
    $task = Activity::query()->findOrFail($deadline->task_id);
    expect($task->type)->toBe('task')->and($task->priority)->toBe('high')->and($task->related_type)->toBe('certified_message')->and($task->related_id)->toBe($id)->and($task->due_date->toDateString())->toBe('2027-03-16');
});

test('a message already stored is skipped and the cursor of the mailbox advances', function (): void {
    $factory = new CmFakeImapFactory([1 => cmPecEnvelope(['id' => 'a@pec.aruba.it']), 2 => cmPecEnvelope(['id' => 'b@pec.aruba.it'])], 77);
    app()->instance(ImapSessionFactory::class, $factory);

    $first = $this->postJson(CM_API.'/accounts/'.$this->account->id.'/sync')->assertOk()->json('data');
    $second = $this->postJson(CM_API.'/accounts/'.$this->account->id.'/sync')->assertOk()->json('data');

    expect($first['new_messages'])->toBe(2)->and($second['fetched'])->toBe(0)->and(CertifiedMessage::query()->count())->toBe(2);
    $account = $this->account->refresh();
    expect($account->last_uid)->toBe(2)->and($account->uid_validity)->toBe(77)->and($account->connection_status->value)->toBe('ok')->and($account->last_sync_at)->not->toBeNull();

    // The same message delivered again (another UID) is not stored twice.
    $factory->messages[3] = cmPecEnvelope(['id' => 'a@pec.aruba.it']);
    $third = $this->postJson(CM_API.'/accounts/'.$this->account->id.'/sync')->assertOk()->json('data');
    expect($third['new_messages'])->toBe(0)->and(CertifiedMessage::query()->count())->toBe(2);
});

test('a changed UIDVALIDITY makes the mailbox be read again from the start without duplicates', function (): void {
    $factory = new CmFakeImapFactory([1 => cmPecEnvelope()], 1);
    app()->instance(ImapSessionFactory::class, $factory);
    $this->postJson(CM_API.'/accounts/'.$this->account->id.'/sync')->assertOk();

    $factory->validity = 2;
    $factory->messages = [1 => cmPecEnvelope(['id' => 'new@pec.aruba.it'])];
    $result = $this->postJson(CM_API.'/accounts/'.$this->account->id.'/sync')->assertOk()->json('data');

    expect($result['new_messages'])->toBe(1)->and($this->account->refresh()->uid_validity)->toBe(2);
});

test('an unreachable mailbox is reported on the account without throwing', function (): void {
    app()->instance(ImapSessionFactory::class, new class implements ImapSessionFactory
    {
        public function open(CertifiedMailAccount $account): ImapSession
        {
            throw CertifiedMailException::invalid('connection_unreachable');
        }
    });

    $this->postJson(CM_API.'/accounts/'.$this->account->id.'/sync')->assertOk()->assertJsonPath('data.errors.0', 'connection_unreachable');
    expect($this->account->refresh()->connection_status->value)->toBe('failed')->and($this->account->last_error)->toBe('connection_unreachable');
});

test('the signature verdict of a message that is not signed or whose signature is untrusted is recorded, not rejected', function (): void {
    cmFakeVerifier(SignatureStatus::UntrustedCa);
    $untrusted = cmIngest($this, $this->account, cmPecEnvelope(['id' => 'u@pec.aruba.it']));
    expect(CertifiedMessage::query()->findOrFail($untrusted)->signature_status)->toBe(SignatureStatus::UntrustedCa);

    $plain = "From: mario@example.com\r\nTo: studio.rossi@pec.example.it\r\nSubject: Ciao\r\nMessage-ID: <plain-1@example.com>\r\nContent-Type: text/plain\r\n\r\nSolo un messaggio.";
    $id = cmIngest($this, $this->account, $plain);

    expect(CertifiedMessage::query()->findOrFail($id)->signature_status)->toBe(SignatureStatus::MissingSignature);
    $this->getJson(CM_API.'/dashboard-stats')->assertOk()->assertJsonPath('data.unverified_signatures', 2);
});

test('an ordinary communication is archived without deadlines or tasks', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope(['subject' => 'Riunione', 'body' => 'Gentile cliente, la riunione è confermata per giovedì. Cordiali saluti.']));
    $message = CertifiedMessage::query()->findOrFail($id);

    expect($message->act_category)->toBe(ActCategory::OrdinaryCertifiedComm)->and(ExtractedLegalDeadline::query()->count())->toBe(0)->and(Activity::query()->count())->toBe(0)->and($message->urgency_level)->toBeNull();
});

test('a Swiss Zahlungsbefehl gives the ten day Rechtsvorschlag with the Good Friday and Easter Monday roll-forward', function (): void {
    $account = cmAccount($this, ['provider_type' => ProviderType::IncaMailCh, 'preset' => 'incamail', 'jurisdiction' => 'CH', 'address' => 'studio@incamail.example.ch', 'imap_host' => null]);
    $raw = cmPecEnvelope([
        'id' => 'inca-1@incamail.ch', 'subject' => 'Zahlungsbefehl', 'from' => 'betreibungsamt.lugano@example.ch', 'date' => '19/03/2027', 'time' => '08:00:00',
        'body' => "Zahlungsbefehl, Betreibungsamt Lugano. Betreibung Nr. 2027-555. Forderung CHF 8'900.50.\nRechtsvorschlag innert 7 Tagen seit Zustellung.",
    ]);
    cmFakeConnector($this, [new FetchedMessage($raw, null, 'ext-1')]);

    $this->postJson(CM_API.'/accounts/'.$account->id.'/sync')->assertOk()->assertJsonPath('data.new_messages', 1);
    $message = CertifiedMessage::query()->with(['receipts', 'deadlines'])->firstOrFail();

    expect($message->act_category)->toBe(ActCategory::DebtEnforcementPrecetto)->and($message->currency)->toBe('CHF')->and($message->case_reference)->toBe('2027-555')
        ->and($message->receipts[0]->receipt_type)->toBe(ReceiptType::DeliveryReceipt)
        ->and($message->deadlines[0]->calendar_jurisdiction)->toBe('CH')->and($message->deadlines[0]->calendar_adjusted)->toBeTrue()
        ->and($message->deadlines[0]->due_at->toDateString())->toBe('2027-03-30');
});

test('the Swiss platform API mode reads messages and proofs from the platform gateway', function (): void {
    app()->instance(HostResolver::class, new StaticHostResolver);
    app()->forgetInstance(ConnectorRegistry::class);
    $account = cmAccount($this, ['provider_type' => ProviderType::PrivaSphereCh, 'preset' => 'privasphere', 'jurisdiction' => 'CH', 'address' => 'studio@privasphere.example.ch', 'imap_host' => null, 'api_base_url' => 'https://api.privasphere.example/v1', 'api_key' => 'k-1']);
    Http::fake(['api.privasphere.example/*' => Http::response([
        'messages' => [['id' => 'm-1', 'raw_eml_base64' => base64_encode(cmPecEnvelope(['id' => 'ps-1@privasphere.ch'])), 'receipts' => [['type' => 'delivery_receipt', 'issued_at' => '2027-01-15T10:00:00+01:00', 'token' => 'proof-token-1', 'reference' => null]]]],
        'watermark' => 'wm-2',
    ])]);

    $this->postJson(CM_API.'/accounts/'.$account->id.'/sync')->assertOk()->assertJsonPath('data.new_messages', 1);

    expect($account->refresh()->api_watermark)->toBe('wm-2');
    Http::assertSent(fn ($request): bool => $request->hasHeader('Authorization', 'Bearer k-1') && str_contains($request->url(), 'since='));
    expect(CertifiedReceipt::query()->where('proof_token', 'proof-token-1')->exists())->toBeTrue();
});

test('the message is matched to the customer by PEC address or VAT number and to the legal case by its reference', function (): void {
    $customer = Contact::factory()->create(['tenant_id' => $this->tenant->id, 'type' => 'customer', 'company_name' => 'Agenzia Cliente', 'vat_number' => '01234567897', 'pec' => 'protocollo@pec.agenziariscossione.gov.it']);
    $case = LegalCase::query()->create(['tenant_id' => $this->tenant->id, 'case_number' => '097 2026 0012345678', 'title' => 'Cartella', 'status' => 'open', 'client_id' => $customer->id]);

    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $message = CertifiedMessage::query()->findOrFail($id);

    expect($message->customer_id)->toBe((string) $customer->id)->and($message->legal_case_id)->toBe((string) $case->id)->and($message->link_method)->toBe('auto');
    $this->getJson(CM_API.'/messages/'.$id)->assertOk()->assertJsonPath('data.linked_entity.type', 'customer')->assertJsonPath('data.linked_entity.label', 'Agenzia Cliente');
});

test('a mailbox with a default assignee and auto archive assigns and queues the preservation of every message', function (): void {
    $this->account->forceFill(['default_assignee_user_id' => $this->actor->id, 'auto_archive' => true])->save();
    $id = cmIngest($this, $this->account, cmPecEnvelope());

    $this->getJson(CM_API.'/messages/'.$id)->assertOk()->assertJsonPath('data.triage_status', 'assigned')->assertJsonPath('data.assigned_user.id', (string) $this->actor->id)->assertJsonPath('data.preservation_state', 'pending');
    expect(Activity::query()->first()->assigned_user_id)->toBe((string) $this->actor->id);
});

test('the receipts of an outbound message are attached to it and a failure shows on the message', function (): void {
    $sent = CertifiedMessage::query()->create([
        'tenant_id' => $this->tenant->id, 'certified_mail_account_id' => $this->account->id, 'message_id' => 'out-1@pec.example.it', 'thread_id' => 'out-1@pec.example.it',
        'direction' => Direction::Outbound, 'provider_type' => ProviderType::PecIt, 'subject' => 'Riscontro', 'from_address' => $this->account->address,
        'act_category' => ActCategory::OrdinaryCertifiedComm, 'signature_status' => SignatureStatus::MissingSignature, 'received_at' => now(), 'triage_status' => 'archived',
    ]);
    cmFakeConnector($this, [new FetchedMessage(cmPecReceipt('accettazione', 'out-1@pec.example.it', 'r1@pec.aruba.it'), 1), new FetchedMessage(cmPecReceipt('avvenuta-consegna', 'out-1@pec.example.it', 'r2@pec.aruba.it'), 2)]);

    $this->postJson(CM_API.'/accounts/'.$this->account->id.'/sync')->assertOk()->assertJsonPath('data.receipts', 2)->assertJsonPath('data.new_messages', 0);

    $sent->refresh();
    expect(CertifiedReceipt::query()->where('certified_message_id', $sent->id)->pluck('receipt_type')->map->value->sort()->values()->all())->toBe(['accettazione', 'avvenuta_consegna'])
        ->and($sent->receipt_status)->toBe('avvenuta_consegna');
    $this->getJson(CM_API.'/messages/'.$sent->id)->assertOk()->assertJsonCount(2, 'data.receipts')->assertJsonFragment(['key' => 'accepted'])->assertJsonFragment(['key' => 'delivered']);
});

test('the attachments are stored with their SHA-256 and the text extracted from them feeds the analysis and the search', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope([
        'subject' => 'Atto', 'body' => 'In allegato.', 'attachments' => ['atto.txt' => ['text/plain', 'Decreto ingiuntivo del Tribunale di Milano. Opposizione entro 40 giorni dalla notifica. Importo EUR 5.000,00']],
    ]));
    $message = CertifiedMessage::query()->with('attachments')->findOrFail($id);

    expect($message->act_category)->toBe(ActCategory::CourtSummonsDecree)->and($message->attachments)->toHaveCount(1)
        ->and($message->attachments[0]->sha256)->toBe(hash('sha256', 'Decreto ingiuntivo del Tribunale di Milano. Opposizione entro 40 giorni dalla notifica. Importo EUR 5.000,00'))
        ->and($message->attachments[0]->extracted_text)->toContain('Decreto ingiuntivo');
    $this->getJson(CM_API.'/messages?q=ingiuntivo')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CM_API.'/messages?q=nothing-here')->assertOk()->assertJsonCount(0, 'data');
    $this->get(CM_API.'/messages/'.$id.'/download/eml')->assertOk()->assertHeader('Content-Type', 'message/rfc822');
    $this->get(CM_API.'/messages/'.$id.'/attachments/'.$message->attachments[0]->id.'/download')->assertOk();
});

test('the messages of another company are never listed or downloaded', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(CM_API.'/messages')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(CM_API.'/messages/'.$id)->assertNotFound();
    $this->get(CM_API.'/messages/'.$id.'/download/eml')->assertNotFound();
});
