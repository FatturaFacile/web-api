<?php

declare(strict_types=1);

use Modules\StrategicFinancialPlanning\Application\Services\ExcelModelExporter;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;
use Modules\StrategicFinancialPlanning\Domain\Services\AnnualRollup;
use Modules\StrategicFinancialPlanning\Domain\Services\CovenantEvaluator;
use Modules\StrategicFinancialPlanning\Domain\Services\ScenarioMetrics;
use PhpOffice\PhpSpreadsheet\Cell\Coordinate;
use PhpOffice\PhpSpreadsheet\Cell\DataType;
use PhpOffice\PhpSpreadsheet\IOFactory;
use PhpOffice\PhpSpreadsheet\Spreadsheet;

require_once __DIR__.'/PlanningFixtures.php';

/**
 * @return array{0: array<string, mixed>, 1: array<string, mixed>, 2: array<string, mixed>, 3: list<array<string, mixed>>}
 */
function sfpExportPayload(Jurisdiction $jurisdiction, ScenarioKind $kind, string $planName = 'Plan 2027-2029'): array
{
    $input = sfpInput($jurisdiction, $kind);
    $months = sfpProject($input)['months'];
    $evaluation = (new CovenantEvaluator)->evaluate($months, $jurisdiction, [], sfpOpening()->toAmounts());

    $simulation = [
        'plan' => ['id' => 'plan', 'name' => $planName, 'jurisdiction' => $jurisdiction->value, 'currency' => 'EUR', 'horizon_months' => 36, 'start_month' => '2027-01'],
        'scenario' => ['id' => 'scenario', 'kind' => $kind->value, 'name' => null],
        'drivers' => ['values' => $input->drivers->values, 'overrides' => []],
        'opening' => sfpOpening()->toAmounts(),
        'months' => $months,
        'annual' => (new AnnualRollup)->rollup($months),
        'kpis' => ScenarioMetrics::summarize($months, $evaluation['series']),
        'overall' => $evaluation['overall'],
        'assessments' => $evaluation['assessments'],
        'governance' => $evaluation['governance'],
        'series' => $evaluation['series'],
    ];
    $comparison = ['scenarios' => [
        ['scenario' => $simulation['scenario'], 'kpis' => $simulation['kpis'], 'overall' => $simulation['overall'], 'assessments' => $evaluation['assessments']],
        ['scenario' => ['id' => 'x', 'kind' => 'custom', 'name' => '=CMD()'], 'kpis' => $simulation['kpis'], 'overall' => 'amber', 'assessments' => $evaluation['assessments']],
    ]];
    $plan = [
        'headcount' => [['role' => '=Sales', 'headcount' => 3.0, 'gross_annual_salary' => 60000.0, 'start_month' => 4, 'end_month' => null]],
        'capex' => [['category' => 'Machinery', 'amount' => 600000.0, 'month' => 6, 'useful_life_months' => 60, 'depreciation_start_month' => 7]],
        'debts' => [['name' => 'Term loan', 'principal' => 500000.0, 'start_month' => 6, 'duration_months' => 48, 'amortization' => 'french', 'benchmark' => 'saron', 'fixed_rate_pct' => 0.0, 'spread_bps' => 250.0]],
        'covenants' => [['code' => 'dscr_6m', 'comparator' => 'min', 'threshold' => 1.0, 'warning_margin' => 0.2]],
    ];

    return [$simulation, $comparison, $plan, $months];
}

function sfpLoadWorkbook(string $binary): Spreadsheet
{
    $path = tempnam(sys_get_temp_dir(), 'sfptest');
    file_put_contents($path, $binary);

    try {
        return IOFactory::load($path);
    } finally {
        @unlink($path);
    }
}

test('the workbook has the six sheets named in the language of the export', function (): void {
    [$simulation, $comparison, $plan] = sfpExportPayload(Jurisdiction::CH_FER, ScenarioKind::BASE);
    $exporter = new ExcelModelExporter;

    expect(sfpLoadWorkbook($exporter->build($simulation, $comparison, $plan, 'de'))->getSheetNames())
        ->toBe(['Zusammenfassung und Covenants', 'Annahmen und Treiber', 'Erfolgsrechnung', 'Bilanz', 'Geldflussrechnung', 'Schulden, Capex und DSCR'])
        ->and(sfpLoadWorkbook($exporter->build($simulation, $comparison, $plan, 'it'))->getSheetNames()[0])->toBe('Sintesi e covenant')
        ->and(sfpLoadWorkbook($exporter->build($simulation, $comparison, $plan, 'fr'))->getSheetNames()[2])->toBe('Compte de résultat')
        ->and(sfpLoadWorkbook($exporter->build($simulation, $comparison, $plan, 'en'))->getSheetNames()[3])->toBe('Balance sheet');
});

test('the statements carry live formulas: subtotals, the balance check and the 6 and 12 month DSCR', function (): void {
    [$simulation, $comparison, $plan] = sfpExportPayload(Jurisdiction::IT_OIC, ScenarioKind::BASE);
    $book = sfpLoadWorkbook((new ExcelModelExporter)->build($simulation, $comparison, $plan, 'en'));
    $income = $book->getSheetByName('Income statement');
    $balance = $book->getSheetByName('Balance sheet');
    $cash = $book->getSheetByName('Cash flow statement');
    $debt = $book->getSheetByName('Debt, capex and DSCR');

    expect($income->getCell('C7')->getValue())->toBe('=C5-C6')
        ->and($income->getCell('C14')->getValue())->toBe('=C7-C12-C13')
        ->and($income->getCell('C22')->getValue())->toBe('=C20-C21')
        ->and($balance->getCell('C10')->getValue())->toBe('=SUM(C5:C9)')
        ->and($balance->getCell('C24')->getValue())->toBe('=ROUND(C10-C23,2)')
        ->and($cash->getCell('C5')->getValue())->toBe("='Income statement'!C22")
        ->and($cash->getCell('C10')->getValue())->toBe("=-('Balance sheet'!C6-'Balance sheet'!B6)")
        ->and($debt->getCell('C10')->getValue())->toBe('=IF(SUM(C8:H8)>0,SUM(C9:H9)/SUM(C8:H8),"")')
        ->and($debt->getCell('C11')->getValue())->toBe('=IF(SUM(C8:N8)>0,SUM(C9:N9)/SUM(C8:N8),"")')
        ->and($debt->getCell('C9')->getValue())->toBe("='Cash flow statement'!C15");
});

test('the formulas recalculate to the figures of the engine: the balance check is zero and the closing cash ties out in every regime and scenario', function (Jurisdiction $jurisdiction, ScenarioKind $kind): void {
    [$simulation, $comparison, $plan, $months] = sfpExportPayload($jurisdiction, $kind);
    $book = sfpLoadWorkbook((new ExcelModelExporter)->build($simulation, $comparison, $plan, 'en'));
    $balance = $book->getSheetByName('Balance sheet');
    $cash = $book->getSheetByName('Cash flow statement');
    $income = $book->getSheetByName('Income statement');

    foreach ($months as $i => $month) {
        $column = Coordinate::stringFromColumnIndex(3 + $i);

        expect((float) $balance->getCell("{$column}24")->getCalculatedValue())->toBe(0.0)
            ->and((float) $cash->getCell("{$column}25")->getCalculatedValue())->toEqualWithDelta($month['cashflow']['closing_cash'], 0.001)
            ->and((float) $cash->getCell("{$column}15")->getCalculatedValue())->toEqualWithDelta($month['cashflow']['operating'], 0.001)
            ->and((float) $income->getCell("{$column}22")->getCalculatedValue())->toEqualWithDelta($month['income']['net_income'], 0.001);
    }
})->with([
    'IT base' => [Jurisdiction::IT_OIC, ScenarioKind::BASE],
    'IT stress' => [Jurisdiction::IT_OIC, ScenarioKind::STRESS],
    'CH base' => [Jurisdiction::CH_FER, ScenarioKind::BASE],
    'CH stress' => [Jurisdiction::CH_FER, ScenarioKind::STRESS],
]);

test('the DSCR formulas give the series of the evaluator and stay empty where the window does not fit', function (): void {
    [$simulation, $comparison, $plan] = sfpExportPayload(Jurisdiction::CH_FER, ScenarioKind::BASE);
    $debt = sfpLoadWorkbook((new ExcelModelExporter)->build($simulation, $comparison, $plan, 'en'))->getSheetByName('Debt, capex and DSCR');

    foreach ([0, 5, 12, 30] as $i) {
        $column = Coordinate::stringFromColumnIndex(3 + $i);

        expect((float) $debt->getCell("{$column}10")->getCalculatedValue())->toEqualWithDelta($simulation['series']['dscr_6m'][$i], 0.01);
    }

    expect($debt->getCell('AI10')->getValue())->toBeNull()->and($debt->getCell('AB11')->getValue())->toBeNull()->and($debt->getCell('AA11')->getValue())->not->toBeNull();
});

test('the annual columns sum the flows and take the year end balances', function (): void {
    [$simulation, $comparison, $plan, $months] = sfpExportPayload(Jurisdiction::CH_FER, ScenarioKind::BASE);
    $book = sfpLoadWorkbook((new ExcelModelExporter)->build($simulation, $comparison, $plan, 'en'));
    $income = $book->getSheetByName('Income statement');
    $balance = $book->getSheetByName('Balance sheet');

    expect($income->getCell('AN5')->getValue())->toBe('=SUM(C5:N5)')
        ->and((float) $income->getCell('AN5')->getCalculatedValue())->toEqualWithDelta(array_sum(sfpColumn(array_slice($months, 0, 12), 'income', 'revenue')), 0.01)
        ->and($balance->getCell('AN5')->getValue())->toBe('=N5')
        ->and((float) $balance->getCell('AP5')->getCalculatedValue())->toEqualWithDelta($months[35]['balance']['cash'], 0.001);
});

test('the opening column of the balance sheet holds the opening balances and the inputs are styled', function (): void {
    [$simulation, $comparison, $plan] = sfpExportPayload(Jurisdiction::CH_FER, ScenarioKind::BASE);
    $balance = sfpLoadWorkbook((new ExcelModelExporter)->build($simulation, $comparison, $plan, 'en'))->getSheetByName('Balance sheet');

    expect((float) $balance->getCell('B5')->getValue())->toBe(400000.0)
        ->and((float) $balance->getCell('B16')->getValue())->toBe(800000.0)
        ->and($balance->getStyle('B5')->getFill()->getStartColor()->getRGB())->toBe('FFF2CC')
        ->and($balance->getStyle('C5')->getFill()->getStartColor()->getRGB())->toBe('FFF2CC');
});

test('the key rows explain the calculation to banks and auditors in cell comments', function (): void {
    [$simulation, $comparison, $plan] = sfpExportPayload(Jurisdiction::IT_OIC, ScenarioKind::BASE);
    $book = sfpLoadWorkbook((new ExcelModelExporter)->build($simulation, $comparison, $plan, 'en'));

    expect($book->getSheetByName('Balance sheet')->getComment('A24')->getText()->getPlainText())->toContain('Balance check')
        ->and($book->getSheetByName('Debt, capex and DSCR')->getComment('A10')->getText()->getPlainText())->toContain('debt service')
        ->and($book->getSheetByName('Cash flow statement')->getComment('A15')->getText()->getPlainText())->toContain('Operating cash flow')
        ->and($book->getSheetByName('Summary and covenants')->getComment('A30')->getText()->getPlainText())->not->toBe('');
});

test('names typed by users are written as text and never as formulas', function (): void {
    [$simulation, $comparison, $plan] = sfpExportPayload(Jurisdiction::CH_FER, ScenarioKind::BASE, '=HYPERLINK("http://example.test","x")');
    $book = sfpLoadWorkbook((new ExcelModelExporter)->build($simulation, $comparison, $plan, 'en'));
    $summary = $book->getSheetByName('Summary and covenants');
    $assumptions = $book->getSheetByName('Assumptions and drivers');
    $plan = $summary->getCell('B3');
    $texts = [];

    foreach ($assumptions->getRowIterator() as $row) {
        $cell = $assumptions->getCell('A'.$row->getRowIndex());
        $texts[] = [$cell->getValue(), $cell->getDataType()];
    }

    expect($plan->getValue())->toBe('=HYPERLINK("http://example.test","x")')->and($plan->getDataType())->toBe(DataType::TYPE_STRING)
        ->and($texts)->toContain(['=Sales', DataType::TYPE_STRING]);

    $headers = [];

    foreach ($summary->getRowIterator() as $row) {
        foreach (['B', 'C', 'D'] as $column) {
            $cell = $summary->getCell($column.$row->getRowIndex());

            if ($cell->getValue() === '=CMD()') {
                $headers[] = $cell->getDataType();
            }
        }
    }

    expect($headers)->toBe([DataType::TYPE_STRING]);
});

test('the summary shows the covenant dashboard with colours and the scenario comparison', function (): void {
    [$simulation, $comparison, $plan] = sfpExportPayload(Jurisdiction::IT_OIC, ScenarioKind::STRESS);
    $summary = sfpLoadWorkbook((new ExcelModelExporter)->build($simulation, $comparison, $plan, 'en'))->getSheetByName('Summary and covenants');
    $rows = [];

    foreach ($summary->getRowIterator() as $row) {
        $rows[(string) $summary->getCell('A'.$row->getRowIndex())->getValue()] = $row->getRowIndex();
    }

    expect($rows)->toHaveKeys(['6 month DSCR', 'Minimum 12 month DSCR', 'Overall result'])
        ->and($summary->getStyle('B'.$rows['6 month DSCR'])->getFill()->getStartColor()->getRGB())->toBe('FFC7CE')
        ->and($summary->getCell('B'.$rows['Overall result'])->getValue())->toBe('Breach')
        ->and($summary->getCell('C'.$rows['Overall result'])->getValue())->toBe('Warning');
});
