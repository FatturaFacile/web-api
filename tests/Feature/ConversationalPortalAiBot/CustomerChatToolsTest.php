<?php

declare(strict_types=1);

use App\Models\DeliveryNote;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\URL;
use Modules\ConversationalPortalAiBot\Models\AuthenticatedBotToolCall;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;
use Modules\ServiceManagement\Models\Ticket;

require_once __DIR__.'/PortalChatbotSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    pcbSetUp($this);
});

test('a signed-in customer starts a session bound to their account and is greeted in the chosen language', function (): void {
    $client = pcbAsCustomer($this, $this->alice);

    $data = $client->postJson(PCB_PORTAL.'/sessions', ['locale' => 'de-CH'])->assertCreated()->json('data');

    expect($data['session']['party_role'])->toBe('customer')->and($data['session']['locale'])->toBe('de-CH')->and($data['session']['channel'])->toBe('portal')
        ->and($data['access_token'])->toBeNull()
        ->and($data['messages'])->toHaveCount(1)->and($data['messages'][0]['sender_type'])->toBe('assistant')->and($data['messages'][0]['content'])->toContain('Guten Tag');
});

test('the status of an order comes from the database with its carrier, tracking code and expected delivery', function (): void {
    $order = pcbOrder($this->tenant, $this->alice, 'SO-2027-0001');
    app(TenantContext::class)->runWithTenant($this->tenant, fn () => DeliveryNote::create([
        'tenant_id' => $this->tenant->id, 'contact_id' => $this->alice->id, 'sales_order_id' => $order->id, 'ddt_number' => 'DDT-27-1', 'date' => '2027-01-12',
        'courier' => 'Swiss Post', 'tracking_number' => 'TRK123456', 'shipping_status' => 'shipped', 'shipped_at' => '2027-01-12 10:00:00',
    ]));
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    $data = pcbSay($client, PCB_PORTAL, $session['id'], 'Where is my order SO-2027-0001?');
    $answer = collect($data['messages'])->firstWhere('sender_type', 'assistant');

    expect($answer['content'])->toContain('SO-2027-0001')->and($answer['content'])->toContain('CHF 1081.00')->and($answer['content'])->toContain('TRK123456')->and($answer['content'])->toContain('2027-01-25')
        ->and($answer['guardrail_status'])->toBe('verified')
        ->and($answer['cards'][0]['type'])->toBe('order_shipment_card')
        ->and($answer['cards'][0]['payload']['shipment']['carrier'])->toBe('Swiss Post')
        ->and($answer['cards'][0]['payload']['lines'][0]['quantity'])->toEqual(2);

    $audit = AuthenticatedBotToolCall::query()->where('tool_name', 'get_order_and_shipment_status')->firstOrFail();
    expect($audit->outcome)->toBe('executed')->and($audit->context_account_id)->toBe($this->alice->id)->and($audit->context_tenant_id)->toBe($this->tenant->id)
        ->and($audit->party_role)->toBe('customer')->and($audit->result_hash)->not->toBeNull();
});

test('stock and the net price of the customer price list are read from the transactional data', function (): void {
    $product = pcbProduct($this->tenant, 'INV-5K', 'Inverter 5kW', 500.0, 12.0);
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    $data = pcbSay($client, PCB_PORTAL, $session['id'], 'Price and stock for INV-5K please');
    $answer = collect($data['messages'])->firstWhere('sender_type', 'assistant');

    expect($answer['content'])->toContain('12 pcs available')->and($answer['content'])->toContain('CHF 500.00')
        ->and($answer['cards'][0]['type'])->toBe('stock_availability_card')->and($answer['cards'][0]['payload']['available_qty'])->toEqual(12)
        ->and($product->sku)->toBe('INV-5K');
});

test('open invoices come with a signed PDF link and the payment methods of the jurisdiction', function (): void {
    $invoice = pcbInvoice($this->tenant, $this->alice, 'INV-2027-001', ['total_paid' => 100]);
    pcbInvoice($this->tenant, $this->alice, 'INV-2026-099', ['payment_status' => 'paid', 'total_paid' => 864.8]);
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    $data = pcbSay($client, PCB_PORTAL, $session['id'], 'Show my open invoices');
    $answer = collect($data['messages'])->firstWhere('sender_type', 'assistant');
    $card = collect($answer['cards'])->firstWhere('type', 'invoice_card')['payload'];
    $pay = collect($answer['cards'])->firstWhere('type', 'payment_link_card')['payload'];

    expect($answer['content'])->toContain('CHF 764.80')->and($card['invoice_number'])->toBe('INV-2027-001')->and($card['balance'])->toEqual(764.8)
        ->and($pay['methods'])->toBe(['twint', 'card'])->and($card['download_url'])->toContain('/api/v1/chatbot/files/invoices/'.$invoice->id)->and($card['download_url'])->toContain('signature=');

    $this->flushHeaders();
    $this->get($card['download_url'])->assertOk()->assertHeader('Content-Type', 'application/pdf');
});

test('a tampered or foreign signed link never opens an invoice', function (): void {
    $invoice = pcbInvoice($this->tenant, $this->alice, 'INV-2027-002');

    $foreign = URL::temporarySignedRoute('portal-chatbot.files.invoice', now()->addMinutes(5), ['invoice' => $invoice->id, 't' => $this->tenant->id, 'a' => $this->bob->id]);
    $unsigned = '/api/v1/chatbot/files/invoices/'.$invoice->id.'?t='.$this->tenant->id.'&a='.$this->alice->id;
    $expired = URL::temporarySignedRoute('portal-chatbot.files.invoice', now()->subMinute(), ['invoice' => $invoice->id, 't' => $this->tenant->id, 'a' => $this->alice->id]);
    $this->flushHeaders();

    $this->get($foreign)->assertNotFound();
    $this->get($unsigned)->assertForbidden();
    $this->get($expired)->assertForbidden();
});

test('the invoice card opens a fresh download link and a payment page for the own invoice only', function (): void {
    $mine = pcbInvoice($this->tenant, $this->alice, 'INV-2027-003');
    $theirs = pcbInvoice($this->tenant, $this->bob, 'INV-2027-004');
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/cards/invoice-download', ['invoice_id' => $mine->id])->assertOk()->assertJsonStructure(['data' => ['url', 'expires_in_minutes']]);
    $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/cards/invoice-download', ['invoice_id' => $theirs->id])->assertNotFound();
    $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/cards/payment-intent', ['invoice_id' => $theirs->id, 'payment_method' => 'twint'])->assertNotFound();
    $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/cards/payment-intent', ['invoice_id' => $mine->id, 'payment_method' => 'bitcoin'])->assertUnprocessable();
});

test('a support request is opened on the helpdesk for the signed-in account and shows its ticket card', function (): void {
    $order = pcbOrder($this->tenant, $this->alice, 'SO-2027-0002');
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    $data = pcbSay($client, PCB_PORTAL, $session['id'], 'I want to open a ticket: the inverter of order SO-2027-0002 is defective');
    $answer = collect($data['messages'])->firstWhere('sender_type', 'assistant');
    $card = $answer['cards'][0];

    expect($card['type'])->toBe('ticket_created_card')->and($card['payload']['category'])->toBe('defective_goods')->and($card['payload']['priority'])->toBe('high')
        ->and($card['payload']['related']['id'])->toBe($order->id)->and($answer['content'])->toContain($card['payload']['ticket_number']);

    $ticket = Ticket::query()->where('ticket_number', $card['payload']['ticket_number'])->firstOrFail();
    expect($ticket->customer_id)->toBe($this->alice->id)->and($ticket->tenant_id)->toBe($this->tenant->id)->and($ticket->source)->toBe('chatbot');
});

test('an appointment is offered from the free slots of the calendar and booked only inside that grid', function (): void {
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    $slots = pcbSay($client, PCB_PORTAL, $session['id'], 'I would like an appointment on 2027-01-19');
    $offered = collect($slots['messages'])->firstWhere('sender_type', 'assistant')['cards'][0]['payload']['slots'];
    expect($offered)->toContain('2027-01-19 09:00')->and($offered)->toContain('2027-01-19 10:00');

    $booked = pcbSay($client, PCB_PORTAL, $session['id'], 'Please book an appointment on 2027-01-19 at 10:00');
    $card = collect($booked['messages'])->firstWhere('sender_type', 'assistant')['cards'][0];
    expect($card['type'])->toBe('appointment_card')->and($card['payload']['starts_at'])->toContain('2027-01-19T10:00');

    $again = pcbSay($client, PCB_PORTAL, $session['id'], 'Please book an appointment on 2027-01-19 at 10:00');
    $slotsLeft = collect($again['messages'])->firstWhere('sender_type', 'assistant')['cards'][0]['payload']['slots'];
    expect($slotsLeft)->not->toContain('2027-01-19 10:00');

    $outside = pcbSay($client, PCB_PORTAL, $session['id'], 'Please book an appointment on 2027-01-19 at 23:00');
    expect(collect($outside['messages'])->firstWhere('sender_type', 'assistant')['cards'][0]['type'])->toBe('appointment_card');
});

test('the documentation is searched in the language of the conversation with citations', function (): void {
    $client = pcbAsCustomer($this, $this->alice);
    $it = pcbStart($client, PCB_PORTAL, 'it-CH');
    $de = pcbStart($client, PCB_PORTAL, 'de-CH');

    $italian = collect(pcbSay($client, PCB_PORTAL, $it['id'], 'Come posso scaricare una fattura dal portale?')['messages'])->firstWhere('sender_type', 'assistant');
    $german = collect(pcbSay($client, PCB_PORTAL, $de['id'], 'Wie lade ich eine Rechnung im Portal herunter?')['messages'])->firstWhere('sender_type', 'assistant');

    expect($italian['content'])->toContain('Documenti')->and($italian['citations'][0]['document_title'])->toBe('FAQ del portale clienti')
        ->and($german['content'])->toContain('Dokumente')->and($german['citations'][0]['document_title'])->toBe('FAQ des Kundenportals')
        ->and($italian['cards'][0]['type'])->toBe('rag_citation_card');
});

test('the conversation language is detected from the first message when the channel enables it', function (): void {
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL, 'en');

    $data = pcbSay($client, PCB_PORTAL, $session['id'], 'Vorrei sapere dove è il mio ordine SO-9999');

    expect($data['session']['locale'])->toBe('it-CH');
});

test('messages are polled after a sequence number and the conversation can be rated', function (): void {
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);
    pcbSay($client, PCB_PORTAL, $session['id'], 'Hello there, what can you do for me?');

    $all = $client->getJson(PCB_PORTAL.'/sessions/'.$session['id'].'/messages')->assertOk()->json('data.messages');
    $later = $client->getJson(PCB_PORTAL.'/sessions/'.$session['id'].'/messages?after='.$all[1]['sequence'])->assertOk()->json('data.messages');

    expect($all)->toHaveCount(3)->and($later)->toHaveCount(1);

    $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/rating', ['rating' => 5, 'comment' => 'Great'])->assertOk()->assertJsonPath('data.rating', 5);
    $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/rating', ['rating' => 9])->assertUnprocessable();
});

test('the raw message is kept apart from the sanitized one that reaches the model', function (): void {
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    pcbSay($client, PCB_PORTAL, $session['id'], "Hello <script>alert(1)</script>   there\u{200B}!");

    $stored = ChatbotMessage::query()->where('session_id', $session['id'])->where('sender_type', 'user')->firstOrFail();
    expect($stored->sanitized_content)->toBe('Hello alert(1) there!')->and($stored->content)->toContain('<script>');
});

test('messages sent too fast are refused by the channel rate limit', function (): void {
    pcbChannel($this->tenant, ['rate_limit_per_minute' => 2]);
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    pcbSay($client, PCB_PORTAL, $session['id'], 'One question about the warranty please');
    pcbSay($client, PCB_PORTAL, $session['id'], 'Another question about the warranty please');

    $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/messages', ['message' => 'And a third question about warranty'])->assertStatus(429);
});

test('a disabled channel turns the assistant off for the portal', function (): void {
    pcbChannel($this->tenant, ['is_enabled' => false]);
    $client = pcbAsCustomer($this, $this->alice);

    $client->postJson(PCB_PORTAL.'/sessions', [])->assertForbidden();
});
