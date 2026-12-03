<?php

declare(strict_types=1);

use Database\Seeders\Translations\GroupConsolidationCatalogTranslations;
use Database\Seeders\Translations\GroupConsolidationUiFrontendTranslations;
use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\AccountingStandard;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\EliminationPhase;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;
use Modules\GroupConsolidation\Domain\Enums\IcTag;
use Modules\GroupConsolidation\Domain\Enums\LotKind;
use Modules\GroupConsolidation\Domain\Enums\LotSource;
use Modules\GroupConsolidation\Domain\Enums\PerimeterStatus;
use Modules\GroupConsolidation\Domain\Enums\RateType;
use Modules\GroupConsolidation\Domain\Enums\ReconStatus;
use Modules\GroupConsolidation\Domain\Enums\Section;
use Modules\GroupConsolidation\Domain\Enums\Severity;

/**
 * Every source file of the module as a string, to look the API codes up.
 */
function gcModuleSource(): string
{
    $source = '';
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/108_GroupConsolidation/src', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            $source .= (string) file_get_contents($file->getPathname());
        }
    }

    return $source;
}

test('the catalog has a text in the four languages for every key', function (): void {
    foreach (GroupConsolidationCatalogTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBeEmpty();
        }

        // The placeholders are the same in every language.
        preg_match_all('/\{(\w+)\}/', $texts[1], $reference);

        foreach ([0, 2, 3] as $index) {
            preg_match_all('/\{(\w+)\}/', $texts[$index], $found);
            expect($found[1])->toEqualCanonicalizing($reference[1]);
        }
    }

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(GroupConsolidationCatalogTranslations::all($locale))->toHaveCount(count(GroupConsolidationCatalogTranslations::definitions()));
    }

    expect(fn () => GroupConsolidationCatalogTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('every enumeration value and every account of the group chart has a label', function (): void {
    $keys = array_keys(GroupConsolidationCatalogTranslations::definitions());
    $groups = [
        'STANDARD' => AccountingStandard::class, 'STATUS' => PerimeterStatus::class, 'METHOD' => ConsolidationMethod::class, 'NATURE' => AccountNature::class,
        'PHASE' => EliminationPhase::class, 'IC_TAG' => IcTag::class, 'RATE_TYPE' => RateType::class, 'LOT_KIND' => LotKind::class, 'LOT_SOURCE' => LotSource::class,
        'GOODWILL_POLICY' => GoodwillPolicy::class, 'SECTION' => Section::class, 'SEVERITY' => Severity::class, 'RECON_STATUS' => ReconStatus::class,
    ];

    foreach ($groups as $group => $enum) {
        foreach ($enum::values() as $value) {
            expect($keys)->toContain('CONS.ENUM.'.$group.'.'.strtoupper($value));
        }
    }

    foreach (array_keys(GroupChart::definitions()) as $code) {
        expect($keys)->toContain(GroupChart::labelKey((string) $code));
    }

    foreach (Section::cases() as $section) {
        expect($keys)->toContain('CONS.ROW.SECTION_'.strtoupper($section->value));
    }
});

test('every API error, validation check and journal description used by the code has a text', function (): void {
    $source = gcModuleSource();
    $keys = array_keys(GroupConsolidationCatalogTranslations::definitions());
    $lang = require dirname(__DIR__, 3).'/lang/en/group_consolidation.php';

    preg_match_all("/GroupConsolidationException::(?:unprocessable|conflict|notFound)\('(\w+)'/", $source, $errors);

    foreach (array_unique($errors[1]) as $code) {
        expect($keys)->toContain('CONS.ERR.'.strtoupper($code))
            ->and(array_key_exists($code, $lang['errors']))->toBeTrue();
    }

    preg_match_all("/add\('(\w+)', Severity::/", $source, $checks);
    preg_match_all("/'code' => '(\w+)', 'node_id'/", $source, $issues);

    foreach (array_unique([...$checks[1], ...$issues[1]]) as $code) {
        expect($keys)->toContain('CONS.CHECK.'.strtoupper($code));
    }

    preg_match_all("/__\('group_consolidation\.journals\.'\.\\\$draft->descriptionKey/", $source, $dynamic);
    expect($dynamic[0])->not->toBeEmpty();

    foreach (['reciprocal', 'associate_dividend', 'upi_inventory', 'upi_fixed_assets', 'deferred_tax', 'equity_investment', 'equity_method', 'goodwill_amortization', 'minority_interest'] as $key) {
        expect(array_key_exists($key, $lang['journals']))->toBeTrue()
            ->and($keys)->toContain('CONS.JOURNAL.'.strtoupper($key));
    }
});

test('the backend dictionaries have the same keys in the four languages', function (): void {
    $flatten = static function (array $group, string $prefix = '') use (&$flatten): array {
        $keys = [];

        foreach ($group as $key => $value) {
            is_array($value) ? $keys = [...$keys, ...$flatten($value, $prefix.$key.'.')] : $keys[] = $prefix.$key;
        }

        return $keys;
    };

    $expected = $flatten(require dirname(__DIR__, 3).'/lang/en/group_consolidation.php');

    foreach (['it', 'de', 'fr'] as $locale) {
        expect($flatten(require dirname(__DIR__, 3)."/lang/{$locale}/group_consolidation.php"))->toEqualCanonicalizing($expected);
    }
});

test('the frontend UI texts exist in the four languages and do not overlap the catalog', function (): void {
    $ui = GroupConsolidationUiFrontendTranslations::definitions();
    $catalog = GroupConsolidationCatalogTranslations::definitions();

    expect($ui)->not->toBeEmpty()
        ->and(array_intersect_key($ui, $catalog))->toBe([]);

    foreach ($ui as $texts) {
        expect($texts)->toHaveCount(4);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBeEmpty();
        }
    }
});
