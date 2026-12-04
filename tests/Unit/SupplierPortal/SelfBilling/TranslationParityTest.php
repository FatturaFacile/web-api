<?php

declare(strict_types=1);

use Database\Seeders\Translations\SelfBillingFrontendTranslations;

/**
 * @param  array<string, mixed>  $values
 * @return list<string>
 */
function sbFlattenKeys(array $values, string $prefix = ''): array
{
    $keys = [];

    foreach ($values as $key => $value) {
        is_array($value) ? $keys = [...$keys, ...sbFlattenKeys($value, $prefix.$key.'.')] : $keys[] = $prefix.$key;
    }

    sort($keys);

    return $keys;
}

test('the backend dictionary has the same keys in it, de, fr and en and no empty text', function (): void {
    $reference = sbFlattenKeys(require lang_path('en/self_billing.php'));

    expect($reference)->not->toBeEmpty();

    foreach (['it', 'de', 'fr'] as $locale) {
        $dictionary = require lang_path($locale.'/self_billing.php');
        expect(sbFlattenKeys($dictionary))->toBe($reference);

        array_walk_recursive($dictionary, static function (mixed $text, string|int $key) use ($locale): void {
            expect(trim((string) $text))->not->toBe('', "{$locale}: {$key} is empty");
        });
    }
});

test('placeholders of the backend dictionary are the same in every locale', function (): void {
    $placeholders = static function (array $dictionary): array {
        $found = [];
        array_walk_recursive($dictionary, static function (mixed $text, string|int $key) use (&$found): void {
            preg_match_all('/:([a-z_]+)/', (string) $text, $matches);
            $found[] = [$key, array_values(array_unique($matches[1]))];
        });

        return $found;
    };
    $english = $placeholders(require lang_path('en/self_billing.php'));

    foreach (['it', 'de', 'fr'] as $locale) {
        $other = $placeholders(require lang_path($locale.'/self_billing.php'));

        foreach ($english as $index => [$key, $names]) {
            expect($other[$index][1])->toEqualCanonicalizing($names, "{$locale}: placeholders of {$key}");
        }
    }
});

test('the frontend translations exist in the four locales, under SELF_BILLING, with no empty text', function (): void {
    $definitions = SelfBillingFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($key)->toStartWith('SELF_BILLING.')
            ->and($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', "{$key} has an empty text");
        }
    }

    $keys = array_keys($definitions);

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(array_keys(SelfBillingFrontendTranslations::all($locale)))->toBe($keys);
    }

    expect(fn () => SelfBillingFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('every status and event the API can return has a frontend label', function (): void {
    $keys = array_keys(SelfBillingFrontendTranslations::definitions());
    $expected = [
        ...array_map(static fn (string $status): string => "SELF_BILLING.AGREEMENT_STATUS.{$status}", ['DRAFT', 'PENDING_APPROVAL', 'ACTIVE', 'SUSPENDED', 'EXPIRED', 'TERMINATED']),
        ...array_map(static fn (string $status): string => "SELF_BILLING.RUN_STATUS.{$status}", ['DRAFT', 'GENERATED', 'ISSUED', 'CANCELLED']),
        ...array_map(static fn (string $status): string => "SELF_BILLING.SDI_STATUS.{$status}", ['SENT', 'DELIVERED', 'ACCEPTED', 'REJECTED', 'FAILED']),
        ...array_map(static fn (string $event): string => 'SELF_BILLING.EVENT.'.strtoupper($event), [
            'agreement_created', 'agreement_updated', 'agreement_deleted', 'agreement_submitted', 'agreement_approved', 'agreement_rejected', 'agreement_suspended',
            'agreement_resumed', 'agreement_terminated', 'agreement_expired', 'acceptance_recorded', 'acceptance_electronic', 'run_created', 'run_generated',
            'run_regenerated', 'run_issued', 'run_cancelled', 'sdi_failed', 'sdi_delivered', 'sdi_accepted', 'sdi_rejected',
        ]),
    ];

    expect(array_diff($expected, $keys))->toBe([]);
});
