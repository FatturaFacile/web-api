<?php

declare(strict_types=1);

use Modules\CollaborationWorkspace\Application\Services\AmountFormatter;
use Modules\CollaborationWorkspace\Application\Services\EntityLinkParser;
use Modules\CollaborationWorkspace\Application\Services\MarkdownToSlack;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

test('amounts follow the number conventions of the locale and the currency', function (string $locale, ?string $currency, float|int|string|null $amount, string $expected): void {
    expect((new AmountFormatter)->format($amount, $currency, $locale))->toBe($expected);
})->with([
    'swiss franc keeps the apostrophe' => ['de-CH', 'CHF', 1234567.5, "CHF 1'234'567.50"],
    'italian euro' => ['it-IT', 'EUR', 1234.5, '1.234,50 €'],
    'english euro' => ['en', 'EUR', 1234.5, 'EUR 1,234.50'],
    'missing currency defaults to CHF' => ['fr-CH', null, 10, 'CHF 10.00'],
    'not a number' => ['en', 'EUR', 'n/a', ''],
    'null' => ['en', 'EUR', null, ''],
]);

test('markdown becomes Slack mrkdwn: escaped markup, bold, links and bullets', function (): void {
    $slack = (new MarkdownToSlack)->convert("# Title\n**bold** <b> & [ERP](https://erp.example.com/x)\n- one\n* two");

    expect($slack)->toContain('*Title*')
        ->toContain('*bold*')
        ->toContain('&lt;b&gt; &amp;')
        ->toContain('<https://erp.example.com/x|ERP>')
        ->toContain('• one')
        ->toContain('• two');
});

test('only links to this ERP that point to a known entity are recognised', function (): void {
    config(['app.frontend_url' => 'https://erp.example.com']);
    $kind = array_key_first((array) config('collaboration_workspace.unfurl.entities'));
    $id = '0190a5c2-7d3e-7b3a-9c1d-2f4e5a6b7c8d';
    $parser = new EntityLinkParser;

    expect($parser->parse("https://erp.example.com/app/{$kind}/{$id}?tab=1"))->toBe(['segment' => $kind, 'id' => $id])
        ->and($parser->parse("https://evil.example.org/app/{$kind}/{$id}"))->toBeNull()
        ->and($parser->parse("https://erp.example.com/app/{$kind}/not-a-uuid"))->toBeNull()
        ->and($parser->parse('https://erp.example.com/app/unknown-kind/'.$id))->toBeNull()
        ->and($parser->parse('javascript:alert(1)'))->toBeNull()
        ->and($parser->parse('not a url'))->toBeNull();
});

test('platform slugs round trip and only the chat platforms are chat', function (): void {
    foreach (PlatformType::cases() as $platform) {
        expect(PlatformType::fromSlug($platform->slug()))->toBe($platform);
    }

    expect(PlatformType::fromSlug('unknown'))->toBeNull()
        ->and(PlatformType::SlackApp->isChat())->toBeTrue()
        ->and(PlatformType::GoogleWorkspace->isChat())->toBeFalse()
        ->and(PlatformType::GoogleWorkspace->calendarProvider())->not->toBeNull();
});
