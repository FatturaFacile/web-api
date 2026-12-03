<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\IntellectualProperty\Models\IpPatentBoxLedger;

require_once __DIR__.'/IpSupport.php';

uses(RefreshDatabase::class);

const IP_CH = 'CH_LAID_ART_24A_CANTONAL';
const IP_IT = 'IT_DL_146_2021_SUPER_DEDUCTION_110';

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ipBoxPayload(string $familyId, string $regime, int $year = 2026, array $overrides = []): array
{
    return array_merge([
        'ip_family_id' => $familyId, 'fiscal_year' => $year, 'tax_regime' => $regime, 'qualifying_rd_internal_costs' => 180000, 'qualifying_rd_unrelated_outsourced_costs' => 40000,
        'non_qualifying_related_party_rd_costs' => 20000, 'ip_acquisition_costs' => 0, 'eligible_ip_gross_income' => 300000, 'eligible_ip_net_profit' => 120000,
    ], $overrides);
}

test('the nexus ratio is capped at one and the Swiss relief applies to the nexus share of the net profit', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);

    $this->postJson(IP_API.'/patent-box/compute', ipBoxPayload((string) $family->id, IP_CH))->assertOk()
        ->assertJsonPath('data.oecd_nexus_ratio', 1)
        ->assertJsonPath('data.ch.relief_pct', 90)
        ->assertJsonPath('data.ch.nexus_qualifying_profit', 120000)
        ->assertJsonPath('data.ch.tax_exempt_ip_income', 108000)
        ->assertJsonPath('data.ch.rd_super_deduction_total', 330000)
        ->assertJsonPath('data.ch.rd_super_deduction_extra', 110000)
        ->assertJsonPath('data.it', null)
        ->assertJsonPath('data.currency', 'CHF');
});

test('related party and acquisition costs lower the nexus ratio below one', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);

    $this->postJson(IP_API.'/patent-box/compute', ipBoxPayload((string) $family->id, IP_CH, 2026, [
        'qualifying_rd_internal_costs' => 100000, 'qualifying_rd_unrelated_outsourced_costs' => 0, 'non_qualifying_related_party_rd_costs' => 100000, 'ip_acquisition_costs' => 100000,
        'ch_cantonal_relief_percentage' => 50,
    ]))->assertOk()
        ->assertJsonPath('data.oecd_nexus_ratio', 0.4333)
        ->assertJsonPath('data.ch.relief_pct', 50)
        ->assertJsonPath('data.ch.nexus_qualifying_profit', 52000)
        ->assertJsonPath('data.ch.tax_exempt_ip_income', 26000);
});

test('the cantonal relief is limited to 90 percent by the request', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);

    $this->postJson(IP_API.'/patent-box/compute', ipBoxPayload((string) $family->id, IP_CH, 2026, ['ch_cantonal_relief_percentage' => 120]))->assertUnprocessable()->assertJsonValidationErrors(['ch_cantonal_relief_percentage']);
    $this->postJson(IP_API.'/patent-box/compute', ipBoxPayload((string) $family->id, 'US_BOX'))->assertUnprocessable()->assertJsonValidationErrors(['tax_regime']);
});

test('the internal costs come from the approved timesheets of the R&D project of the year', function (): void {
    ipSetUp($this);
    $customer = ipContact($this->tenant);
    $projectId = (string) Str::uuid7();
    DB::table('projects')->insert([
        'id' => $projectId, 'tenant_id' => $this->tenant->id, 'contact_id' => $customer->id, 'project_number' => 'RD-1', 'name' => 'Valve R&D', 'planned_start_date' => '2025-01-01',
        'planned_end_date' => '2027-12-31', 'project_manager_user_id' => $this->actor->id, 'created_at' => now(), 'updated_at' => now(),
    ]);

    foreach ([['2026-02-10', 8, 'approved'], ['2026-03-10', 4, 'approved'], ['2026-03-11', 6, 'submitted'], ['2025-12-30', 5, 'approved']] as [$date, $hours, $status]) {
        DB::table('project_timesheets')->insert([
            'id' => (string) Str::uuid7(), 'tenant_id' => $this->tenant->id, 'project_id' => $projectId, 'user_id' => $this->actor->id, 'work_date' => $date, 'hours_worked' => $hours,
            'cost_rate' => 50, 'charge_rate' => 90, 'total_cost' => $hours * 50, 'total_charge' => $hours * 90, 'status' => $status, 'created_at' => now(), 'updated_at' => now(),
        ]);
    }

    $family = ipFamily($this, ['rd_project_id' => $projectId]);

    $this->postJson(IP_API.'/patent-box/compute', ipBoxPayload((string) $family->id, IP_IT, 2026, ['qualifying_rd_internal_costs' => null, 'qualifying_rd_unrelated_outsourced_costs' => 0, 'non_qualifying_related_party_rd_costs' => 0]))->assertOk()
        ->assertJsonPath('data.costs.qualifying_rd_internal_costs', 600)
        ->assertJsonPath('data.sources.internal.origin', 'timesheets');
});

test('the Italian super deduction accumulates until the right is granted and then unlocks the eight year recapture', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $filingId = ipFiling($this, (string) $family->id);

    $this->postJson(IP_API.'/patent-box/compute', ipBoxPayload((string) $family->id, IP_IT, 2026, ['qualifying_rd_internal_costs' => 100000, 'qualifying_rd_unrelated_outsourced_costs' => 0]))->assertOk()
        ->assertJsonPath('data.it.super_deduction_amount', 0)->assertJsonPath('data.it.accumulating_costs', 100000)->assertJsonPath('data.it.tracking.0.status', 'ACCUMULATING');

    $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_IT, 2025, ['qualifying_rd_internal_costs' => 50000, 'qualifying_rd_unrelated_outsourced_costs' => 0]))->assertCreated();
    $this->putJson(IP_API.'/filings/'.$filingId, ipFilingPayload(['registration_grant_date' => '2027-01-10', 'status' => 'GRANTED_REGISTERED']))->assertOk();

    $this->postJson(IP_API.'/patent-box/compute', ipBoxPayload((string) $family->id, IP_IT, 2027, ['qualifying_rd_internal_costs' => 100000, 'qualifying_rd_unrelated_outsourced_costs' => 0]))->assertOk()
        ->assertJsonPath('data.grant_year', 2027)
        ->assertJsonPath('data.it.unlocked_costs', 150000)
        ->assertJsonPath('data.it.super_deduction_amount', 165000)
        ->assertJsonPath('data.it.tracking.0.fiscal_year', 2025)
        ->assertJsonPath('data.it.tracking.0.status', 'UNLOCKED')
        ->assertJsonPath('data.ch', null);
});

test('a ledger is saved once per family, year and regime and starts the dossier', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);

    $id = (string) $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_CH))->assertCreated()
        ->assertJsonPath('data.penalty_protection_dossier_status', 'IN_PROGRESS')->assertJsonPath('data.ch_tax_exempt_ip_income', 108000)->assertJsonPath('data.estimated_tax_saving_amount', 15120)->json('data.id');
    $again = (string) $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_CH, 2026, ['eligible_ip_net_profit' => 100000]))->assertCreated()->json('data.id');

    expect($again)->toBe($id)
        ->and(IpPatentBoxLedger::query()->count())->toBe(1)
        ->and((float) IpPatentBoxLedger::query()->findOrFail($id)->ch_tax_exempt_ip_income)->toBe(90000.0);
    $this->getJson(IP_API.'/families/'.$family->id)->assertOk()->assertJsonPath('data.oecd_nexus_ratio', 1);
    $this->getJson(IP_API.'/patent-box/ledgers?fiscal_year=2026&tax_regime='.IP_CH)->assertOk()->assertJsonCount(1, 'data');
});

test('the dossier is generated with its SHA-256 hash, verified and sealed with a time stamp that freezes the ledger', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $id = (string) $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_CH))->assertCreated()->json('data.id');

    $this->postJson(IP_API.'/patent-box/ledgers/'.$id.'/seal')->assertUnprocessable()->assertJsonPath('code', 'dossier_not_ready');

    $generated = $this->postJson(IP_API.'/patent-box/ledgers/'.$id.'/dossier', [])->assertOk()->assertJsonPath('data.penalty_protection_dossier_status', 'READY_FOR_TIMESTAMP');
    expect($generated->json('data.digital_timestamp_hash'))->toHaveLength(64);

    $detail = $this->getJson(IP_API.'/patent-box/ledgers/'.$id)->assertOk()->assertJsonPath('data.dossier_snapshot.document', 'patent_box_documentation_dossier')
        ->assertJsonPath('data.dossier_snapshot.nexus.ratio', 1)->assertJsonPath('data.dossier_snapshot.family.code', $family->code);
    expect($detail->json('data.dossier_snapshot.legal_basis'))->toContain('Art. 24a-24b LAID');

    $this->getJson(IP_API.'/patent-box/ledgers/'.$id.'/verify')->assertOk()->assertJsonPath('data.valid', true)->assertJsonPath('data.status', 'READY_FOR_TIMESTAMP');

    $this->postJson(IP_API.'/patent-box/ledgers/'.$id.'/seal', [])->assertOk()
        ->assertJsonPath('data.penalty_protection_dossier_status', 'TIMESTAMPED_ARCHIVED')->assertJsonPath('data.digital_timestamp_provider', 'local-clock')->assertJsonPath('data.digital_timestamp_qualified', false);

    $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_CH))->assertUnprocessable()->assertJsonPath('code', 'dossier_sealed');
    $this->postJson(IP_API.'/patent-box/ledgers/'.$id.'/dossier', [])->assertUnprocessable()->assertJsonPath('code', 'dossier_sealed');
    $this->getJson(IP_API.'/patent-box/ledgers/'.$id.'/verify')->assertOk()->assertJsonPath('data.valid', true)->assertJsonPath('data.status', 'TIMESTAMPED_ARCHIVED');
});

test('generating the dossier with the seal flag does both in one step', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $id = (string) $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_IT))->assertCreated()->json('data.id');

    $this->postJson(IP_API.'/patent-box/ledgers/'.$id.'/dossier', ['seal' => true])->assertOk()->assertJsonPath('data.penalty_protection_dossier_status', 'TIMESTAMPED_ARCHIVED');
});

test('a dossier changed after the hash was taken is no longer valid and cannot be sealed', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $id = (string) $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_CH))->assertCreated()->json('data.id');
    $this->postJson(IP_API.'/patent-box/ledgers/'.$id.'/dossier', [])->assertOk();

    $ledger = IpPatentBoxLedger::query()->findOrFail($id);
    $snapshot = $ledger->dossier_snapshot;
    $snapshot['costs']['a_internal_rd'] = 1.0;
    $ledger->forceFill(['dossier_snapshot' => $snapshot])->save();

    $this->getJson(IP_API.'/patent-box/ledgers/'.$id.'/verify')->assertOk()->assertJsonPath('data.valid', false);
    $this->postJson(IP_API.'/patent-box/ledgers/'.$id.'/seal', [])->assertUnprocessable()->assertJsonPath('code', 'dossier_tampered');
});

test('saving the ledger again after a dossier was generated invalidates the stale dossier', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $id = (string) $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_CH))->assertCreated()->json('data.id');
    $this->postJson(IP_API.'/patent-box/ledgers/'.$id.'/dossier', [])->assertOk();

    $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_CH, 2026, ['qualifying_rd_internal_costs' => 1000]))->assertCreated()
        ->assertJsonPath('data.penalty_protection_dossier_status', 'IN_PROGRESS')->assertJsonPath('data.digital_timestamp_hash', null);
});

test('another company cannot compute, read or seal the ledgers of the family', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $id = (string) $this->postJson(IP_API.'/patent-box/ledgers', ipBoxPayload((string) $family->id, IP_CH))->assertCreated()->json('data.id');
    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->postJson(IP_API.'/patent-box/compute', ipBoxPayload((string) $family->id, IP_CH))->assertUnprocessable()->assertJsonValidationErrors(['ip_family_id']);
    $this->getJson(IP_API.'/patent-box/ledgers/'.$id)->assertNotFound()->assertJsonPath('code', 'ledger_not_found');
    $this->postJson(IP_API.'/patent-box/ledgers/'.$id.'/seal', [])->assertNotFound();
    $this->getJson(IP_API.'/patent-box/ledgers')->assertOk()->assertJsonCount(0, 'data');
});
