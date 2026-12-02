<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ConversationalPortalAiBot\Application\Contracts\KnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Infrastructure\Knowledge\DriverAwareKnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Infrastructure\Knowledge\LexicalKnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\ConversationalPortalAiBot\Models\ChatbotKnowledgeChunk;

require_once __DIR__.'/PortalChatbotSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    pcbSetUp($this);
});

function pcbChannelPayload(array $overrides = []): array
{
    return array_merge([
        'name' => 'Customer portal', 'channel' => 'portal', 'enabled_locales' => ['it-CH', 'de-CH', 'fr-CH', 'en'], 'default_locale' => 'de-CH',
        'persona' => ['name' => 'Fatti', 'tone' => 'friendly'], 'handoff_sentiment_threshold' => -0.5, 'max_fallback_turns' => 2, 'rate_limit_per_minute' => 10,
        'human_request_triggers' => ['reclamo'], 'allowed_tools' => ['customer' => ['search_technical_docs_and_faqs'], 'guest' => ['search_technical_docs_and_faqs']],
        'business_hours' => ['timezone' => 'Europe/Zurich', 'windows' => [['days' => [1, 2, 3, 4, 5], 'from' => '08:00', 'to' => '17:00']]],
        'widget_appearance' => ['primary_color' => '#0a7cff', 'position' => 'bottom-left'],
    ], $overrides);
}

test('the channels of the company are configured through the API and the secrets never come back', function (): void {
    pcbAsStaff($this);

    $created = $this->postJson(PCB_ADMIN.'/channels', pcbChannelPayload(['channel' => 'telegram', 'credentials' => ['bot_token' => '123456:ABC']]))->assertCreated()->json('data');

    expect($created['channel'])->toBe('telegram')->and($created['public_key'])->toHaveLength(40)->and($created['has_credentials'])->toBeTrue()->and($created['has_webhook_secret'])->toBeTrue()
        ->and($created['webhook_path'])->toBe('/api/v1/chatbot/webhooks/telegram/'.$created['public_key'])->and($created)->not->toHaveKeys(['credentials', 'webhook_secret'])
        ->and($created['handoff_sentiment_threshold'])->toEqual(-0.5)->and($created['allowed_tools']['customer'])->toBe(['search_technical_docs_and_faqs']);

    $stored = ChatbotChannelConfig::query()->findOrFail($created['id']);
    expect($stored->getRawOriginal('credentials'))->not->toContain('123456:ABC')->and($stored->credentials)->toBe(['bot_token' => '123456:ABC']);

    $this->putJson(PCB_ADMIN.'/channels/'.$created['id'], ['name' => 'Telegram support', 'is_enabled' => false])->assertOk()->assertJsonPath('data.name', 'Telegram support')->assertJsonPath('data.is_enabled', false);
    $rotated = $this->postJson(PCB_ADMIN.'/channels/'.$created['id'].'/rotate-key')->assertOk()->json('data.public_key');
    expect($rotated)->not->toBe($created['public_key']);

    $this->getJson(PCB_ADMIN.'/channels')->assertOk()->assertJsonCount(1, 'data');
    $this->deleteJson(PCB_ADMIN.'/channels/'.$created['id'])->assertOk();
    $this->getJson(PCB_ADMIN.'/channels')->assertOk()->assertJsonCount(0, 'data');
});

test('a channel configuration with an unknown locale, role or a default language that is switched off is refused', function (): void {
    pcbAsStaff($this);

    $this->postJson(PCB_ADMIN.'/channels', pcbChannelPayload(['enabled_locales' => ['it-CH', 'es-ES']]))->assertUnprocessable()->assertJsonValidationErrors(['enabled_locales.1']);
    $this->postJson(PCB_ADMIN.'/channels', pcbChannelPayload(['default_locale' => 'fr-CH', 'enabled_locales' => ['it-CH', 'en']]))->assertUnprocessable()->assertJsonValidationErrors(['default_locale']);
    $this->postJson(PCB_ADMIN.'/channels', pcbChannelPayload(['allowed_tools' => ['admin' => ['search_technical_docs_and_faqs']]]))->assertUnprocessable()->assertJsonValidationErrors(['allowed_tools']);
    $this->postJson(PCB_ADMIN.'/channels', pcbChannelPayload(['channel' => 'sms']))->assertUnprocessable()->assertJsonValidationErrors(['channel']);
    $this->postJson(PCB_ADMIN.'/channels', pcbChannelPayload(['handoff_sentiment_threshold' => -3]))->assertUnprocessable();
});

test('the options list the five locales, the channels, the roles and the tools', function (): void {
    pcbAsStaff($this);

    $options = $this->getJson(PCB_ADMIN.'/options')->assertOk()->json('data');

    expect($options['locales'])->toBe(['it-CH', 'de-CH', 'fr-CH', 'en', 'it-IT'])->and($options['channels'])->toBe(['portal', 'web', 'whatsapp', 'telegram'])->and($options['roles'])->toBe(['customer', 'supplier', 'guest'])
        ->and($options['tools'])->toContain('get_order_and_shipment_status', 'check_item_stock_and_pricing', 'get_account_statement_and_invoices', 'create_support_or_rma_ticket', 'book_service_or_sales_appointment', 'search_technical_docs_and_faqs')
        ->and($options['tool_matrix']['guest'])->toBe(['check_item_stock_and_pricing', 'search_technical_docs_and_faqs']);
});

test('the channels of one company are invisible to another', function (): void {
    $mine = pcbChannel($this->tenant, ['name' => 'Mine']);
    pcbChannel($this->otherTenant, ['name' => 'Theirs']);
    pcbAsStaff($this);

    $this->getJson(PCB_ADMIN.'/channels')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $mine->id);
});

test('the portal widget reads the language and the persona of the channel', function (): void {
    pcbChannel($this->tenant, ['enabled_locales' => ['it-CH', 'en'], 'default_locale' => 'it-CH', 'persona' => ['name' => 'Giulia', 'tone' => 'formal', 'secret' => 'x'], 'widget_appearance' => ['primary_color' => '#112233']]);
    $client = pcbAsCustomer($this, $this->alice);

    $config = $client->getJson(PCB_PORTAL.'/widget-config')->assertOk()->json('data');
    $session = $client->postJson(PCB_PORTAL.'/sessions', ['locale' => 'it-CH'])->assertCreated()->json('data');

    expect($config['enabled_locales'])->toBe(['it-CH', 'en'])->and($config['persona'])->toBe(['name' => 'Giulia', 'tone' => 'formal'])->and($config['widget_appearance']['primary_color'])->toBe('#112233')
        ->and($session['messages'][0]['content'])->toContain('Giulia')->and($session['messages'][0]['content'])->toContain('Buongiorno');
});

test('a document is split into chunks, indexed per language and found by the widget in that language only', function (): void {
    pcbAsStaff($this);

    $saved = $this->postJson(PCB_ADMIN.'/knowledge/documents', [
        'source_type' => 'manual', 'source_id' => 'inverter-manual', 'locale' => 'it', 'title' => 'Manuale inverter 5kW',
        'sections' => [
            ['section_ref' => '3.2 Installazione', 'page_ref' => 'p. 14', 'content' => 'Il montaggio a parete dell inverter richiede una distanza minima libera attorno al dispositivo per la ventilazione.'],
            ['section_ref' => '5.1 Garanzia', 'page_ref' => 'p. 31', 'content' => 'La garanzia del produttore sull inverter copre difetti di fabbricazione.'],
        ],
    ])->assertCreated()->json('data');
    $this->postJson(PCB_ADMIN.'/knowledge/documents', ['source_type' => 'manual', 'source_id' => 'inverter-manual', 'locale' => 'de', 'title' => 'Handbuch Wechselrichter 5kW', 'content' => 'Die Wandmontage des Wechselrichters erfordert einen Mindestabstand fuer die Belueftung.'])->assertCreated();

    expect($saved['source_id'])->toBe('inverter-manual')->and($saved['chunks'])->toBe(2);

    $client = pcbAsCustomer($this, $this->alice);
    $it = pcbStart($client, PCB_PORTAL, 'it-CH');
    $de = pcbStart($client, PCB_PORTAL, 'de-CH');

    $italian = collect(pcbSay($client, PCB_PORTAL, $it['id'], 'Come funziona la garanzia del produttore sull inverter?')['messages'])->firstWhere('sender_type', 'assistant');
    $german = collect(pcbSay($client, PCB_PORTAL, $de['id'], 'Wie funktioniert die Wandmontage des Wechselrichters?')['messages'])->firstWhere('sender_type', 'assistant');

    expect($italian['citations'][0])->toMatchArray(['document_title' => 'Manuale inverter 5kW', 'section' => '5.1 Garanzia', 'page' => 'p. 31', 'source_type' => 'manual'])
        ->and($german['citations'][0]['document_title'])->toBe('Handbuch Wechselrichter 5kW')->and($german['content'])->toContain('Mindestabstand');
});

test('the knowledge base of one company is never searched for another, the global FAQs are shared', function (): void {
    pcbAsStaff($this);
    $this->postJson(PCB_ADMIN.'/knowledge/documents', ['source_type' => 'faq', 'locale' => 'en', 'title' => 'Secret price policy', 'content' => 'Our confidential margin policy for resellers is described here.'])->assertCreated();

    $retriever = app(KnowledgeRetriever::class);
    $own = $retriever->search($this->tenant->id, 'en', 'confidential margin policy resellers', 3);
    $other = $retriever->search($this->otherTenant->id, 'en', 'confidential margin policy resellers', 3);
    $shared = $retriever->search($this->otherTenant->id, 'en', 'download an invoice from the portal', 3);

    expect($own)->toHaveCount(1)->and($own[0]->documentTitle)->toBe('Secret price policy')->and($other)->toBe([])
        ->and($shared)->not->toBe([])->and($shared[0]->documentTitle)->toBe('Customer portal FAQ');
});

test('the documents are listed with their chunks, removed by language and re-indexed', function (): void {
    pcbAsStaff($this);
    $this->postJson(PCB_ADMIN.'/knowledge/documents', ['source_type' => 'warranty', 'source_id' => 'terms', 'locale' => 'en', 'title' => 'Warranty terms', 'content' => 'The warranty lasts for the period stated in the contract.'])->assertCreated();
    $this->postJson(PCB_ADMIN.'/knowledge/documents', ['source_type' => 'warranty', 'source_id' => 'terms', 'locale' => 'fr', 'title' => 'Conditions de garantie', 'content' => 'La garantie dure pendant la periode indiquee dans le contrat.'])->assertCreated();

    $documents = collect($this->getJson(PCB_ADMIN.'/knowledge/documents?source_type=warranty')->assertOk()->json('data'));
    expect($documents)->toHaveCount(2)->and($documents->pluck('locale')->sort()->values()->all())->toBe(['en', 'fr'])->and($documents->every(fn (array $document): bool => $document['is_global'] === false))->toBeTrue();

    $status = $this->getJson(PCB_ADMIN.'/knowledge/status')->assertOk()->json('data');
    expect($status['by_locale']['en'])->toBeGreaterThanOrEqual(6)->and($status['vector_search'])->toBeFalse();

    $reindex = $this->postJson(PCB_ADMIN.'/knowledge/reindex')->assertOk()->json('data');
    expect($reindex['chunks'])->toBe(2)->and($reindex['vector_search'])->toBeFalse();

    $this->deleteJson(PCB_ADMIN.'/knowledge/documents/warranty/terms?locale=fr')->assertOk()->assertJsonPath('data.removed', 1);
    expect(ChatbotKnowledgeChunk::query()->where('source_id', 'terms')->count())->toBe(1);

    $this->postJson(PCB_ADMIN.'/knowledge/documents', ['source_type' => 'warranty', 'locale' => 'en', 'title' => 'x'])->assertUnprocessable();
    $this->postJson(PCB_ADMIN.'/knowledge/documents', ['source_type' => 'diary', 'locale' => 'en', 'title' => 'x', 'content' => 'x'])->assertUnprocessable();
});

test('a long document is cut at paragraph boundaries into chunks of bounded size', function (): void {
    pcbAsStaff($this);
    $paragraph = str_repeat('Warranty sentence about the device. ', 15);

    $saved = $this->postJson(PCB_ADMIN.'/knowledge/documents', ['source_type' => 'manual', 'locale' => 'en', 'title' => 'Long manual', 'content' => implode("\n\n", array_fill(0, 6, $paragraph))])->assertCreated()->json('data');

    expect($saved['chunks'])->toBeGreaterThan(3)->and(ChatbotKnowledgeChunk::query()->where('source_id', $saved['source_id'])->get()->every(fn (ChatbotKnowledgeChunk $chunk): bool => mb_strlen($chunk->content) <= 900))->toBeTrue();
});

test('without the vector extension the retrieval is the portable lexical ranking', function (): void {
    expect(app(DriverAwareKnowledgeRetriever::class)->vectorAvailable())->toBeFalse()->and(app(KnowledgeRetriever::class))->toBeInstanceOf(DriverAwareKnowledgeRetriever::class)
        ->and(LexicalKnowledgeRetriever::normalize('Garanzia, Qualità: Überprüfung!'))->toBe('garanzia qualita uberprufung');
});
