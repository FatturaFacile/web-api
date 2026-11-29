<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\NotaryVertical\Application\Services\RepertoryNumbering;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;
use Modules\NotaryVertical\Models\RepertoryEntry;
use Modules\NotaryVertical\Models\RepertorySequence;

require_once __DIR__.'/NotarySupport.php';

uses(RefreshDatabase::class);

test('the repertory numbers are consecutive inside a series and independent between series', function (): void {
    ntSetUp($this);
    ntStipulated($this);
    ntStipulated($this);
    $will = ntReady($this, ['category' => 'succession_will', 'property_scenario' => null]);

    $this->postJson(NT_API.'/dossiers/'.$will->id.'/stipulate')
        ->assertOk()
        ->assertJsonPath('data.repertory.series', 'ultima_volonta')
        ->assertJsonPath('data.repertory.repertory_number', 1);

    $numbers = RepertoryEntry::query()->where('series', 'atti_tra_vivi')->orderBy('repertory_number')->pluck('repertory_number')->all();
    expect($numbers)->toBe([1, 2]);
});

test('the numbering restarts every year and is independent for every notary', function (): void {
    ntSetUp($this);
    ntStipulated($this);
    $other = ntStipulated($this, ['notary_code' => 'NOT-002']);

    expect(RepertoryEntry::query()->where('dossier_id', $other->id)->firstOrFail()->repertory_number)->toBe(1);

    $this->travelTo('2028-01-10 10:00:00');
    $next = ntStipulated($this);
    $entry = RepertoryEntry::query()->where('dossier_id', $next->id)->firstOrFail();

    expect($entry->year)->toBe(2028)
        ->and($entry->repertory_number)->toBe(1);
});

test('the collection number is a progressive series of its own for the collected deeds only', function (): void {
    ntSetUp($this);
    $first = ntStipulated($this, [], true);
    $second = ntStipulated($this, [], false);
    $third = ntStipulated($this, [], true);

    $collections = RepertoryEntry::query()->whereIn('dossier_id', [$first->id, $second->id, $third->id])->orderBy('repertory_number')->pluck('collection_number')->all();
    expect($collections)->toBe([1, null, 2]);
});

test('a number consumed by a failed entry is given back: there are no gaps', function (): void {
    ntSetUp($this);
    $first = ntStipulated($this);
    $numbering = app(RepertoryNumbering::class);

    // The deed already has its entry: the second issue is refused and must not consume a number.
    expect(fn () => $numbering->issue($first, now(), ['fee_cents' => 0, 'archive_tax_cents' => 0, 'cassa_cents' => 0, 'cantonal_duties_cents' => 0], false, 'x'))
        ->toThrow(NotaryException::class);

    $next = ntStipulated($this);

    expect(RepertoryEntry::query()->where('dossier_id', $next->id)->firstOrFail()->repertory_number)->toBe(2)
        ->and(RepertorySequence::query()->where('series', 'atti_tra_vivi')->firstOrFail()->last_number)->toBe(2);
});

test('a repertory entry can be neither changed nor deleted', function (): void {
    ntSetUp($this);
    $dossier = ntStipulated($this);
    $entry = RepertoryEntry::query()->where('dossier_id', $dossier->id)->firstOrFail();

    expect(fn () => $entry->update(['parties_summary' => 'Changed']))->toThrow(NotaryException::class)
        ->and(fn () => $entry->delete())->toThrow(NotaryException::class);
});

test('the entry carries the repertory fee, the archive tax of 10 percent and the Cassa contribution', function (): void {
    ntSetUp($this);
    $dossier = ntStipulated($this);

    $entry = RepertoryEntry::query()->where('dossier_id', $dossier->id)->firstOrFail();

    // 250,000: bracket 100,000 - 500,000 = 1,050 + 0.35 % of 150,000 = 1,575.00; archive tax 10 % = 157.50; Cassa 4 % = 63.00
    expect($entry->repertory_fee)->toBe('1575.00')
        ->and($entry->archive_tax)->toBe('157.50')
        ->and($entry->cassa_contribution)->toBe('63.00')
        ->and($entry->declared_value)->toBe('250000.00')
        ->and($entry->legal_nature->value)->toBe('real_estate_conveyance');
});

test('the register is filtered by series, year and text', function (): void {
    ntSetUp($this);
    ntStipulated($this);
    $will = ntReady($this, ['category' => 'succession_will', 'property_scenario' => null]);
    $this->postJson(NT_API.'/dossiers/'.$will->id.'/stipulate')->assertOk();

    $this->getJson(NT_API.'/repertory?series=ultima_volonta')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.series', 'ultima_volonta');
    $this->getJson(NT_API.'/repertory?series=atti_tra_vivi&year=2027')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(NT_API.'/repertory?year=2030')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(NT_API.'/repertory?q=bianchi')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(NT_API.'/repertory?from=2027-01-19')->assertOk()->assertJsonCount(0, 'data');
});

test('the monthly archive return totals the fees, the archive tax and the Cassa of the month per series', function (): void {
    ntSetUp($this);
    ntStipulated($this);
    ntStipulated($this);
    $will = ntReady($this, ['category' => 'succession_will', 'property_scenario' => null]);
    $this->postJson(NT_API.'/dossiers/'.$will->id.'/stipulate')->assertOk();

    $response = $this->postJson(NT_API.'/archive-returns', ['notary_code' => 'NOT-001', 'year' => 2027, 'month' => 1])
        ->assertCreated()
        ->assertJsonPath('data.entries_count', 3)
        // 2 x 1,575.00 + the fixed fee of a will, 300.00
        ->assertJsonPath('data.total_repertory_fees', '3450.00')
        ->assertJsonPath('data.total_archive_tax', '345.00')
        ->assertJsonPath('data.total_cassa', '138.00')
        ->assertJsonPath('data.series_summary.atti_tra_vivi.count', 2)
        ->assertJsonPath('data.series_summary.ultima_volonta.count', 1);
    $id = (string) $response->json('data.id');

    // Generating the same month again replaces its totals instead of adding a row.
    $this->postJson(NT_API.'/archive-returns', ['notary_code' => 'NOT-001', 'year' => 2027, 'month' => 1])->assertCreated()->assertJsonPath('data.id', $id);
    $this->getJson(NT_API.'/archive-returns?year=2027')->assertOk()->assertJsonCount(1, 'data');

    $csv = $this->get(NT_API.'/archive-returns/'.$id.'/export')->assertOk()->assertHeader('Content-Type', 'text/csv; charset=UTF-8')->streamedContent();
    expect($csv)->toContain('series,repertory_number')
        ->and($csv)->toContain('TOTAL')
        ->and(substr_count($csv, "\n"))->toBeGreaterThanOrEqual(5);
});

test('a month without deeds has no return', function (): void {
    ntSetUp($this);

    $this->postJson(NT_API.'/archive-returns', ['notary_code' => 'NOT-001', 'year' => 2027, 'month' => 3])->assertUnprocessable()->assertJsonPath('code', 'no_entries_in_month');
    $this->postJson(NT_API.'/archive-returns', ['notary_code' => 'NOT-001', 'year' => 2027, 'month' => 13])->assertUnprocessable()->assertJsonValidationErrors(['month']);
});

test('the dashboard counts the dossiers, the repertory of the month, the pending MUI and the AML alerts', function (): void {
    ntSetUp($this);
    ntDossier($this);
    [$stipulated] = ntWithMui($this);

    $this->getJson(NT_API.'/dashboard')
        ->assertOk()
        ->assertJsonPath('data.kpis.active_dossiers', 2)
        ->assertJsonPath('data.kpis.monthly_repertory_count', 1)
        ->assertJsonPath('data.kpis.pending_mui_filings', 1)
        ->assertJsonCount(1, 'data.alerts.aml')
        ->assertJsonPath('data.alerts.mui.0.dossier_id', (string) $stipulated->id)
        ->assertJsonPath('data.alerts.mui.0.days_left', 30);
});
