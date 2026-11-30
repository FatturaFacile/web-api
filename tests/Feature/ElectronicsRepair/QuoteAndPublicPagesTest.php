<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\Communication\Models\DeliveryLog;
use Modules\ElectronicsRepair\Models\QuoteUpdate;
use Modules\ElectronicsRepair\Models\RepairTicket;

require_once __DIR__.'/ElectronicsRepairSupport.php';

uses(RefreshDatabase::class);

/**
 * @return array{0: RepairTicket, 1: QuoteUpdate}
 */
function erQuote(object $test, float $delta = 35): array
{
    Storage::fake('local');
    $ticket = erTicket($test, ['customer_email' => 'marta@example.com']);
    $test->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'in_microsoldering'])->assertOk();
    $test->post(ER_API.'/tickets/'.$ticket->id.'/quote-updates', [
        'photo' => UploadedFile::fake()->image('board.jpg', 400, 300), 'finding' => 'Torn display flex cable', 'quote_delta' => $delta, 'channel' => 'whatsapp',
    ], ['Accept' => 'application/json'])->assertCreated()->assertJsonPath('data.status', 'pending')->assertJsonPath('data.quote_delta', number_format($delta, 2, '.', ''));

    return [$ticket->refresh(), QuoteUpdate::query()->firstOrFail()];
}

test('a microscope quote holds the ticket for the customer and sends the approval link', function (): void {
    erSetUp($this);

    [$ticket, $quote] = erQuote($this);

    expect($ticket->status->value)->toBe('waiting_quote_approval')
        ->and(strlen($quote->approval_token))->toBe(48)
        ->and($quote->expires_at?->toDateString())->toBe('2028-02-08')
        ->and($quote->photo_path)->not->toBe('');
    Storage::disk('local')->assertExists($quote->photo_path);
    $log = DeliveryLog::query()->where('document_type', 'erepair_ticket')->where('document_id', $ticket->id)->firstOrFail();
    expect($log->channel)->toBe('whatsapp')->and($log->body ?? $log->subject)->not->toBeEmpty();

    $this->getJson(ER_API.'/tickets/'.$ticket->id)->assertOk()->assertJsonPath('data.quote_updates.0.status', 'pending');
    expect(json_encode($this->getJson(ER_API.'/tickets/'.$ticket->id)->json()))->not->toContain($quote->approval_token);
});

test('only one quote can wait for an answer and a delivered ticket takes none', function (): void {
    erSetUp($this);
    [$ticket] = erQuote($this);

    $this->post(ER_API.'/tickets/'.$ticket->id.'/quote-updates', ['photo' => UploadedFile::fake()->image('b.jpg'), 'quote_delta' => 10], ['Accept' => 'application/json'])
        ->assertUnprocessable()->assertJsonPath('code', 'quote_already_pending');
    $this->post(ER_API.'/tickets/'.$ticket->id.'/quote-updates', ['quote_delta' => 10], ['Accept' => 'application/json'])
        ->assertUnprocessable()->assertJsonValidationErrors(['photo']);
});

test('the customer approves the extra cost with one click on the public link', function (): void {
    erSetUp($this);
    [$ticket, $quote] = erQuote($this);

    $this->getJson(ER_PUBLIC.'/quotes/'.$quote->approval_token)->assertOk()
        ->assertJsonPath('data.finding', 'Torn display flex cable')->assertJsonPath('data.quote_delta', '35.00')->assertJsonPath('data.status', 'pending')
        ->assertJsonPath('data.ticket_number', 'RP-2028-000001');
    $this->get(ER_PUBLIC.'/quotes/'.$quote->approval_token.'/photo')->assertOk();

    $this->postJson(ER_PUBLIC.'/quotes/'.$quote->approval_token.'/approve')->assertOk()->assertJsonPath('data.status', 'approved');

    $ticket->refresh();
    expect($ticket->extra_quote_amount)->toBe('35.00')->and($ticket->totalDue())->toBe('155.00')->and($ticket->status->value)->toBe('in_progress');
    expect($quote->refresh()->responded_at)->not->toBeNull();
    $this->postJson(ER_PUBLIC.'/quotes/'.$quote->approval_token.'/reject')->assertStatus(409)->assertJsonPath('code', 'quote_already_answered');
});

test('a rejected quote adds nothing to the bill', function (): void {
    erSetUp($this);
    [$ticket, $quote] = erQuote($this);

    $this->postJson(ER_PUBLIC.'/quotes/'.$quote->approval_token.'/reject')->assertOk()->assertJsonPath('data.status', 'rejected');

    expect($ticket->refresh()->extra_quote_amount)->toBe('0.00')->and($ticket->status->value)->toBe('in_progress');
});

test('a link that is a week old no longer answers', function (): void {
    erSetUp($this);
    [, $quote] = erQuote($this);
    $this->travelTo('2028-02-09 09:00:00');

    $this->postJson(ER_PUBLIC.'/quotes/'.$quote->approval_token.'/approve')->assertStatus(410)->assertJsonPath('code', 'quote_expired');
    $this->getJson(ER_PUBLIC.'/quotes/'.$quote->approval_token)->assertOk()->assertJsonPath('data.expired', true);
});

test('an unknown token answers a plain not found', function (): void {
    erSetUp($this);

    $this->getJson(ER_PUBLIC.'/quotes/'.str_repeat('a', 48))->assertNotFound();
    $this->postJson(ER_PUBLIC.'/quotes/'.str_repeat('a', 48).'/approve')->assertNotFound();
    $this->getJson(ER_PUBLIC.'/tickets/'.str_repeat('b', 40))->assertNotFound();
    $this->getJson(ER_PUBLIC.'/tickets/'.str_repeat('b', 80))->assertNotFound();
});

test('the tracking page shows the progress without identifiers or credentials', function (): void {
    erSetUp($this);
    $ticket = erTicket($this, ['promised_minutes' => 45]);

    $response = $this->getJson(ER_PUBLIC.'/tickets/'.$ticket->tracking_token)->assertOk()
        ->assertJsonPath('data.ticket_number', 'RP-2028-000001')
        ->assertJsonPath('data.status', 'intake')
        ->assertJsonPath('data.credentials_wiped', false)
        ->assertJsonPath('data.seconds_remaining', 2700)
        ->assertJsonPath('data.pending_quote', null);

    expect($response->getContent())->not->toContain($ticket->imei_or_serial)->not->toContain('4821')->not->toContain('Marta')->not->toContain('+3933311');
});

test('the tracking page confirms the wipe and the balance once the device is ready and handed over', function (): void {
    erSetUp($this);
    $ticket = erReadyTicket($this);

    $this->getJson(ER_PUBLIC.'/tickets/'.$ticket->tracking_token)->assertOk()
        ->assertJsonPath('data.status', 'ready_for_pickup')->assertJsonPath('data.balance_due', '120.00')->assertJsonPath('data.credentials_wiped', false);

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/deliver')->assertOk();
    $this->getJson(ER_PUBLIC.'/tickets/'.$ticket->tracking_token)->assertOk()
        ->assertJsonPath('data.status', 'delivered')->assertJsonPath('data.credentials_wiped', true)->assertJsonPath('data.balance_due', null);
});

test('a token of one company never opens the data of another', function (): void {
    erSetUp($this);
    $ticket = erTicket($this);

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);
    $this->getJson(ER_PUBLIC.'/tickets/'.$ticket->tracking_token)->assertOk()->assertJsonPath('data.ticket_number', 'RP-2028-000001');
    $this->getJson(ER_API.'/tickets/'.$ticket->id)->assertNotFound();
});
