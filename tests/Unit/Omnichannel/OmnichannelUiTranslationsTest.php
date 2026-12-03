<?php

declare(strict_types=1);

use Database\Seeders\Translations\OmnichannelUiFrontendTranslations;

test('every omnichannel UI text exists and is filled in the four languages', function (): void {
    foreach (OmnichannelUiFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('each locale resolves the same set of keys', function (): void {
    $keys = array_keys(OmnichannelUiFrontendTranslations::all('en'));

    expect($keys)->not->toBeEmpty();

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(OmnichannelUiFrontendTranslations::all($locale)))->toBe($keys);
    }
});

test('the keys use the omnichannel namespace and no text carries double curly braces', function (): void {
    foreach (OmnichannelUiFrontendTranslations::definitions() as $key => $texts) {
        expect(str_starts_with($key, 'OMNICHANNEL.') || str_starts_with($key, 'NAV.OMNICHANNEL'))->toBeTrue($key);

        foreach ($texts as $text) {
            expect($text)->not->toContain('{{', $key);
        }
    }
});

test('an unsupported locale is refused', function (): void {
    OmnichannelUiFrontendTranslations::all('es');
})->throws(InvalidArgumentException::class);

test('the statuses, channels and compliance states the screens look up are translated', function (): void {
    $keys = array_keys(OmnichannelUiFrontendTranslations::all('en'));
    $required = [
        ...array_map(static fn (string $status): string => 'OMNICHANNEL.STATUS.'.strtoupper($status), ['queued', 'sent', 'delivered', 'read', 'replied', 'failed', 'fallback_triggered']),
        ...array_map(static fn (string $type): string => 'OMNICHANNEL.CHANNEL.'.strtoupper($type), ['whatsapp_cloud_api_meta', 'telegram_bot', 'sms_swisscom', 'sms_skebby', 'sms_twilio']),
        ...array_map(static fn (string $state): string => 'OMNICHANNEL.COMPLIANCE.ALIAS_'.strtoupper($state), ['registered', 'unregistered', 'not_applicable']),
        ...array_map(static fn (string $filter): string => 'OMNICHANNEL.INBOX.FILTER_'.strtoupper($filter), ['all', 'unassigned', 'mine', 'open', 'resolved']),
    ];

    foreach ($required as $key) {
        expect($keys)->toContain($key);
    }
});
