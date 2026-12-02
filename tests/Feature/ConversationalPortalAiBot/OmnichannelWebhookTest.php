<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\Request as HttpRequest;
use Illuminate\Support\Facades\Http;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;

require_once __DIR__.'/PortalChatbotSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    pcbSetUp($this);
    $this->flushHeaders();
});

const PCB_HOOKS = '/api/v1/chatbot/webhooks';

test('a Telegram message opens a guest session and the answer goes back through the bot API', function (): void {
    Http::fake(['api.telegram.org/*' => Http::response(['ok' => true])]);
    $config = pcbChannel($this->tenant, ['channel' => 'telegram', 'name' => 'Telegram', 'credentials' => ['bot_token' => '123456:ABC']]);

    $this->withHeader('X-Telegram-Bot-Api-Secret-Token', 'whsec-0123456789abcdef')
        ->postJson(PCB_HOOKS.'/telegram/'.$config->public_key, ['message' => ['chat' => ['id' => 987654], 'text' => 'Come posso scaricare una fattura dal portale?']])
        ->assertOk()->assertJson(['ok' => true]);

    $session = CustomerChatSession::query()->firstOrFail();
    expect($session->channel)->toBe('telegram')->and($session->party_role)->toBe('guest')->and($session->account_id)->toBeNull()->and($session->external_identity)->toBe('987654')
        ->and($session->tenant_id)->toBe($this->tenant->id)->and($session->locale)->toBe('it-CH');

    Http::assertSent(fn (HttpRequest $request): bool => $request->url() === 'https://api.telegram.org/bot123456:ABC/sendMessage' && $request['chat_id'] === '987654' && str_contains((string) $request['text'], 'Documenti'));
});

test('a follow-up Telegram message continues the same session', function (): void {
    Http::fake(['api.telegram.org/*' => Http::response(['ok' => true])]);
    $config = pcbChannel($this->tenant, ['channel' => 'telegram', 'name' => 'Telegram', 'credentials' => ['bot_token' => '123456:ABC']]);
    $call = fn (string $text) => $this->withHeader('X-Telegram-Bot-Api-Secret-Token', 'whsec-0123456789abcdef')
        ->postJson(PCB_HOOKS.'/telegram/'.$config->public_key, ['message' => ['chat' => ['id' => 55], 'text' => $text]])->assertOk();

    $call('How can I pay an invoice online?');
    $call('And how can I follow an order?');

    expect(CustomerChatSession::query()->count())->toBe(1)->and(ChatbotMessage::query()->where('sender_type', 'user')->count())->toBe(2);
});

test('a chat identity is never trusted as a customer: orders and invoices stay behind the portal sign-in', function (): void {
    Http::fake(['api.telegram.org/*' => Http::response(['ok' => true])]);
    pcbOrder($this->tenant, $this->alice, 'SO-2027-0001');
    $config = pcbChannel($this->tenant, ['channel' => 'telegram', 'name' => 'Telegram', 'credentials' => ['bot_token' => '123456:ABC']]);

    $this->withHeader('X-Telegram-Bot-Api-Secret-Token', 'whsec-0123456789abcdef')
        ->postJson(PCB_HOOKS.'/telegram/'.$config->public_key, ['message' => ['chat' => ['id' => 77], 'text' => 'Where is my order SO-2027-0001?']])->assertOk();

    $answer = ChatbotMessage::query()->where('sender_type', 'assistant')->latest('sequence')->firstOrFail();
    expect($answer->content)->toContain('sign in to the portal')->and($answer->cards)->toBeNull();
});

test('a Telegram call with the wrong secret, an unknown key or a disabled channel is refused', function (): void {
    $config = pcbChannel($this->tenant, ['channel' => 'telegram', 'name' => 'Telegram']);
    $disabled = pcbChannel($this->tenant, ['channel' => 'telegram', 'name' => 'Off', 'is_enabled' => false]);
    $body = ['message' => ['chat' => ['id' => 1], 'text' => 'hello']];

    $this->withHeader('X-Telegram-Bot-Api-Secret-Token', 'wrong-secret')->postJson(PCB_HOOKS.'/telegram/'.$config->public_key, $body)->assertForbidden();
    $this->postJson(PCB_HOOKS.'/telegram/'.$config->public_key, $body)->assertForbidden();
    $this->withHeader('X-Telegram-Bot-Api-Secret-Token', 'whsec-0123456789abcdef')->postJson(PCB_HOOKS.'/telegram/unknown-key', $body)->assertNotFound();
    $this->withHeader('X-Telegram-Bot-Api-Secret-Token', 'whsec-0123456789abcdef')->postJson(PCB_HOOKS.'/telegram/'.$disabled->public_key, $body)->assertNotFound();
    $this->withHeader('X-Telegram-Bot-Api-Secret-Token', 'whsec-0123456789abcdef')->postJson(PCB_HOOKS.'/whatsapp/'.$config->public_key, $body)->assertNotFound();

    expect(CustomerChatSession::query()->count())->toBe(0);
});

test('the WhatsApp Business handshake answers the challenge only with the verify token', function (): void {
    $config = pcbChannel($this->tenant, ['channel' => 'whatsapp', 'name' => 'WhatsApp']);

    $this->get(PCB_HOOKS.'/whatsapp/'.$config->public_key.'?hub.mode=subscribe&hub.verify_token=whsec-0123456789abcdef&hub.challenge=CHALLENGE-42')->assertOk()->assertSee('CHALLENGE-42');
    $this->get(PCB_HOOKS.'/whatsapp/'.$config->public_key.'?hub.mode=subscribe&hub.verify_token=nope&hub.challenge=CHALLENGE-42')->assertForbidden();
});

test('a signed WhatsApp message is answered through the Graph API and a forged one is refused', function (): void {
    Http::fake(['graph.facebook.com/*' => Http::response(['messages' => [['id' => 'wamid.1']]])]);
    $config = pcbChannel($this->tenant, ['channel' => 'whatsapp', 'name' => 'WhatsApp', 'credentials' => ['phone_number_id' => '555000', 'access_token' => 'EAAG-token', 'app_secret' => 'app-secret-xyz']]);
    $payload = ['entry' => [['changes' => [['value' => ['messages' => [['from' => '41790000000', 'type' => 'text', 'text' => ['body' => 'How can I pay an invoice online?']]]]]]]]];
    $body = json_encode($payload, JSON_THROW_ON_ERROR);
    $signature = 'sha256='.hash_hmac('sha256', $body, 'app-secret-xyz');

    $this->call('POST', PCB_HOOKS.'/whatsapp/'.$config->public_key, [], [], [], ['CONTENT_TYPE' => 'application/json', 'HTTP_X_HUB_SIGNATURE_256' => 'sha256='.hash_hmac('sha256', $body, 'other-secret')], $body)->assertForbidden();
    expect(CustomerChatSession::query()->count())->toBe(0);

    $this->call('POST', PCB_HOOKS.'/whatsapp/'.$config->public_key, [], [], [], ['CONTENT_TYPE' => 'application/json', 'HTTP_X_HUB_SIGNATURE_256' => $signature], $body)->assertOk();

    expect(CustomerChatSession::query()->firstOrFail()->external_identity)->toBe('41790000000');
    Http::assertSent(fn (HttpRequest $request): bool => $request->url() === 'https://graph.facebook.com/v21.0/555000/messages' && $request['to'] === '41790000000' && $request->hasHeader('Authorization', 'Bearer EAAG-token'));
});

test('an operator reply reaches the person on the external channel', function (): void {
    Http::fake(['api.telegram.org/*' => Http::response(['ok' => true])]);
    $config = pcbChannel($this->tenant, ['channel' => 'telegram', 'name' => 'Telegram', 'credentials' => ['bot_token' => '123456:ABC']]);
    $this->withHeader('X-Telegram-Bot-Api-Secret-Token', 'whsec-0123456789abcdef')
        ->postJson(PCB_HOOKS.'/telegram/'.$config->public_key, ['message' => ['chat' => ['id' => 42], 'text' => 'I want to talk to a human']])->assertOk();
    $handoff = HumanAgentHandoff::query()->firstOrFail();

    pcbAsStaff($this);
    $this->postJson(PCB_ADMIN.'/handoffs/'.$handoff->id.'/reply', ['message' => 'Hello, this is customer care.'])->assertCreated();

    Http::assertSent(fn (HttpRequest $request): bool => str_contains($request->url(), 'sendMessage') && $request['chat_id'] === '42' && $request['text'] === 'Hello, this is customer care.');
});
