<?php

declare(strict_types=1);

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\ConversationalPortalAiBot\Application\Contracts\KnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionResult;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolCall;
use Modules\ConversationalPortalAiBot\Models\AuthenticatedBotToolCall;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;

require_once __DIR__.'/PortalChatbotSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    pcbSetUp($this);
});

/**
 * A customer who asked about an order and then for a person: the handoff of that conversation.
 *
 * @return array{session: string, handoff: string}
 */
function pcbEscalated(object $test): array
{
    pcbOrder($test->tenant, $test->alice, 'SO-2027-0001');
    $client = pcbAsCustomer($test, $test->alice);
    $session = pcbStart($client, PCB_PORTAL);
    pcbSay($client, PCB_PORTAL, $session['id'], 'Where is my order SO-2027-0001?');
    pcbSay($client, PCB_PORTAL, $session['id'], 'I want to talk to a human please');

    return ['session' => $session['id'], 'handoff' => HumanAgentHandoff::query()->where('session_id', $session['id'])->firstOrFail()->id];
}

test('an explicit request for a human hands the conversation over with a structured dossier', function (): void {
    $ids = pcbEscalated($this);
    $handoff = HumanAgentHandoff::query()->findOrFail($ids['handoff']);

    expect($handoff->trigger_reason)->toBe('explicit_request')->and($handoff->status)->toBe('queued')->and($handoff->priority)->toBe('normal')->and($handoff->queue)->toBe('customer_care')
        ->and($handoff->summary['category'])->toBe('orders')->and($handoff->summary['verified_entities'])->toBe(['SO-2027-0001'])->and($handoff->summary['actions_taken'])->toBe(['get_order_and_shipment_status'])
        ->and($handoff->summary['intent'])->toContain('human')->and($handoff->summary['party_role'])->toBe('customer')->and($handoff->summary['account_id'])->toBe($this->alice->id)
        ->and($handoff->sla_due_at->toDateTimeString())->toBe('2027-01-18 13:00:00')
        ->and(CustomerChatSession::query()->findOrFail($ids['session'])->status)->toBe('handed_off')
        ->and($handoff->helpdesk_ticket_id)->not->toBeNull();

    $last = ChatbotMessage::query()->where('session_id', $ids['session'])->orderByDesc('sequence')->firstOrFail();
    expect($last->sender_type)->toBe('system')->and($last->content)->toContain('customer care operator');
});

test('while a handoff is open the bot stays silent and the customer messages wait for the operator', function (): void {
    $ids = pcbEscalated($this);
    $gateway = pcbScriptModel([]);
    $client = pcbAsCustomer($this, $this->alice);

    $data = pcbSay($client, PCB_PORTAL, $ids['session'], 'Are you still there?');

    expect($data['messages'])->toHaveCount(1)->and($data['messages'][0]['sender_type'])->toBe('user')->and($data['handoff']['status'])->toBe('queued')->and($gateway->requests)->toBe([]);
});

test('a negative sentiment hands the conversation over, a very negative one as urgent', function (): void {
    pcbSentiment(-0.85);
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    pcbSay($client, PCB_PORTAL, $session['id'], 'This is unacceptable, nobody answers my emails');

    $handoff = HumanAgentHandoff::query()->firstOrFail();
    expect($handoff->trigger_reason)->toBe('negative_sentiment')->and($handoff->priority)->toBe('urgent')->and($handoff->sentiment_score)->toEqual(-0.85)
        ->and($handoff->sla_due_at->toDateTimeString())->toBe('2027-01-18 09:15:00')->and($handoff->summary['sentiment_trajectory'])->toEqual([-0.85]);
});

test('the sentiment threshold of the channel decides when a mild complaint escalates', function (): void {
    pcbChannel($this->tenant, ['handoff_sentiment_threshold' => -0.1]);
    pcbSentiment(-0.2);
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    pcbSay($client, PCB_PORTAL, $session['id'], 'I am a bit disappointed with the delay');

    expect(HumanAgentHandoff::query()->firstOrFail()->trigger_reason)->toBe('negative_sentiment');
});

test('repeated turns the bot does not understand end in a handoff for a complex query', function (): void {
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);
    pcbScriptModel(array_fill(0, 3, new ChatCompletionResult('Sorry, I am not sure.', [], 0, 0, false)));

    pcbSay($client, PCB_PORTAL, $session['id'], 'Something quite unusual about my account');
    pcbSay($client, PCB_PORTAL, $session['id'], 'Another unusual thing about my account');
    expect(HumanAgentHandoff::query()->count())->toBe(0);

    $third = pcbSay($client, PCB_PORTAL, $session['id'], 'And a third unusual thing about it');

    expect($third['handoff']['status'])->toBe('queued')->and(HumanAgentHandoff::query()->firstOrFail()->trigger_reason)->toBe('complex_query');
});

test('a failing tool hands the conversation over instead of guessing', function (): void {
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);
    app()->instance(KnowledgeRetriever::class, new class implements KnowledgeRetriever
    {
        public function search(string $tenantId, string $locale, string $query, int $limit): array
        {
            throw new RuntimeException('The search index is offline.');
        }
    });
    pcbScriptModel([new ChatCompletionResult(null, [new ToolCall('search_technical_docs_and_faqs', ['query' => 'warranty'])])]);

    pcbSay($client, PCB_PORTAL, $session['id'], 'What does the warranty cover exactly?');

    expect(HumanAgentHandoff::query()->firstOrFail()->trigger_reason)->toBe('tool_failure')
        ->and(AuthenticatedBotToolCall::query()->where('outcome', 'failed')->count())->toBe(1);
});

test('outside the business hours the customer is told the desk is closed and the request is queued', function (): void {
    pcbChannel($this->tenant, ['business_hours' => ['timezone' => 'Europe/Zurich', 'windows' => [['days' => [6, 7], 'from' => '08:00', 'to' => '12:00']]]]);
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    $data = $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/handoff')->assertOk()->json('data');

    expect(collect($data['messages'])->firstWhere('sender_type', 'system')['content'])->toContain('closed')->and(HumanAgentHandoff::query()->firstOrFail()->status)->toBe('queued');
});

test('asking twice for a person keeps one open handoff', function (): void {
    $client = pcbAsCustomer($this, $this->alice);
    $session = pcbStart($client, PCB_PORTAL);

    $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/handoff')->assertOk();
    $client->postJson(PCB_PORTAL.'/sessions/'.$session['id'].'/handoff')->assertOk();

    expect(HumanAgentHandoff::query()->count())->toBe(1);
});

test('the operator works the queue: list, dossier, claim, reply into the live chat and resolve', function (): void {
    $ids = pcbEscalated($this);
    pcbAsStaff($this);

    $queue = $this->getJson(PCB_ADMIN.'/handoffs')->assertOk();
    expect($queue->json('data'))->toHaveCount(1)->and($queue->json('data.0.id'))->toBe($ids['handoff']);

    $dossier = $this->getJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'])->assertOk()->json('data');
    expect($dossier['party']['name'])->toBe('Villa Paradiso')->and($dossier['party']['role'])->toBe('customer')->and($dossier['handoff']['summary']['category'])->toBe('orders')
        ->and(collect($dossier['messages'])->pluck('sender_type')->unique()->values()->all())->toContain('user', 'assistant', 'system')
        ->and(collect($dossier['tool_calls'])->pluck('tool_name')->all())->toContain('get_order_and_shipment_status')
        ->and($dossier['tool_calls'][0]['outcome'])->toBe('executed');

    $this->postJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'].'/claim')->assertOk()->assertJsonPath('data.status', 'assigned')->assertJsonPath('data.assigned_user_id', $this->staff->id);
    $this->postJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'].'/reply', ['message' => 'Hello, I am Marta from customer care.'])->assertCreated()->assertJsonPath('data.sender_type', 'human_agent');
    expect(HumanAgentHandoff::query()->findOrFail($ids['handoff'])->status)->toBe('in_progress');

    $customer = pcbAsCustomer($this, $this->alice);
    $poll = $customer->getJson(PCB_PORTAL.'/sessions/'.$ids['session'].'/messages')->assertOk()->json('data');
    $humanMessage = collect($poll['messages'])->firstWhere('sender_type', 'human_agent');
    expect($humanMessage['content'])->toBe('Hello, I am Marta from customer care.')->and($poll['handoff'])->toBe(['status' => 'in_progress', 'operator_assigned' => true]);

    pcbAsStaff($this);
    $this->postJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'].'/resolve', ['note' => 'Delivery confirmed to the customer'])->assertOk()->assertJsonPath('data.status', 'resolved');
    expect(CustomerChatSession::query()->findOrFail($ids['session'])->status)->toBe('resolved')->and(HumanAgentHandoff::query()->findOrFail($ids['handoff'])->resolution_note)->toBe('Delivery confirmed to the customer');

    $this->postJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'].'/reply', ['message' => 'Anything else?'])->assertUnprocessable();
});

test('a handoff taken by one operator cannot be answered by another', function (): void {
    $ids = pcbEscalated($this);
    pcbAsStaff($this);
    $this->postJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'].'/claim')->assertOk();

    $second = treasuryActor($this, 'accountant');
    expect($second->id)->not->toBe($this->staff->id);

    $this->postJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'].'/claim')->assertUnprocessable();
    $this->postJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'].'/reply', ['message' => 'Can I help?'])->assertUnprocessable();
});

test('the queue is filtered by priority and status and ordered by urgency', function (): void {
    $ids = pcbEscalated($this);
    pcbSentiment(-0.9);
    $other = pcbAsCustomer($this, $this->bob);
    $session = pcbStart($other, PCB_PORTAL);
    pcbSay($other, PCB_PORTAL, $session['id'], 'Terrible service, I am furious');

    pcbAsStaff($this);
    $all = $this->getJson(PCB_ADMIN.'/handoffs')->assertOk()->json('data');
    expect($all)->toHaveCount(2)->and($all[0]['priority'])->toBe('urgent')->and($all[1]['id'])->toBe($ids['handoff']);

    expect($this->getJson(PCB_ADMIN.'/handoffs?priority=normal')->json('data'))->toHaveCount(1)
        ->and($this->getJson(PCB_ADMIN.'/handoffs?status=resolved')->json('data'))->toHaveCount(0)
        ->and($this->getJson(PCB_ADMIN.'/handoffs?mine=1')->json('data'))->toHaveCount(0);
});

test('the console of another company sees none of these handoffs', function (): void {
    $ids = pcbEscalated($this);

    pcbAsStaff($this);
    $outsider = User::create(['name' => 'Outsider', 'email' => 'outsider@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $outsider->tenants()->attach($this->otherTenant->id, ['id' => (string) Str::uuid(), 'role' => 'accountant', 'permissions' => json_encode([])]);
    $this->flushHeaders();
    Sanctum::actingAs($outsider);
    $this->withHeader('X-Tenant-Id', $this->otherTenant->id);
    app(TenantContext::class)->setTenant($this->otherTenant);

    $this->getJson(PCB_ADMIN.'/handoffs')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'])->assertNotFound();
    $this->postJson(PCB_ADMIN.'/handoffs/'.$ids['handoff'].'/claim')->assertNotFound();

});
