<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\AccountsPayable\Models\ApOpenItem;
use Modules\ConversationalPortalAiBot\Models\AuthenticatedBotToolCall;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\ServiceManagement\Models\Ticket;

require_once __DIR__.'/PortalChatbotSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    pcbSetUp($this);
    $this->acme = pcbSupplier($this->tenant, ['company_name' => 'Acme Components SA']);
    $this->rival = pcbSupplier($this->tenant, ['company_name' => 'Rival Parts SA']);
});

/**
 * @param  array<string, mixed>  $overrides
 */
function pcbPurchaseOrder(object $test, object $supplier, string $number, array $overrides = []): PurchaseOrder
{
    return app(TenantContext::class)->runWithTenant($test->tenant, fn (): PurchaseOrder => PurchaseOrder::query()->create(array_merge([
        'tenant_id' => $test->tenant->id, 'supplier_id' => $supplier->id, 'order_number' => $number, 'po_number' => $number, 'date' => '2027-01-11', 'status' => 'approved',
        'currency' => 'CHF', 'total_net' => 2000, 'total_tax' => 162, 'total_gross' => 2162, 'total_amount' => 2162, 'expected_delivery_date' => '2027-01-28',
    ], $overrides)));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function pcbPayable(object $test, object $supplier, string $number, array $overrides = []): ApOpenItem
{
    return app(TenantContext::class)->runWithTenant($test->tenant, fn (): ApOpenItem => ApOpenItem::query()->create(array_merge([
        'tenant_id' => $test->tenant->id, 'supplier_id' => $supplier->id, 'source' => 'manual', 'kind' => 'invoice', 'document_number' => $number, 'document_date' => '2027-01-05',
        'due_date' => '2027-02-04', 'currency' => 'CHF', 'original_amount' => 1500, 'paid_amount' => 500, 'open_amount' => 1000, 'status' => 'open',
    ], $overrides)));
}

test('a supplier asks about the purchase orders addressed to them and never sees those of another supplier', function (): void {
    pcbPurchaseOrder($this, $this->acme, 'PO-2027-0001');
    pcbPurchaseOrder($this, $this->rival, 'PO-2027-0099', ['total_gross' => 9999, 'total_amount' => 9999]);
    $client = pcbAsSupplier($this, $this->acme);
    $session = pcbStart($client, PCB_SUPPLIER);

    $own = collect(pcbSay($client, PCB_SUPPLIER, $session['id'], 'Where is my order PO-2027-0001?')['messages'])->firstWhere('sender_type', 'assistant');
    $foreign = collect(pcbSay($client, PCB_SUPPLIER, $session['id'], 'Where is my order PO-2027-0099?')['messages'])->firstWhere('sender_type', 'assistant');

    expect($own['content'])->toContain('PO-2027-0001')->and($own['content'])->toContain('CHF 2162.00')->and($own['content'])->toContain('2027-01-28')->and($own['cards'][0]['payload']['kind'])->toBe('purchase_order')
        ->and($foreign['content'])->toContain('no order matching')->and($foreign['content'])->not->toContain('9999');

    $stored = CustomerChatSession::query()->findOrFail($session['id']);
    expect($stored->party_role)->toBe('supplier')->and($stored->account_id)->toBe($this->acme->id);
});

test('a supplier sees what the company still owes them, without payment or download actions', function (): void {
    pcbPayable($this, $this->acme, 'SUP-INV-77');
    pcbPayable($this, $this->rival, 'RIV-INV-1', ['open_amount' => 4242, 'original_amount' => 4242, 'paid_amount' => 0]);
    $client = pcbAsSupplier($this, $this->acme);
    $session = pcbStart($client, PCB_SUPPLIER);

    $answer = collect(pcbSay($client, PCB_SUPPLIER, $session['id'], 'Which of my invoices are still open?')['messages'])->firstWhere('sender_type', 'assistant');
    $cards = collect($answer['cards']);

    expect($answer['content'])->toContain('CHF 1000.00')->and($answer['content'])->toContain('SUP-INV-77')->and($answer['content'])->not->toContain('4242')
        ->and($cards->pluck('type')->unique()->all())->toBe(['invoice_card'])->and($cards[0]['payload']['download_url'])->toBeNull()->and($cards[0]['payload']['payment_methods'])->toBe([]);
});

test('a supplier cannot start a payment, and cannot ask for the stock and prices of the catalogue', function (): void {
    $invoice = pcbInvoice($this->tenant, $this->alice, 'INV-2027-001');
    pcbProduct($this->tenant, 'INV-5K', 'Inverter 5kW', 500.0, 12.0);
    $client = pcbAsSupplier($this, $this->acme);
    $session = pcbStart($client, PCB_SUPPLIER);

    $client->postJson(PCB_SUPPLIER.'/sessions/'.$session['id'].'/cards/payment-intent', ['invoice_id' => $invoice->id])->assertForbidden();
    $client->postJson(PCB_SUPPLIER.'/sessions/'.$session['id'].'/cards/invoice-download', ['invoice_id' => $invoice->id])->assertForbidden();

    $answer = collect(pcbSay($client, PCB_SUPPLIER, $session['id'], 'Price and stock for INV-5K please')['messages'])->firstWhere('sender_type', 'assistant');
    expect($answer['content'])->toContain('sign in')->and($answer['cards'])->toBe([]);
});

test('a supplier opens a request on the helpdesk linked to their contact', function (): void {
    $order = pcbPurchaseOrder($this, $this->acme, 'PO-2027-0001');
    $client = pcbAsSupplier($this, $this->acme);
    $session = pcbStart($client, PCB_SUPPLIER);

    $answer = collect(pcbSay($client, PCB_SUPPLIER, $session['id'], 'I want to open a ticket about the delivery of PO-2027-0001')['messages'])->firstWhere('sender_type', 'assistant');
    $card = $answer['cards'][0]['payload'];
    $ticket = Ticket::query()->where('ticket_number', $card['ticket_number'])->firstOrFail();

    expect($card['related'])->toBe(['type' => 'purchase_order', 'id' => $order->id, 'number' => 'PO-2027-0001'])->and($ticket->customer_id)->toBe($this->acme->contact_id)
        ->and($ticket->tenant_id)->toBe($this->tenant->id);
});

test('a supplier token of one company never opens a chat of another company or another supplier', function (): void {
    $acme = pcbAsSupplier($this, $this->acme);
    $session = pcbStart($acme, PCB_SUPPLIER);

    $rival = pcbAsSupplier($this, $this->rival);
    $rival->getJson(PCB_SUPPLIER.'/sessions/'.$session['id'].'/messages')->assertNotFound();

    $this->flushHeaders();
    $this->getJson(PCB_SUPPLIER.'/sessions/'.$session['id'].'/messages')->assertUnauthorized();
    $this->withHeader('X-Supplier-Token', 'not-a-real-token')->getJson(PCB_SUPPLIER.'/sessions/'.$session['id'].'/messages')->assertUnauthorized();
});

test('an anonymous visitor chats through the public key of the widget and keeps a private access token', function (): void {
    pcbProduct($this->tenant, 'INV-5K', 'Inverter 5kW', 500.0, 12.0);
    $config = pcbChannel($this->tenant, ['channel' => 'web', 'name' => 'Website']);
    $this->flushHeaders();
    $base = PCB_PUBLIC.'/'.$config->public_key;

    $this->getJson($base.'/widget-config')->assertOk()->assertJsonPath('data.channel', 'web');
    $session = pcbStart($this, $base);
    expect($session['token'])->toHaveLength(48);

    $stored = CustomerChatSession::query()->findOrFail($session['id']);
    expect($stored->party_role)->toBe('guest')->and($stored->account_id)->toBeNull()->and($stored->access_token_hash)->toBe(hash('sha256', $session['token']))->and($stored->channel)->toBe('web');

    $this->flushHeaders();
    $this->postJson($base.'/sessions/'.$session['id'].'/messages', ['message' => 'Price and stock for INV-5K please'])->assertNotFound();
    $this->flushHeaders();
    $this->withHeader('X-Chat-Session-Token', 'wrong-token')->postJson($base.'/sessions/'.$session['id'].'/messages', ['message' => 'Price and stock for INV-5K please'])->assertNotFound();

    $this->flushHeaders();
    $answer = collect(pcbSay($this, $base, $session['id'], 'Price and stock for INV-5K please', $session['token'])['messages'])->firstWhere('sender_type', 'assistant');
    expect($answer['content'])->toContain('12 pcs available')->and($answer['cards'][0]['type'])->toBe('stock_availability_card');
});

test('a visitor gets the public list price and no customer data, and is sent to sign in for orders and invoices', function (): void {
    pcbOrder($this->tenant, $this->alice, 'SO-2027-0001');
    pcbInvoice($this->tenant, $this->alice, 'INV-2027-001');
    $config = pcbChannel($this->tenant, ['channel' => 'web', 'name' => 'Website']);
    $this->flushHeaders();
    $base = PCB_PUBLIC.'/'.$config->public_key;
    $session = pcbStart($this, $base);

    $orders = collect(pcbSay($this, $base, $session['id'], 'Where is my order SO-2027-0001?', $session['token'])['messages'])->firstWhere('sender_type', 'assistant');
    $this->flushHeaders();
    $invoices = collect(pcbSay($this, $base, $session['id'], 'Show my open invoices', $session['token'])['messages'])->firstWhere('sender_type', 'assistant');

    expect($orders['content'])->toContain('sign in to the portal')->and($orders['content'])->not->toContain('SO-2027-0001')->and($invoices['content'])->toContain('sign in to the portal')->and($invoices['cards'])->toBe([]);
});

test('a visitor can ask for a human and the dossier carries no account', function (): void {
    $config = pcbChannel($this->tenant, ['channel' => 'web', 'name' => 'Website']);
    $this->flushHeaders();
    $base = PCB_PUBLIC.'/'.$config->public_key;
    $session = pcbStart($this, $base);

    $this->flushHeaders();
    $this->withHeader('X-Chat-Session-Token', $session['token'])->postJson($base.'/sessions/'.$session['id'].'/handoff')->assertOk()->assertJsonPath('data.handoff.status', 'queued');

    expect(HumanAgentHandoff::query()->firstOrFail()->summary['account_id'])->toBeNull();
});

test('the public widget of a disabled or unknown key does not exist', function (): void {
    $off = pcbChannel($this->tenant, ['channel' => 'web', 'name' => 'Off', 'is_enabled' => false]);
    $portalKey = pcbChannel($this->tenant, ['channel' => 'portal', 'name' => 'Portal']);
    $this->flushHeaders();

    $this->postJson(PCB_PUBLIC.'/'.$off->public_key.'/sessions', [])->assertNotFound();
    $this->postJson(PCB_PUBLIC.'/unknown/sessions', [])->assertNotFound();
    $this->postJson(PCB_PUBLIC.'/'.$portalKey->public_key.'/sessions', [])->assertNotFound();
    expect(AuthenticatedBotToolCall::query()->count())->toBe(0);
});

test('a language picked in the widget in the middle of the conversation applies from the next message and is not overridden by detection', function (): void {
    $client = pcbAsSupplier($this, $this->acme);
    $session = pcbStart($client, PCB_SUPPLIER, 'en');

    $german = $client->withHeader('X-Chat-Locale', 'de-CH')->postJson(PCB_SUPPLIER.'/sessions/'.$session['id'].'/messages', ['message' => 'Where is my order PO-2027-0001?'])->assertOk();

    expect($german->json('data.session.locale'))->toBe('de-CH');

    $stored = CustomerChatSession::query()->findOrFail($session['id']);
    expect($stored->locale)->toBe('de-CH')->and($stored->metadata['locale_pinned'] ?? null)->toBeTrue();

    // An English sentence does not switch a language the user picked.
    $again = $client->withHeader('X-Chat-Locale', 'de-CH')->postJson(PCB_SUPPLIER.'/sessions/'.$session['id'].'/messages', ['message' => 'Which of my invoices are still open?'])->assertOk();
    expect($again->json('data.session.locale'))->toBe('de-CH');
});

test('a language the channel does not enable is ignored', function (): void {
    $client = pcbAsSupplier($this, $this->acme);
    $session = pcbStart($client, PCB_SUPPLIER, 'en');

    $response = $client->withHeader('X-Chat-Locale', 'xx-XX')->postJson(PCB_SUPPLIER.'/sessions/'.$session['id'].'/messages', ['message' => 'Hello there'])->assertOk();

    expect($response->json('data.session.locale'))->toBe('en')
        ->and(CustomerChatSession::query()->findOrFail($session['id'])->metadata['locale_pinned'] ?? null)->toBeNull();
});
