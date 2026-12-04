<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/GroupConsolidationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    gcSetUp($this);
    $this->group = gcScenario($this);
    $this->perimeterId = $this->group['perimeter'];
});

test('the validation of a complete perimeter is ready to run', function (): void {
    $report = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/validation")->assertOk()->assertJsonPath('data.ready', true);

    $errors = collect($report->json('data.checks'))->filter(fn (array $check): bool => $check['severity'] === 'error' && ! $check['ok']);

    expect($errors)->toBeEmpty()
        ->and(collect($report->json('data.checks'))->pluck('code')->all())->toContain('holding_present')->toContain('rates_complete')->toContain('package_balanced');
});

test('the run translates, eliminates and reports the totals of the four phases', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk()
        ->assertJsonPath('data.perimeter.status', 'eliminated')
        ->assertJsonPath('data.journals_count', 6)
        ->assertJsonPath('data.totals.upi', '50.0000')
        ->assertJsonPath('data.totals.dta', '12.0000')
        ->assertJsonPath('data.totals.goodwill', '135.0000')
        ->assertJsonPath('data.totals.nci', '163.8750')
        ->assertJsonPath('data.totals.cta', '47.0000')
        ->assertJsonPath('data.warnings', []);

    $this->getJson(GC_API."/perimeters/{$this->perimeterId}")->assertOk()->assertJsonPath('data.status', 'eliminated');
});

test('the translation worksheet shows the rates and the cumulative translation adjustment', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $worksheets = collect($this->getJson(GC_API."/perimeters/{$this->perimeterId}/translation?lines=1")->assertOk()->json('data'))->keyBy('node_name');
    $subsidiary = $worksheets['Filiale Srl'];

    expect($subsidiary['local_currency'])->toBe('EUR')
        ->and($subsidiary['presentation_currency'])->toBe('CHF')
        ->and($subsidiary['closing_rate'])->toBe('0.95000000')
        ->and($subsidiary['average_rate'])->toBe('0.97000000')
        ->and($subsidiary['historical_rate'])->toBe('0.90000000')
        ->and($subsidiary['net_assets_closing'])->toBe('1092.5000')
        ->and($subsidiary['equity_translated'])->toBe('900.0000')
        ->and($subsidiary['net_income_translated'])->toBe('145.5000')
        ->and($subsidiary['cta'])->toBe('47.0000')
        ->and($worksheets['Holding SA']['cta'])->toBe('0.0000');

    $revenue = collect($subsidiary['lines'])->firstWhere('account_code', '4000');
    expect($revenue['rate_type_applied'])->toBe('average')
        ->and($revenue['translated_balance'])->toBe('-582.0000');
});

test('the matrix shows the entities, the aggregate, the phases and a balanced final column', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $matrix = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix")->assertOk()->json('data');
    $subsidiaryKey = 'n_'.$this->group['subsidiary'];

    expect(array_column($matrix['columns'], 'key'))->toBe(['n_'.$this->group['holding'], $subsidiaryKey, 'aggregate', 'gaap', 'phase_1', 'phase_2', 'phase_3', 'final'])
        ->and($matrix['totals']['final'])->toBe('0.0000')
        ->and($matrix['totals'][$subsidiaryKey])->toBe('0.0000')
        ->and(gcMatrixRow($matrix, '1000')['cells'][$subsidiaryKey])->toBe('1710.0000')
        ->and(gcMatrixRow($matrix, '1000')['cells']['aggregate'])->toBe('2210.0000')
        ->and(gcMatrixRow($matrix, '1110')['cells']['phase_1'])->toBe('-1000.0000')
        ->and(gcMatrixRow($matrix, '1110')['cells']['final'])->toBe('0.0000')
        ->and(gcMatrixRow($matrix, '2010')['cells']['final'])->toBe('0.0000')
        ->and(gcMatrixRow($matrix, '1200')['cells']['phase_2'])->toBe('-50.0000')
        ->and(gcMatrixRow($matrix, '1700')['cells']['phase_3'])->toBe('135.0000')
        ->and(gcMatrixRow($matrix, '3300')['cells']['final'])->toBe('-39.9500')
        ->and(gcMatrixRow($matrix, '3900')['cells']['final'])->toBe('-163.8750')
        ->and(gcMatrixRow($matrix, '1000')['label_key'])->toBe('CONS.ACC.1000')
        ->and(gcMatrixRow($matrix, '1000')['nature'])->toBe('asset');

    $subsidiaryColumn = collect($matrix['columns'])->firstWhere('key', $subsidiaryKey);
    expect($subsidiaryColumn['currency'])->toBe('EUR')->and($subsidiaryColumn['share_pct'])->toBe('100.00');
});

test('a cell of an elimination column opens the numbered journal lines with formula and source', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $goodwill = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix/cell?account_code=1700&column=phase_3")->assertOk()->json('data');

    expect($goodwill['amount'])->toBe('135.0000')
        ->and($goodwill['entries'])->toHaveCount(1)
        ->and($goodwill['entries'][0]['number'])->toBe('ELIM-2025-0004')
        ->and($goodwill['entries'][0]['phase'])->toBe('phase_3_equity_investment')
        ->and($goodwill['entries'][0]['debit'])->toBe('135.0000')
        ->and($goodwill['entries'][0]['formula'])->toContain('cost 900.0000');

    $inventory = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix/cell?account_code=1200&column=phase_2")->assertOk()->json('data');

    expect($inventory['entries'][0]['credit'])->toBe('50.0000')
        ->and($inventory['entries'][0]['source_detail']['item_reference'])->toBe('SKU-1')
        ->and($inventory['entries'][0]['source_detail']['kind'])->toBe('inventory');
});

test('a cell of an entity column shows the translation behind the figure', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $cell = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix/cell?account_code=1000&column=n_{$this->group['subsidiary']}")->assertOk()->json('data');

    expect($cell['translation']['local_currency'])->toBe('EUR')
        ->and($cell['translation']['local_balance'])->toBe('1800.0000')
        ->and($cell['translation']['rate_type_applied'])->toBe('closing')
        ->and($cell['translation']['rate'])->toBe('0.95000000')
        ->and($cell['translation']['translated_balance'])->toBe('1710.0000');

    $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix/cell?account_code=1000&column=bogus")->assertUnprocessable();
    $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix/cell")->assertUnprocessable();
});

test('the consolidated statements balance and split the result between the group and the minority', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $statements = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/statements")->assertOk()->json('data');

    expect($statements['balance_sheet']['is_balanced'])->toBeTrue()
        ->and($statements['balance_sheet']['total_assets'])->toBe($statements['balance_sheet']['total_liabilities_equity'])
        ->and($statements['income_statement']['net_income'])->toBe('78.0000')
        ->and($statements['income_statement']['net_income_nci'])->toBe('21.8250')
        ->and($statements['income_statement']['net_income_group'])->toBe('56.1750')
        ->and($statements['cash_flow']['available'])->toBeTrue()
        ->and($statements['cash_flow']['closing_cash'])->toBe('2210.0000')
        ->and(array_column($statements['equity_changes']['rows'], 'key'))->toBe(['opening', 'result', 'cta', 'other', 'closing']);

    $labels = collect($statements['balance_sheet']['rows'])->pluck('label_key')->filter()->all();
    expect($labels)->toContain('CONS.ROW.TOTAL_ASSETS')->toContain('CONS.ACC.1700');
});

test('the journals are numbered and filterable by phase', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $all = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/journals")->assertOk();
    expect($all->json('data'))->toHaveCount(6)
        ->and(collect($all->json('data'))->pluck('number')->all())->toBe(['ELIM-2025-0001', 'ELIM-2025-0002', 'ELIM-2025-0003', 'ELIM-2025-0004', 'ELIM-2025-0005', 'ELIM-2025-0006'])
        ->and($all->json('data.0.total_debit'))->toBe($all->json('data.0.total_credit'));

    $tax = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/journals?phase=phase_2_deferred_tax")->assertOk();
    expect($tax->json('data'))->toHaveCount(1)
        ->and($tax->json('data.0.description_key'))->toBe('CONS.JOURNAL.DEFERRED_TAX');

    $detail = $this->getJson(GC_API.'/journals/'.$tax->json('data.0.id'))->assertOk();
    expect($detail->json('data.lines'))->toHaveCount(2)
        ->and($detail->json('data.lines.0.account_code'))->toBe('1300')
        ->and($detail->json('data.lines.0.debit'))->toBe('12.0000')
        ->and($detail->json('data.lines.0.formula'))->toContain('24');
});

test('the reconciliation lists the reciprocal pair with its status', function (): void {
    $reconciliation = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/reconciliation")->assertOk()->json('data');

    expect($reconciliation['pairs'])->toHaveCount(1)
        ->and($reconciliation['pairs'][0]['kind'])->toBe('ic_receivable')
        ->and($reconciliation['pairs'][0]['amount_a'])->toBe('1000.0000')
        ->and($reconciliation['pairs'][0]['amount_b'])->toBe('997.5000')
        ->and($reconciliation['pairs'][0]['difference'])->toBe('2.5000')
        ->and($reconciliation['pairs'][0]['status'])->toBe('within_tolerance')
        ->and($reconciliation['summary']['pairs'])->toBe(1)
        ->and($reconciliation['summary']['variances'])->toBe(0);
});

test('a manual GAAP adjustment is posted balanced, numbered and shown in its own column', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/journals", [
        'description' => 'Accrual of an audit fee',
        'rationale' => 'Fee not yet booked by the subsidiary',
        'lines' => [['account_code' => '5200', 'debit' => 30], ['account_code' => '2400', 'credit' => 30]],
    ])->assertCreated()
        ->assertJsonPath('data.number', 'ADJ-2025-0001')
        ->assertJsonPath('data.is_automatic', false)
        ->assertJsonPath('data.phase', 'gaap_adjustment')
        ->assertJsonPath('data.lines.0.account_code', '5200');

    $matrix = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix")->json('data');
    expect(gcMatrixRow($matrix, '5200')['cells']['gaap'])->toBe('30.0000')
        ->and(gcMatrixRow($matrix, '2400')['cells']['gaap'])->toBe('-30.0000')
        ->and($matrix['totals']['final'])->toBe('0.0000');

    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/journals", [
        'description' => 'Unbalanced',
        'lines' => [['account_code' => '5200', 'debit' => 30], ['account_code' => '2400', 'credit' => 20]],
    ])->assertUnprocessable()->assertJsonPath('code', 'journal_unbalanced');

    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/journals", [
        'description' => 'Both sides',
        'lines' => [['account_code' => '5200', 'debit' => 30, 'credit' => 30], ['account_code' => '2400', 'credit' => 0]],
    ])->assertUnprocessable()->assertJsonPath('code', 'journal_line_invalid');
});

test('manual journals survive a new run and can be deleted while automatic ones cannot', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $manual = (string) $this->postJson(GC_API."/perimeters/{$this->perimeterId}/journals", [
        'description' => 'Adjustment', 'lines' => [['account_code' => '5200', 'debit' => 5], ['account_code' => '2400', 'credit' => 5]],
    ])->assertCreated()->json('data.id');

    gcExecute($this, $this->perimeterId)->assertOk()->assertJsonPath('data.journals_count', 6);

    $journals = collect($this->getJson(GC_API."/perimeters/{$this->perimeterId}/journals")->json('data'));
    expect($journals)->toHaveCount(7)
        ->and($journals->where('is_automatic', true)->pluck('number')->all())->toBe(['ELIM-2025-0001', 'ELIM-2025-0002', 'ELIM-2025-0003', 'ELIM-2025-0004', 'ELIM-2025-0005', 'ELIM-2025-0006']);

    $automatic = (string) $journals->firstWhere('is_automatic', true)['id'];
    $this->deleteJson(GC_API."/journals/{$automatic}")->assertStatus(409)->assertJsonPath('code', 'journal_is_automatic');
    $this->deleteJson(GC_API."/journals/{$manual}")->assertOk();
});

test('a change of an input makes the results stale until the next run', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $this->putJson(GC_API."/perimeters/{$this->perimeterId}/fx-rates", ['rates' => [
        ['currency' => 'EUR', 'rate_type' => 'closing', 'rate' => 0.96],
        ['currency' => 'EUR', 'rate_type' => 'average', 'rate' => 0.97],
        ['currency' => 'EUR', 'rate_type' => 'historical', 'rate' => 0.90, 'node_id' => $this->group['subsidiary']],
    ]])->assertOk();

    $this->getJson(GC_API."/perimeters/{$this->perimeterId}")->assertJsonPath('data.status', 'draft');
    $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix")->assertStatus(409)->assertJsonPath('code', 'consolidation_not_executed');
    $this->getJson(GC_API."/perimeters/{$this->perimeterId}/statements")->assertStatus(409);

    gcExecute($this, $this->perimeterId)->assertOk();
    $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix")->assertOk();
});

test('translating only stores the worksheets and leaves the eliminations for later', function (): void {
    gcExecute($this, $this->perimeterId, ['translate_only' => true])->assertOk()
        ->assertJsonPath('data.perimeter.status', 'translated')
        ->assertJsonPath('data.journals_count', 0);

    $matrix = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix")->assertOk()->json('data');

    expect(gcMatrixRow($matrix, '1110')['cells']['final'])->toBe('1000.0000')
        ->and(gcMatrixRow($matrix, '1110')['cells']['phase_1'])->toBe('0.0000');
});

test('a perimeter that fails the checks is not run', function (): void {
    $empty = gcPerimeter($this, ['code' => 'GC-EMPTY']);
    gcNodeApi($this, $empty, 'H');

    gcExecute($this, $empty)->assertUnprocessable()->assertJsonPath('code', 'validation_failed');
    $this->getJson(GC_API."/perimeters/{$empty}/validation")->assertOk()->assertJsonPath('data.ready', false);
});

test('finalizing locks the inputs and reopening unlocks them', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    gcActAs($this, $this->reader);
    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/finalize")->assertForbidden();

    gcActAs($this, $this->accountant);
    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/finalize")->assertOk()->assertJsonPath('data.status', 'finalized');

    $this->putJson(GC_API."/nodes/{$this->group['subsidiary']}", ['name' => 'Renamed'])->assertStatus(409)->assertJsonPath('code', 'perimeter_finalized');
    $this->putJson(GC_API."/perimeters/{$this->perimeterId}/fx-rates", ['rates' => []])->assertStatus(409);
    $this->deleteJson(GC_API."/perimeters/{$this->perimeterId}")->assertStatus(409);
    gcExecute($this, $this->perimeterId)->assertStatus(409);
    $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix")->assertOk();

    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/reopen")->assertOk()->assertJsonPath('data.status', 'eliminated');
    $this->putJson(GC_API."/nodes/{$this->group['subsidiary']}", ['name' => 'Renamed'])->assertOk();
});

test('an unresolved reciprocal variance blocks the finalization unless it is forced', function (): void {
    $this->putJson(GC_API."/perimeters/{$this->perimeterId}", ['fx_tolerance' => 1])->assertOk();

    gcExecute($this, $this->perimeterId)->assertOk()->assertJsonPath('data.warnings.0.code', 'reciprocal_variance');

    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/finalize")->assertStatus(409)->assertJsonPath('code', 'unresolved_variances');
    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/finalize", ['force' => true])->assertOk()->assertJsonPath('data.status', 'finalized');
});

test('the run can finalize the perimeter in one step', function (): void {
    gcExecute($this, $this->perimeterId, ['finalize' => true])->assertOk()->assertJsonPath('data.perimeter.status', 'finalized');

    gcActAs($this, $this->reader);
    $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix")->assertOk();
    gcExecute($this, $this->perimeterId)->assertForbidden();
});

test('the goodwill schedule is built by the run and a recorded write-down is deducted by the next run', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $schedule = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/goodwill")->assertOk()->json('data');

    expect($schedule)->toHaveCount(1)
        ->and($schedule[0]['kind'])->toBe('goodwill')
        ->and($schedule[0]['initial_difference'])->toBe('135.0000')
        ->and($schedule[0]['rows'][0]['amortization'])->toBe('27.0000')
        ->and($schedule[0]['rows'][0]['net_book_value'])->toBe('108.0000');

    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/goodwill/{$this->group['subsidiary']}/impairments", ['amount' => 20, 'reason' => 'Impairment test'])
        ->assertCreated()
        ->assertJsonPath('data.impairment', '20.0000');

    $this->getJson(GC_API."/perimeters/{$this->perimeterId}")->assertJsonPath('data.status', 'draft');

    gcExecute($this, $this->perimeterId)->assertOk();

    $after = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/goodwill")->json('data');
    expect($after[0]['rows'][0]['impairment'])->toBe('20.0000')
        ->and($after[0]['rows'][0]['net_book_value'])->toBe('88.0000')
        ->and($after[0]['rows'][0]['impairment_reason'])->toBe('Impairment test');

    $matrix = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/matrix")->json('data');
    expect(gcMatrixRow($matrix, '5410')['cells']['phase_3'])->toBe('20.0000')
        ->and(gcMatrixRow($matrix, '1710')['cells']['final'])->toBe('-47.0000');
});

test('a write-down must be positive and inside the life of the goodwill', function (): void {
    $url = GC_API."/perimeters/{$this->perimeterId}/goodwill/{$this->group['subsidiary']}/impairments";

    $this->postJson($url, ['amount' => 0, 'reason' => 'x'])->assertUnprocessable();
    $this->postJson($url, ['amount' => 10, 'reason' => 'Too late', 'fiscal_year' => 2030])->assertUnprocessable()->assertJsonPath('code', 'impairment_year_invalid');
    $this->postJson($url, ['amount' => 10, 'reason' => 'Before acquisition', 'fiscal_year' => 2020])->assertUnprocessable()->assertJsonPath('code', 'impairment_year_invalid');
    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/goodwill/{$this->group['holding']}/impairments", ['amount' => 10, 'reason' => 'Holding'])->assertUnprocessable();
});

test('the audit trail records who changed and ran the perimeter', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $events = collect($this->getJson(GC_API."/perimeters/{$this->perimeterId}/audit-trail")->assertOk()->json('data'));

    expect($events->pluck('action')->all())->toContain('perimeter_created')->toContain('node_created')->toContain('package_imported')->toContain('rates_saved')->toContain('lot_saved')->toContain('executed')
        ->and($events->firstWhere('action', 'executed')['user_id'])->toBe($this->owner->id)
        ->and($events->firstWhere('action', 'executed')['payload']['journals'])->toBe(6);
});

test('the results are not readable by another company', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    gcActAs($this, $this->outsider, $this->otherTenant);

    foreach (['matrix', 'statements', 'journals', 'translation', 'goodwill', 'reconciliation', 'audit-trail', 'validation', 'nodes', 'fx-rates'] as $path) {
        $this->getJson(GC_API."/perimeters/{$this->perimeterId}/{$path}")->assertNotFound();
    }

    $this->postJson(GC_API."/perimeters/{$this->perimeterId}/execute")->assertNotFound();
    $this->getJson(GC_API."/nodes/{$this->group['subsidiary']}/package")->assertNotFound();
});

test('the worksheet and the statements are exported to Excel and to an XBRL instance', function (): void {
    gcExecute($this, $this->perimeterId)->assertOk();

    $xlsx = $this->get(GC_API."/perimeters/{$this->perimeterId}/export/xlsx");
    $xlsx->assertOk()->assertHeader('Content-Type', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
    expect($xlsx->headers->get('Content-Disposition'))->toContain('consolidation-GC-2025-2025.xlsx')
        ->and(substr((string) $xlsx->getContent(), 0, 2))->toBe('PK');

    $xbrl = $this->get(GC_API."/perimeters/{$this->perimeterId}/export/xbrl");
    $xbrl->assertOk()->assertHeader('Content-Type', 'application/xml');
    $xml = simplexml_load_string((string) $xbrl->getContent());

    expect($xml)->not->toBeFalse()
        ->and((string) $xbrl->getContent())->toContain('<xbrli:xbrl')
        ->and((string) $xbrl->getContent())->toContain('cons:TotalAssets')
        ->and((string) $xbrl->getContent())->toContain('cons:PresentationCurrency>CHF<')
        ->and((string) $xbrl->getContent())->toContain('cons:NetIncomeAttributableToNonControllingInterests')
        ->and((string) $xbrl->getContent())->toContain('>21.83<');
});

test('an export before the run is refused', function (): void {
    $this->get(GC_API."/perimeters/{$this->perimeterId}/export/xlsx")->assertStatus(409);
    $this->get(GC_API."/perimeters/{$this->perimeterId}/export/xbrl")->assertStatus(409);
});
