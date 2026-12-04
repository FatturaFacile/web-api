<?php

declare(strict_types=1);

use Modules\GoodsReceiving\Enums\PackageCondition;
use Modules\GoodsReceiving\Enums\QualityStatus;
use Modules\GoodsReceiving\Enums\ToleranceStatus;

/**
 * @return array<string, array<string, string>>
 */
function goodsReceivingLang(string $locale): array
{
    return require base_path("lang/{$locale}/goods_receiving.php");
}

test('the four languages have the same keys', function (): void {
    $english = goodsReceivingLang('en');

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = goodsReceivingLang($locale);

        expect(array_keys($texts))->toEqualCanonicalizing(array_keys($english), $locale);

        foreach ($english as $group => $entries) {
            expect(array_keys($texts[$group]))->toEqualCanonicalizing(array_keys($entries), "{$locale} {$group}");
        }
    }
});

test('a text uses the same placeholders in every language', function (): void {
    $placeholders = static function (string $text): array {
        preg_match_all('/:[a-z]+/', $text, $found);
        sort($found[0]);

        return $found[0];
    };

    foreach (goodsReceivingLang('en') as $group => $entries) {
        foreach ($entries as $key => $english) {
            foreach (['it', 'de', 'fr'] as $locale) {
                expect($placeholders(goodsReceivingLang($locale)[$group][$key]))->toBe($placeholders($english), "{$locale} {$group}.{$key}");
            }
        }
    }
});

test('every enum value has a label in the API dictionary', function (): void {
    $english = goodsReceivingLang('en');

    foreach (PackageCondition::cases() as $case) {
        expect($english['package_condition'])->toHaveKey($case->value);
    }

    foreach (QualityStatus::cases() as $case) {
        expect($english['quality_status'])->toHaveKey($case->value);
    }

    foreach (ToleranceStatus::cases() as $case) {
        expect($english['tolerance_status'])->toHaveKey($case->value);
    }
});

test('every domain error code is translated', function (): void {
    $codes = [];

    foreach (glob(base_path('modules/268_GoodsReceiving/src/Services/*.php')) ?: [] as $file) {
        preg_match_all("/GoodsReceivingException::because\\('([a-z_]+)'/", (string) file_get_contents($file), $found);
        $codes = [...$codes, ...$found[1]];
    }

    foreach (glob(base_path('modules/268_GoodsReceiving/src/Http/Controllers/*.php')) ?: [] as $file) {
        preg_match_all("/GoodsReceivingException::because\\('([a-z_]+)'/", (string) file_get_contents($file), $found);
        $codes = [...$codes, ...$found[1]];
    }

    expect($codes)->not->toBeEmpty();

    foreach (array_unique($codes) as $code) {
        expect(goodsReceivingLang('en')['errors'])->toHaveKey($code);
    }
});
