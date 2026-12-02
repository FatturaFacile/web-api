<?php

declare(strict_types=1);

use Database\Seeders\Translations\StrategicFinancialPlanningAssessmentTranslations;
use Database\Seeders\Translations\StrategicFinancialPlanningFrontendTranslations;
use Modules\StrategicFinancialPlanning\Application\Services\StrategicPlanningTexts;
use Modules\StrategicFinancialPlanning\Domain\Enums\AmortizationType;
use Modules\StrategicFinancialPlanning\Domain\Enums\CovenantCode;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\OpeningSource;
use Modules\StrategicFinancialPlanning\Domain\Enums\PlanStatus;
use Modules\StrategicFinancialPlanning\Domain\Enums\RateBenchmark;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;
use Modules\StrategicFinancialPlanning\Domain\Services\CovenantEvaluator;
use Modules\StrategicFinancialPlanning\Domain\Services\DriverCatalog;
use Modules\StrategicFinancialPlanning\Domain\Services\ScenarioMetrics;

require_once __DIR__.'/PlanningFixtures.php';

it('has the four languages for every key and no empty text', function (): void {
    $definitions = StrategicFinancialPlanningFrontendTranslations::definitions();
    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', "Empty text for {$key}");
        }
    }

    $keys = array_keys($definitions);

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(array_keys(StrategicFinancialPlanningFrontendTranslations::all($locale)))->toBe($keys);
    }
});

it('uses the same placeholders in every language of a text', function (): void {
    foreach (StrategicFinancialPlanningFrontendTranslations::definitions() as $key => $tuple) {
        $placeholders = array_map(static function (string $text): array {
            preg_match_all('/\{[a-z_]+\}/', $text, $matches);
            sort($matches[0]);

            return $matches[0];
        }, $tuple);

        expect($placeholders[1])->toBe($placeholders[0], "Placeholders of {$key} differ (it/en)")
            ->and($placeholders[2])->toBe($placeholders[0], "Placeholders of {$key} differ (it/de)")
            ->and($placeholders[3])->toBe($placeholders[0], "Placeholders of {$key} differ (it/fr)");
    }
});

it('refuses an unsupported locale', function (): void {
    expect(fn () => StrategicFinancialPlanningFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

it('keeps the keys of the module out of the namespaces of the other modules', function (): void {
    foreach (array_keys(StrategicFinancialPlanningFrontendTranslations::definitions()) as $key) {
        expect(str_starts_with($key, 'sfp.') || in_array($key, ['NAV.STRATEGIC_FINANCIAL_PLANNING', 'PAGE_TITLE.STRATEGIC_FINANCIAL_PLANNING'], true))->toBeTrue("Unexpected key {$key}");
    }
});

it('has the title, legal basis, calculation note and remediation of every covenant and statutory check the evaluator can report', function (): void {
    $codes = [...CovenantCode::values(), 'it_dscr_6m', 'it_dscr_12m', 'it_art_2446', 'it_art_2447', 'it_fiscal_debt', 'ch_art_725_liquidity', 'ch_art_725a', 'ch_art_725b'];
    $definitions = StrategicFinancialPlanningFrontendTranslations::definitions();

    foreach ($codes as $code) {
        foreach (['title', 'legal', 'note', 'remedy_amber', 'remedy_red'] as $part) {
            expect($definitions)->toHaveKey("sfp.assess.{$code}.{$part}");
        }
    }

    foreach (['it', 'ch'] as $prefix) {
        $evaluation = (new CovenantEvaluator)->evaluate(
            sfpProject(sfpInput($prefix === 'it' ? Jurisdiction::IT_OIC : Jurisdiction::CH_FER, ScenarioKind::BASE))['months'],
            $prefix === 'it' ? Jurisdiction::IT_OIC : Jurisdiction::CH_FER,
            [],
            sfpOpening()->toAmounts(),
        );

        foreach ($evaluation['assessments'] as $assessment) {
            expect($codes)->toContain($assessment['code'])->and($definitions)->toHaveKey('sfp.assess.'.$assessment['code'].'.title');
        }

        expect($definitions)->toHaveKey('sfp.msg.governance.'.$evaluation['governance']['code']);
    }
});

it('cites the statutory articles the issue asks for', function (): void {
    $all = implode(' ', StrategicFinancialPlanningFrontendTranslations::all('en'));

    foreach (['Art. 2086', 'Art. 2446', 'Art. 2447', 'D.Lgs. 14/2019', 'Art. 725 CO', 'Art. 725a CO', 'Art. 725b CO', 'Art. 716a', 'OIC 10', 'FER 4'] as $reference) {
        expect($all)->toContain($reference);
    }

    expect(StrategicFinancialPlanningAssessmentTranslations::definitions())->toHaveKey('sfp.assess.ch_art_725a.remedy_red');
});

it('names every driver, group and unit of the catalog and every default enum value', function (): void {
    $definitions = StrategicFinancialPlanningFrontendTranslations::definitions();

    foreach (DriverCatalog::definitions() as $key => $definition) {
        expect($definitions)->toHaveKey("sfp.driver.{$key}")->and($definitions)->toHaveKey("sfp.driver_group.{$definition['group']}")->and($definitions)->toHaveKey("sfp.driver_unit.{$definition['unit']}");
    }

    foreach (Jurisdiction::values() as $value) {
        expect($definitions)->toHaveKey("sfp.jurisdiction.{$value}");
    }

    foreach (PlanStatus::values() as $value) {
        expect($definitions)->toHaveKey("sfp.status.{$value}");
    }

    foreach (AmortizationType::values() as $value) {
        expect($definitions)->toHaveKey("sfp.amortization.{$value}");
    }

    foreach (RateBenchmark::values() as $value) {
        expect($definitions)->toHaveKey("sfp.benchmark.{$value}");
    }

    foreach (OpeningSource::values() as $value) {
        expect($definitions)->toHaveKey("sfp.opening_source.{$value}");
    }

    foreach (ScenarioKind::values() as $value) {
        expect($definitions)->toHaveKey("sfp.scenario.{$value}");
    }

    foreach (['min', 'max'] as $value) {
        expect($definitions)->toHaveKey("sfp.comparator.{$value}");
    }

    foreach (['green', 'amber', 'red'] as $value) {
        expect($definitions)->toHaveKey("sfp.msg.status.{$value}");
    }
});

it('names every line of the three statements, the debt block, the KPIs and the opening fields', function (): void {
    $definitions = StrategicFinancialPlanningFrontendTranslations::definitions();
    $month = sfpProject()['months'][0];

    foreach (['income', 'balance', 'cashflow', 'debt'] as $section) {
        foreach (array_keys($month[$section]) as $line) {
            expect($definitions)->toHaveKey("sfp.line.{$section}.{$line}");
        }
    }

    $kpis = ScenarioMetrics::summarize(sfpProject()['months'], ['dscr_6m' => [], 'dscr_12m' => [], 'pfn_ebitda' => []]);

    foreach (array_keys($kpis) as $kpi) {
        expect($definitions)->toHaveKey("sfp.kpi.{$kpi}");
    }

    foreach (array_keys(sfpOpening()->toAmounts()) as $field) {
        expect($definitions)->toHaveKey("sfp.opening_field.{$field}");
    }
});

it('reads the exported texts from the same dictionary, interpolates and falls back', function (): void {
    expect(StrategicPlanningTexts::get('sfp.scenario.base', 'de'))->toBe('Basisszenario')
        ->and(StrategicPlanningTexts::get('sfp.scenario.base', 'it-CH'))->toBe('Scenario base')
        ->and(StrategicPlanningTexts::get('sfp.scenario.base', 'xx'))->toBe('Base case')
        ->and(StrategicPlanningTexts::get('sfp.msg.breach_from', 'en', ['period' => '2028-03']))->toBe('Breach from 2028-03')
        ->and(StrategicPlanningTexts::get('sfp.does.not.exist', 'en'))->toBe('sfp.does.not.exist')
        ->and(StrategicPlanningTexts::locale('fr-CH'))->toBe('fr');
});
