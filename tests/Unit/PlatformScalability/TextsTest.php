<?php

declare(strict_types=1);

use Database\Seeders\Translations\PlatformScalabilityFrontendTranslations;
use Modules\PlatformScalability\Support\DataSources;
use Modules\PlatformScalability\Support\Export\RowWriters;
use Modules\PlatformScalability\Support\TaskRegistry;
use Modules\PlatformScalability\Support\TaskStatus;

test('the four locales of the frontend texts have exactly the same keys and no empty text', function (): void {
    $reference = array_keys(PlatformScalabilityFrontendTranslations::all('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = PlatformScalabilityFrontendTranslations::all($locale);

        expect(array_keys($texts))->toBe($reference)
            ->and(array_filter($texts, static fn (string $text): bool => trim($text) === ''))->toBe([]);
    }

    expect(fn () => PlatformScalabilityFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('every column of every dataset has a label in the seeded texts, so the tables show no raw key', function (): void {
    $keys = array_keys(PlatformScalabilityFrontendTranslations::all('en'));

    foreach (app(DataSources::class)->all() as $source) {
        expect($keys)->toContain('PLATFORM_SCALE.TABLE.SOURCE.'.$source->key);

        foreach ($source->columns as $column) {
            expect($keys)->toContain('PLATFORM_SCALE.TABLE.COLUMN.'.$column);
        }
    }
});

test('every task status and every task type of the registry has a seeded label', function (): void {
    $keys = array_keys(PlatformScalabilityFrontendTranslations::all('en'));

    foreach (TaskStatus::cases() as $status) {
        expect($keys)->toContain('PLATFORM_SCALE.STATUS.'.$status->value);
    }

    foreach (app(TaskRegistry::class)->types() as $type) {
        expect($keys)->toContain('PLATFORM_SCALE.TYPE.'.$type);
    }
});

test('the API messages exist in the four locales with the same keys and the same placeholders', function (): void {
    $reference = require lang_path('en/scalability.php');

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = require lang_path($locale.'/scalability.php');

        foreach ($reference as $group => $entries) {
            expect(array_keys($texts[$group]))->toBe(array_keys($entries));

            foreach ($entries as $key => $text) {
                preg_match_all('/:[a-z]+/', $text, $expected);
                preg_match_all('/:[a-z]+/', $texts[$group][$key], $actual);

                expect($actual[0])->toEqualCanonicalizing($expected[0], "{$locale} {$group}.{$key}");
            }
        }
    }
});

test('the export formats are the ones the frontend offers', function (): void {
    expect(RowWriters::FORMATS)->toBe(['csv', 'json', 'ndjson', 'xml']);
});
test('every refusal of the platform is localized and renders as a problem document', function (): void {
    $factories = [
        fn () => ScalabilityException::rateLimited(30), fn () => ScalabilityException::concurrentLimit(2), fn () => ScalabilityException::queueFull(50),
        fn () => ScalabilityException::payloadTooLarge(10), fn () => ScalabilityException::batchTooLarge(100), fn () => ScalabilityException::exportTooLarge(100),
        fn () => ScalabilityException::streamTooLarge(100), fn () => ScalabilityException::unknownResource('x'), fn () => ScalabilityException::unknownFormat('pdf'),
        fn () => ScalabilityException::unknownTask('x'), fn () => ScalabilityException::notReady(), fn () => ScalabilityException::artifactGone(),
    ];

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        app()->setLocale($locale);

        foreach ($factories as $factory) {
            $exception = $factory();
            $response = $exception->render();

            expect($exception->getMessage())->not->toStartWith('scalability.')
                ->and($response->getStatusCode())->toBe($exception->status)
                ->and($response->headers->get('Content-Type'))->toBe('application/problem+json')
                ->and($response->getData(true)['code'])->toBe($exception->errorKey);
        }
    }

    expect(ScalabilityException::rateLimited(30)->render()->headers->get('Retry-After'))->toBe('30');
});
