<?php

declare(strict_types=1);

use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffPriority;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffTrigger;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\Services\ChatLocales;
use Modules\ConversationalPortalAiBot\Domain\Services\HandoffSummaryBuilder;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;

test('the security context of an authenticated party needs an account and a guest never has one', function (): void {
    $customer = new ActorSecurityContext('tenant-1', 'contact-1', PartyRole::Customer, null, 'it-CH');
    $guest = new ActorSecurityContext('tenant-1', null, PartyRole::Guest, null, 'en');

    expect($customer->isAuthenticated())->toBeTrue()->and($guest->isAuthenticated())->toBeFalse()
        ->and(fn () => new ActorSecurityContext('tenant-1', null, PartyRole::Supplier, null, 'en'))->toThrow(InvalidArgumentException::class)
        ->and(fn () => new ActorSecurityContext('tenant-1', '', PartyRole::Customer, null, 'en'))->toThrow(InvalidArgumentException::class)
        ->and(fn () => new ActorSecurityContext('tenant-1', 'contact-1', PartyRole::Guest, null, 'en'))->toThrow(InvalidArgumentException::class);
});

test('the security context is immutable and changing the language returns a copy bound to the same account', function (): void {
    $context = new ActorSecurityContext('tenant-1', 'contact-1', PartyRole::Customer, 'user-1', 'it-CH');
    $german = $context->withLocale('de-CH');

    expect($german)->not->toBe($context)->and($german->locale)->toBe('de-CH')->and($context->locale)->toBe('it-CH')
        ->and([$german->tenantId, $german->accountId, $german->partyRole, $german->userId])->toBe(['tenant-1', 'contact-1', PartyRole::Customer, 'user-1'])
        ->and(fn () => $context->accountId = 'contact-2')->toThrow(Error::class);
});

test('the handoff summary names the category, the intent, the verified references, the sentiment trajectory and the actions taken', function (): void {
    $transcript = [
        ['sender' => 'assistant', 'content' => 'Hello', 'sentiment' => null],
        ['sender' => 'user', 'content' => 'Where is my order SO-1?', 'sentiment' => 0.1],
        ['sender' => 'assistant', 'content' => 'It is confirmed.', 'sentiment' => null],
        ['sender' => 'user', 'content' => 'It is late, this is not acceptable!', 'sentiment' => -0.6],
    ];
    $facts = [
        ['kind' => 'reference', 'value' => 'SO-1', 'label' => 'order', 'family' => 'order'],
        ['kind' => 'money', 'value' => 1081.0, 'label' => 'order_total', 'family' => 'order'],
        ['kind' => 'reference', 'value' => 'SO-1', 'label' => 'order', 'family' => 'order'],
    ];

    $summary = (new HandoffSummaryBuilder)->build(HandoffTrigger::NegativeSentiment, $transcript, ['get_order_and_shipment_status', 'get_order_and_shipment_status'], $facts);

    expect($summary)->toBe([
        'category' => 'orders', 'intent' => 'It is late, this is not acceptable!', 'trigger' => 'negative_sentiment', 'verified_entities' => ['SO-1'],
        'sentiment_trajectory' => [0.1, -0.6], 'sentiment_latest' => -0.6, 'actions_taken' => ['get_order_and_shipment_status'], 'turns' => 2,
    ]);
});

test('a conversation with no tool call is a general request and an empty one has no intent', function (): void {
    $summary = (new HandoffSummaryBuilder)->build(HandoffTrigger::ExplicitRequest, [], [], []);

    expect($summary['category'])->toBe('general')->and($summary['intent'])->toBe('')->and($summary['sentiment_latest'])->toBeNull()->and($summary['turns'])->toBe(0);
});

test('the category follows the last tool used', function (string $tool, string $category): void {
    $summary = (new HandoffSummaryBuilder)->build(HandoffTrigger::ComplexQuery, [], ['search_technical_docs_and_faqs', $tool], []);

    expect($summary['category'])->toBe($category);
})->with([
    ['get_order_and_shipment_status', 'orders'], ['get_account_statement_and_invoices', 'invoices'], ['check_item_stock_and_pricing', 'stock_pricing'],
    ['create_support_or_rma_ticket', 'support'], ['book_service_or_sales_appointment', 'appointments'], ['search_technical_docs_and_faqs', 'documentation'],
]);

test('the priority follows the trigger and how unhappy the person is', function (HandoffTrigger $trigger, ?float $sentiment, HandoffPriority $expected): void {
    expect((new HandoffSummaryBuilder)->priority($trigger, $sentiment))->toBe($expected);
})->with([
    [HandoffTrigger::GuardrailEscalation, null, HandoffPriority::Urgent],
    [HandoffTrigger::NegativeSentiment, -0.9, HandoffPriority::Urgent],
    [HandoffTrigger::NegativeSentiment, -0.5, HandoffPriority::High],
    [HandoffTrigger::ToolFailure, 0.2, HandoffPriority::High],
    [HandoffTrigger::ExplicitRequest, 0.0, HandoffPriority::Normal],
    [HandoffTrigger::ExplicitRequest, -0.8, HandoffPriority::Urgent],
    [HandoffTrigger::ComplexQuery, null, HandoffPriority::Normal],
]);

test('the five locales map to the four dictionaries and the language of a message is detected', function (): void {
    expect(ChatLocales::SUPPORTED)->toBe(['it-CH', 'de-CH', 'fr-CH', 'en', 'it-IT'])
        ->and(array_map(ChatLocales::base(...), ChatLocales::SUPPORTED))->toBe(['it', 'de', 'fr', 'en', 'it'])
        ->and(ChatLocales::regional('it', 'it-IT'))->toBe('it-IT')->and(ChatLocales::regional('it', 'en'))->toBe('it-CH')->and(ChatLocales::regional('de'))->toBe('de-CH')->and(ChatLocales::regional('fr'))->toBe('fr-CH')
        ->and(ChatLocales::detect('Vorrei sapere dove è il mio ordine', 'en'))->toBe('it')->and(ChatLocales::detect('Wo ist meine Bestellung', 'en'))->toBe('de')
        ->and(ChatLocales::detect('Où est ma commande', 'en'))->toBe('fr')->and(ChatLocales::detect('Where is my order', 'it'))->toBe('en')
        ->and(ChatLocales::detect('12345 ???', 'de-CH'))->toBe('de');
});
