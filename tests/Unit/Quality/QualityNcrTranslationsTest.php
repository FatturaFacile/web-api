<?php

declare(strict_types=1);

use Database\Seeders\Translations\EnglishFrontendTranslations;
use Database\Seeders\Translations\FrenchFrontendTranslations;
use Database\Seeders\Translations\GermanFrontendTranslations;
use Database\Seeders\Translations\ItalianFrontendTranslations;
use Database\Seeders\Translations\QualityNcrFrontendTranslations;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Models\QmsRcaAnalysis;
use Modules\Quality\Services\NonconformityService;

/**
 * @param  array<string, mixed>  $tree
 * @return list<string>
 */
function ncrFlattenKeys(array $tree, string $prefix = ''): array
{
    $keys = [];
    foreach ($tree as $key => $value) {
        $path = $prefix === '' ? (string) $key : "{$prefix}.{$key}";
        $keys = [...$keys, ...(is_array($value) ? ncrFlattenKeys($value, $path) : [$path])];
    }

    return $keys;
}

it('carries every non-conformity workspace key in the four languages', function (): void {
    $definitions = QualityNcrFrontendTranslations::definitions();
    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($key)->toStartWith('QUALITY_NCR.')
            ->and($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }

    $keys = array_keys($definitions);
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(array_keys(QualityNcrFrontendTranslations::all($locale)))->toBe($keys);
    }
});

it('does not repeat a key of the base dictionaries', function (): void {
    $own = array_keys(QualityNcrFrontendTranslations::definitions());

    foreach ([ItalianFrontendTranslations::all(), EnglishFrontendTranslations::all(), GermanFrontendTranslations::all(), FrenchFrontendTranslations::all()] as $dictionary) {
        expect(array_intersect($own, array_keys($dictionary)))->toBe([]);
    }
});

it('rejects a language the dictionary does not have', function (): void {
    QualityNcrFrontendTranslations::all('es');
})->throws(InvalidArgumentException::class);

it('has a label for every value the API reports', function (): void {
    $keys = array_keys(QualityNcrFrontendTranslations::definitions());

    $values = [
        'SOURCE' => QmsNonconformity::Sources,
        'SEVERITY' => QmsNonconformity::Severities,
        'PRIORITY' => QmsNonconformity::Priorities,
        'STATUS' => ['open', 'investigating', 'containment', 'rca_in_progress', 'capa_in_progress', 'verification', 'closed', 'cancelled'],
        'CAPA_STATUS' => ['open', 'in_progress', 'completed', 'verified', 'ineffective', 'cancelled'],
        'TYPE' => QmsCapaAction::Types,
        'CONTAINMENT' => QmsNonconformity::ContainmentTypes,
        'METHOD' => QmsRcaAnalysis::Methods,
        'CATEGORY' => QmsRcaAnalysis::IshikawaCategories,
        'EIGHT_D' => QmsRcaAnalysis::Disciplines,
    ];

    foreach ($values as $group => $items) {
        foreach ($items as $item) {
            expect($keys)->toContain('QUALITY_NCR.'.$group.'_'.strtoupper($item));
        }
    }

    foreach (NonconformityService::Transitions as $from => $targets) {
        expect($keys)->toContain('QUALITY_NCR.STATUS_'.strtoupper($from));
        foreach ($targets as $target) {
            expect($keys)->toContain('QUALITY_NCR.STATUS_'.strtoupper($target));
        }
    }
});

it('keeps the backend dictionary of the workspace identical in the four languages', function (): void {
    $reference = ncrFlattenKeys(require base_path('lang/en/quality_ncr.php'));
    expect($reference)->not->toBeEmpty();

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(ncrFlattenKeys(require base_path("lang/{$locale}/quality_ncr.php")))->toBe($reference, $locale);
    }
});

it('has a backend label for every status, source and method the report prints', function (): void {
    $enums = require base_path('lang/en/quality_ncr.php');

    expect(array_keys($enums['enums']['status']))->toContain(...QmsNonconformity::OpenStatuses, ...['closed', 'cancelled'])
        ->and(array_keys($enums['enums']['source']))->toBe(QmsNonconformity::Sources)
        ->and(array_keys($enums['enums']['method']))->toBe(QmsRcaAnalysis::Methods)
        ->and(array_keys($enums['enums']['category']))->toBe(QmsRcaAnalysis::IshikawaCategories);
});
