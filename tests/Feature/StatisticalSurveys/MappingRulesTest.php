<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\StatisticalSurveys\Models\MappingRule;

require_once __DIR__.'/StatSurveysSupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ssRulePayload(array $overrides = []): array
{
    return array_merge([
        'authority' => 'ISTAT_IT', 'survey_code' => 'ISTAT_SCI_PMI', 'field_code' => 'revenues_goods', 'source_domain' => 'ACCOUNTING_GL',
        'source_filter_criteria' => ['accounts' => ['it_general_ledger' => ['40.02']]], 'aggregation_method' => 'NET_BALANCE', 'rounding_rule' => 'THOUSANDS_EUR', 'sign_multiplier' => -1,
    ], $overrides);
}

test('the system default rules of both charts of accounts are seeded and listed', function (): void {
    ssSetUp($this);

    $this->getJson(SS_API.'/mapping-rules?per_page=100&survey_code=WS')->assertOk()->assertJsonPath('meta.total', 11)->assertJsonPath('data.0.is_system_default', true);

    $rule = collect($this->getJson(SS_API.'/mapping-rules?survey_code=WS&per_page=100')->json('data'))->firstWhere('field_code', 'operating_revenue');

    expect($rule['source_filter_criteria']['accounts'])->toHaveKeys(['ch_kmu_pme', 'it_general_ledger'])
        ->and($rule['sign_multiplier'])->toBe(-1)
        ->and($rule['rounding_rule'])->toBe('THOUSANDS_CHF')
        ->and($rule['section_code'])->toBe('WS_REVENUE');
});

test('the rules are filtered by authority and source domain', function (): void {
    ssSetUp($this);

    $this->getJson(SS_API.'/mapping-rules?authority=ISTAT_IT&source_domain=HR_TIME_ATTENDANCE&per_page=100')->assertOk()->assertJsonPath('meta.total', 6);
    $this->getJson(SS_API.'/mapping-rules?authority=UST_BFS_CH&source_domain=HOSPITALITY_FRONT_DESK&per_page=100')->assertOk()->assertJsonPath('meta.total', 19);
});

test('a company rule overrides the system default of a field in the next compilation', function (): void {
    ssSetUp($this);
    $goods = ssAccount($this->tenant, '40.01', 'Ricavi merci');
    $services = ssAccount($this->tenant, '40.02', 'Ricavi servizi');
    $bank = ssAccount($this->tenant, '18.01', 'Banca');
    ssEntry($this->tenant, '2026-03-10', [[$bank, 30000, 0], [$goods, 0, 30000]]);
    ssEntry($this->tenant, '2026-03-11', [[$bank, 8000, 0], [$services, 0, 8000]]);
    $id = ssObligation($this);

    expect(ssField(ssCompile($this, $id), 'revenues_goods')['effective_value'])->toBe(30000.0);

    $this->postJson(SS_API.'/mapping-rules', ssRulePayload())->assertCreated()->assertJsonPath('data.is_system_default', false)->assertJsonPath('data.section_code', 'SCI_A_REVENUES');
    $run = ssCompile($this, $id);

    expect(ssField($run, 'revenues_goods')['effective_value'])->toBe(8000.0)
        ->and(ssField($run, 'revenues_goods')['mapping']['is_system_default'])->toBeFalse()
        ->and(ssField($run, 'revenues_goods')['mapping']['source_filter_criteria']['accounts']['it_general_ledger'])->toBe(['40.02']);
});

test('a company rule can be changed and deleted, then the system default applies again', function (): void {
    ssSetUp($this);
    $id = (string) $this->postJson(SS_API.'/mapping-rules', ssRulePayload())->assertCreated()->json('data.id');

    $this->putJson(SS_API.'/mapping-rules/'.$id, ['rounding_rule' => 'NEAREST_INTEGER'])->assertOk()->assertJsonPath('data.rounding_rule', 'NEAREST_INTEGER');
    $this->deleteJson(SS_API.'/mapping-rules/'.$id)->assertOk();

    expect(MappingRule::withoutGlobalScopes()->whereNull('tenant_id')->where('field_code', 'revenues_goods')->exists())->toBeTrue()
        ->and(MappingRule::withoutGlobalScopes()->whereKey($id)->exists())->toBeFalse();
});

test('the system default rules are read-only', function (): void {
    ssSetUp($this);
    $system = MappingRule::withoutGlobalScopes()->whereNull('tenant_id')->where('field_code', 'revenues_goods')->firstOrFail();

    $this->putJson(SS_API.'/mapping-rules/'.$system->id, ['rounding_rule' => 'NEAREST_INTEGER'])->assertForbidden();
    $this->deleteJson(SS_API.'/mapping-rules/'.$system->id)->assertForbidden();
});

test('a rule targets a mapped field of the survey, once per company', function (): void {
    ssSetUp($this);

    $this->postJson(SS_API.'/mapping-rules', ssRulePayload(['field_code' => 'value_added']))->assertUnprocessable()->assertJsonPath('code', 'field_not_mappable');
    $this->postJson(SS_API.'/mapping-rules', ssRulePayload(['field_code' => 'no_such_field']))->assertUnprocessable()->assertJsonPath('code', 'field_not_mappable');
    $this->postJson(SS_API.'/mapping-rules', ssRulePayload(['authority' => 'UST_BFS_CH']))->assertUnprocessable()->assertJsonPath('code', 'survey_authority_mismatch');
    $this->postJson(SS_API.'/mapping-rules', ssRulePayload())->assertCreated();
    $this->postJson(SS_API.'/mapping-rules', ssRulePayload())->assertStatus(409)->assertJsonPath('code', 'rule_exists');
});

test('a rule is validated against the enumerations', function (): void {
    ssSetUp($this);

    $this->postJson(SS_API.'/mapping-rules', ssRulePayload(['source_domain' => 'WAREHOUSE', 'rounding_rule' => 'ROUND_UP', 'sign_multiplier' => 2]))
        ->assertUnprocessable()->assertJsonValidationErrors(['source_domain', 'rounding_rule', 'sign_multiplier']);
});

test('the rules of a company stay private', function (): void {
    ssSetUp($this);
    $id = (string) $this->postJson(SS_API.'/mapping-rules', ssRulePayload())->assertCreated()->json('data.id');
    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->putJson(SS_API.'/mapping-rules/'.$id, ['rounding_rule' => 'NEAREST_INTEGER'])->assertNotFound();
    expect(collect($this->getJson(SS_API.'/mapping-rules?field_code=revenues_goods&per_page=100')->json('data'))->pluck('id')->all())->not->toContain($id);
});
