<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Storage;
use Modules\CertifiedMailNlpGateway\Application\Services\PreservationService;
use Modules\CertifiedMailNlpGateway\Domain\Enums\PreservationState;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\DigitalPreservation\Domain\Enums\BatchStatus;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatchItem;

require_once __DIR__.'/CertifiedMailSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    Storage::fake('preservation_worm');
    config(['filesystems.private_disk' => 'local', 'digital_preservation.pdfa_driver' => 'simulated']);
    cmSetUp($this);
    cmFakeVerifier();
    $this->account = cmAccount($this);
});

test('the cryptographic bundle goes to the digital preservation on demand: eml, daticert, signature, receipts and the custody manifest', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());

    $this->postJson(CM_API.'/messages/'.$id.'/preserve')->assertOk()
        ->assertJsonPath('data.preservation.state', 'batched')->assertJsonPath('data.preservation_state', 'batched');

    $message = CertifiedMessage::query()->findOrFail($id);
    $batch = PreservationBatch::query()->findOrFail($message->preservation_batch_id);
    $items = PreservationBatchItem::query()->where('preservation_batch_id', $batch->id)->get();

    expect($batch->document_category->value)->toBe('certified_mail')->and($batch->status)->toBe(BatchStatus::Draft)
        ->and($items->pluck('original_filename')->sort()->values()->all())->toBe(['custody-manifest.json', 'daticert.xml', 'message.eml', 'smime.p7s'])
        ->and($items->every(fn ($item): bool => $item->preservable_type === 'certified_message' && $item->preservable_id === $id))->toBeTrue()
        ->and($items->firstWhere('original_filename', 'message.eml')->sha256_hash)->toBe($message->eml_sha256)
        ->and($items->firstWhere('original_filename', 'message.eml')->document_type)->toBe('POSTA_ELETTRONICA_CERTIFICATA')
        ->and($message->preservation_hash)->toHaveLength(64);

    $manifest = json_decode((string) Storage::disk('preservation_worm')->get($items->firstWhere('original_filename', 'custody-manifest.json')->archive_path), true);
    expect($manifest['hashes']['eml'])->toBe($message->eml_sha256)->and($manifest['message']['message_id'])->toBe($message->message_id);
});

test('an envelope already in a batch cannot be preserved twice and only that message enters the batch', function (): void {
    $first = cmIngest($this, $this->account, cmPecEnvelope(['id' => 'one@pec.aruba.it']));
    $second = cmIngest($this, $this->account, cmPecEnvelope(['id' => 'two@pec.aruba.it']));

    $this->postJson(CM_API.'/messages/'.$first.'/preserve')->assertOk();
    $this->postJson(CM_API.'/messages/'.$first.'/preserve')->assertUnprocessable()->assertJsonPath('code', 'already_preserved');

    expect(PreservationBatchItem::query()->where('preservable_id', $second)->count())->toBe(0)->and(CertifiedMessage::query()->findOrFail($second)->preservation_state)->toBe(PreservationState::None);
});

test('the state of the message follows its batch until the conservator has it', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $this->postJson(CM_API.'/messages/'.$id.'/preserve')->assertOk();
    $message = CertifiedMessage::query()->findOrFail($id);

    PreservationBatch::query()->whereKey($message->preservation_batch_id)->update(['status' => BatchStatus::Dispatched->value, 'dispatched_at' => now()]);
    expect(app(PreservationService::class)->syncStates())->toBe(1);

    $message->refresh();
    expect($message->preservation_state)->toBe(PreservationState::Preserved)->and($message->preserved_at)->not->toBeNull();
    $this->getJson(CM_API.'/messages/'.$id)->assertOk()->assertJsonPath('data.preservation.state', 'preserved')->assertJsonFragment(['key' => 'preserved']);
});

test('the scheduled preservation collects the envelopes of the mailboxes that archive automatically', function (): void {
    $this->account->forceFill(['auto_archive' => true])->save();
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $other = cmIngest($this, cmAccount($this, ['address' => 'altra@pec.example.it', 'name' => 'Altra']), cmPecEnvelope(['id' => 'x@pec.aruba.it']));
    CertifiedMessage::query()->whereKey($other)->update(['preservation_state' => PreservationState::None->value]);

    $this->postJson('/api/v1/preservation/batches', ['document_category' => 'certified_mail', 'period_from' => '2027-01-01', 'period_to' => '2027-01-31'])->assertCreated()->assertJsonPath('data.item_count', 4);
    app(PreservationService::class)->syncStates();

    expect(CertifiedMessage::query()->findOrFail($id)->preservation_state)->toBe(PreservationState::Batched)->and(CertifiedMessage::query()->findOrFail($other)->preservation_state)->toBe(PreservationState::None);
    $this->getJson(CM_API.'/dashboard-stats')->assertOk()->assertJsonPath('data.pending_preservation', 0);
});
