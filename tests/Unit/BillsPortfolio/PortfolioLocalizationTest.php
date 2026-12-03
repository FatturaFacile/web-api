<?php

declare(strict_types=1);

use Database\Seeders\Translations\BillsPortfolioFrontendTranslations;
use Illuminate\Support\Arr;
use Modules\BillsPortfolio\Domain\Enums\DossierKind;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Domain\Enums\ListStatus;
use Modules\BillsPortfolio\Domain\Enums\PortfolioAccountRole;
use Modules\BillsPortfolio\Domain\Enums\PortfolioListType;
use Modules\BillsPortfolio\Domain\Enums\RecoveryStatus;
use Modules\BillsPortfolio\Domain\Enums\StampStatus;

const BP_LOCALES = ['it', 'de', 'fr', 'en'];

/**
 * @return array<string, mixed>
 */
function bpLang(string $locale): array
{
    return Arr::dot(require dirname(__DIR__, 3).'/lang/'.$locale.'/bills_portfolio.php');
}

test('the backend dictionary has the same keys in the four locales and no empty text', function (): void {
    $reference = array_keys(bpLang('en'));

    foreach (BP_LOCALES as $locale) {
        $lang = bpLang($locale);

        expect(array_keys($lang))->toEqualCanonicalizing($reference);

        foreach ($lang as $key => $text) {
            expect(trim((string) $text))->not->toBe('', $locale.'.'.$key);
        }
    }
});

test('every placeholder of the backend dictionary is the same in all locales', function (): void {
    $placeholders = static fn (string $text): array => (static function () use ($text): array {
        preg_match_all('/:[a-z_]+/', $text, $matches);
        sort($matches[0]);

        return $matches[0];
    })();

    foreach (bpLang('en') as $key => $text) {
        foreach (BP_LOCALES as $locale) {
            expect($placeholders((string) bpLang($locale)[$key]))->toBe($placeholders((string) $text), $locale.'.'.$key);
        }
    }
});

test('every API error code of the module has a backend message', function (): void {
    $codes = [];

    foreach (glob(dirname(__DIR__, 3).'/modules/106_BillsPortfolio/src/{Application/Services,Domain/Services,Models}/*.php', GLOB_BRACE) ?: [] as $file) {
        preg_match_all("/PortfolioException::because\('([a-z_]+)'/", (string) file_get_contents($file), $matches);
        array_push($codes, ...$matches[1]);
    }

    $en = bpLang('en');

    foreach (array_unique($codes) as $code) {
        expect($en)->toHaveKey('errors.'.$code);
    }
});

test('the frontend dictionary covers all four locales with the same keys and placeholders', function (): void {
    $reference = BillsPortfolioFrontendTranslations::all('en');

    expect($reference)->not->toBeEmpty();

    foreach (BP_LOCALES as $locale) {
        $texts = BillsPortfolioFrontendTranslations::all($locale);

        expect(array_keys($texts))->toBe(array_keys($reference));

        foreach ($texts as $key => $text) {
            expect(trim($text))->not->toBe('', $locale.'.'.$key);

            preg_match_all('/\{[a-zA-Z]+\}/', $text, $own);
            preg_match_all('/\{[a-zA-Z]+\}/', $reference[$key], $expected);

            expect($own[0])->toBe($expected[0], $locale.'.'.$key);
        }
    }
});

test('the frontend dictionary labels every enum value the API reports', function (): void {
    $keys = array_keys(BillsPortfolioFrontendTranslations::all('en'));
    $groups = [
        'effectType' => EffectType::cases(), 'status' => EffectStatus::cases(), 'listType' => PortfolioListType::cases(), 'listStatus' => ListStatus::cases(),
        'dossierKind' => DossierKind::cases(), 'recovery' => RecoveryStatus::cases(), 'stamp' => StampStatus::cases(), 'role' => PortfolioAccountRole::cases(),
    ];

    foreach ($groups as $prefix => $cases) {
        foreach ($cases as $case) {
            expect($keys)->toContain('portfolio.'.$prefix.'.'.$case->value);
        }
    }
});

test('the frontend dictionary has an error text for every code the module raises', function (): void {
    $keys = array_keys(BillsPortfolioFrontendTranslations::all('en'));

    foreach (array_keys(array_filter(bpLang('en'), static fn (mixed $text, string $key): bool => str_starts_with($key, 'errors.'), ARRAY_FILTER_USE_BOTH)) as $key) {
        expect($keys)->toContain('portfolio.error.'.substr($key, 7));
    }
});
