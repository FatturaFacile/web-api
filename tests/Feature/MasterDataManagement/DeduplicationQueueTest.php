<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\RateLimiter;
use Modules\MasterDataManagement\Jobs\EnrichBusinessPartnersBatchJob;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;
use Modules\MasterDataManagement\Models\PartnerMergeAuditRecord;

require_once __DIR__.'/MdmSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Cache::flush();
    config(['services.registro_imprese.token' => null]);
    mdmSetUp($this);
});

/**
 * @param  array<string, mixed>  $overrides
 */
function mdmCandidate(object $test, Contact $existing, ?Contact $other, array $overrides = []): MasterDataDeduplicationCandidate
{
    return MasterDataDeduplicationCandidate::create(array_merge([
        'tenant_id' => $test->tenant->id,
        'existing_partner_id' => $existing->id,
        'other_partner_id' => $other?->id,
        'incoming_partner_payload' => ['company_name' => $other?->company_name ?? 'Incoming'],
        'similarity_score_percentage' => 88.5,
        'match_reasons' => ['FuzzyNameTrigram'],
        'source' => $other === null ? 'pre_save' : 'batch_scan',
        'resolution_action' => 'Pending',
    ], $overrides));
}

test('the review queue lists pending candidates best first with both partners and filters by state, score and partner', function (): void {
    $a = mdmPartner(['company_name' => 'Alfa']);
    $b = mdmPartner(['company_name' => 'Alfa Srl']);
    $c = mdmPartner(['company_name' => 'Beta']);
    $high = mdmCandidate($this, $a, $b, ['similarity_score_percentage' => 97]);
    $low = mdmCandidate($this, $b, $c, ['similarity_score_percentage' => 60]);
    mdmCandidate($this, $a, $c, ['resolution_action' => 'Discard']);
    mdmCandidate($this, $a, null);

    $this->getJson(MDM_API.'/duplicates?resolution_action=Pending&source=batch_scan')->assertOk()
        ->assertJsonPath('meta.total', 2)
        ->assertJsonPath('data.0.id', $high->id)
        ->assertJsonPath('data.0.existing_partner.display_name', 'Alfa')
        ->assertJsonPath('data.0.other_partner.display_name', 'Alfa Srl')
        ->assertJsonPath('data.1.id', $low->id);

    $this->getJson(MDM_API.'/duplicates?min_score=90')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(MDM_API.'/duplicates?partner_id='.$c->id.'&resolution_action=Pending')->assertOk()->assertJsonPath('meta.total', 1);
});

test('only the candidates of the company are listed and resolved', function (): void {
    $foreignA = mdmPartner(['company_name' => 'Altrove A'], $this->otherTenant);
    $foreignB = mdmPartner(['company_name' => 'Altrove B'], $this->otherTenant);
    $foreign = treasuryInTenant($this->otherTenant, fn (): MasterDataDeduplicationCandidate => MasterDataDeduplicationCandidate::create([
        'tenant_id' => $this->otherTenant->id, 'existing_partner_id' => $foreignA->id, 'other_partner_id' => $foreignB->id,
        'incoming_partner_payload' => [], 'similarity_score_percentage' => 90, 'match_reasons' => [], 'source' => 'batch_scan', 'resolution_action' => 'Pending',
    ]));

    $this->getJson(MDM_API.'/duplicates')->assertOk()->assertJsonPath('meta.total', 0);
    $this->postJson(MDM_API.'/duplicates/'.$foreign->id.'/resolve', ['action' => 'KeepBoth'])->assertNotFound();
});

test('KeepBoth and Discard close the candidate with who decided and when', function (): void {
    $a = mdmPartner(['company_name' => 'Alfa']);
    $b = mdmPartner(['company_name' => 'Alfa Srl']);
    $keep = mdmCandidate($this, $a, $b);
    $discard = mdmCandidate($this, $a, null);

    $this->postJson(MDM_API."/duplicates/{$keep->id}/resolve", ['action' => 'KeepBoth'])->assertOk()
        ->assertJsonPath('data.resolution_action', 'KeepBoth')
        ->assertJsonPath('data.resolved_by_user_id', $this->actor->id);
    $this->postJson(MDM_API."/duplicates/{$discard->id}/resolve", ['action' => 'Discard'])->assertOk()->assertJsonPath('data.resolution_action', 'Discard');

    expect($keep->refresh()->resolved_at)->not->toBeNull()
        ->and(Contact::query()->whereIn('id', [$a->id, $b->id])->count())->toBe(2);

    $this->postJson(MDM_API."/duplicates/{$keep->id}/resolve", ['action' => 'Discard'])->assertStatus(422);
});

test('resolving a batch candidate with Merge runs the atomic merge and discards the other candidates of the absorbed partner', function (): void {
    $a = mdmPartner(['company_name' => 'Alfa']);
    $b = mdmPartner(['company_name' => 'Alfa Srl', 'email' => 'a@alfa.it']);
    $c = mdmPartner(['company_name' => 'Alfa Spa']);
    mdmLinkRows($b);
    $pair = mdmCandidate($this, $a, $b);
    $sibling = mdmCandidate($this, $b, $c);

    $this->postJson(MDM_API."/duplicates/{$pair->id}/resolve", ['action' => 'Merge', 'survivor_partner_id' => $a->id])->assertOk()
        ->assertJsonPath('data.resolution_action', 'Merge');

    expect(Contact::query()->whereKey($b->id)->exists())->toBeFalse()
        ->and(Contact::query()->findOrFail($a->id)->email)->toBe('a@alfa.it')
        ->and(PartnerMergeAuditRecord::query()->count())->toBe(1)
        ->and($sibling->refresh()->resolution_action->value)->toBe('Discard');
});

test('the survivor of a candidate merge can be the other partner', function (): void {
    $a = mdmPartner(['company_name' => 'Alfa']);
    $b = mdmPartner(['company_name' => 'Alfa Srl']);
    $pair = mdmCandidate($this, $a, $b);

    $this->postJson(MDM_API."/duplicates/{$pair->id}/resolve", ['action' => 'Merge', 'survivor_partner_id' => $b->id])->assertOk();

    expect(Contact::query()->whereKey($a->id)->exists())->toBeFalse()
        ->and(Contact::query()->whereKey($b->id)->exists())->toBeTrue();
});

test('a pre-save candidate has no second stored partner and cannot be merged, and a stranger cannot be the survivor', function (): void {
    $a = mdmPartner(['company_name' => 'Alfa']);
    $b = mdmPartner(['company_name' => 'Alfa Srl']);
    $stranger = mdmPartner(['company_name' => 'Gamma']);
    $preSave = mdmCandidate($this, $a, null);
    $pair = mdmCandidate($this, $a, $b);

    $this->postJson(MDM_API."/duplicates/{$preSave->id}/resolve", ['action' => 'Merge', 'survivor_partner_id' => $a->id])->assertStatus(422);
    $this->postJson(MDM_API."/duplicates/{$pair->id}/resolve", ['action' => 'Merge', 'survivor_partner_id' => $stranger->id])->assertStatus(422);
    $this->postJson(MDM_API."/duplicates/{$pair->id}/resolve", ['action' => 'Merge'])->assertStatus(422);
    $this->postJson(MDM_API."/duplicates/{$pair->id}/resolve", ['action' => 'Pending'])->assertStatus(422);

    expect($pair->refresh()->resolution_action->value)->toBe('Pending');
});

test('the batch scan queues the enrichment of the company and rejects a read-only role', function (): void {
    Queue::fake();

    $this->postJson(MDM_API.'/batch-enrich', ['enrich' => true, 'scan_duplicates' => false])->assertStatus(202)->assertJsonPath('data.scan_duplicates', false);

    Queue::assertPushed(EnrichBusinessPartnersBatchJob::class, fn (EnrichBusinessPartnersBatchJob $job): bool => $job->tenantId === $this->tenant->id && $job->enrich && ! $job->scanDuplicates);

    treasuryActor($this, 'accountant_readonly');
    $this->postJson(MDM_API.'/batch-enrich')->assertForbidden();
});

test('the batch job records each pair of existing duplicates once and never again after a decision', function (): void {
    $a = mdmPartner(['company_name' => 'Rossi Costruzioni S.r.l.', 'vat_number' => '00743110157']);
    $b = mdmPartner(['company_name' => 'Rossi Costruzioni', 'vat_number' => 'IT00743110157']);
    mdmPartner(['company_name' => 'Verdi Giardini']);

    dispatch_sync(new EnrichBusinessPartnersBatchJob($this->tenant->id, false, true));
    dispatch_sync(new EnrichBusinessPartnersBatchJob($this->tenant->id, false, true));

    $candidates = MasterDataDeduplicationCandidate::query()->get();
    expect($candidates)->toHaveCount(1)
        ->and([$candidates[0]->existing_partner_id, $candidates[0]->other_partner_id])->toEqualCanonicalizing([$a->id, $b->id])
        ->and($candidates[0]->source)->toBe('batch_scan')
        ->and($candidates[0]->match_reasons)->toContain('ExactVatMatch')
        ->and($candidates[0]->similarity_score_percentage)->toBe(100.0);

    $candidates[0]->update(['resolution_action' => 'KeepBoth']);
    dispatch_sync(new EnrichBusinessPartnersBatchJob($this->tenant->id, false, true));

    expect(MasterDataDeduplicationCandidate::query()->count())->toBe(1);
});

test('the batch job certifies the partners by identifier, fills only the empty SDI code and PEC and never touches the identifiers', function (): void {
    config(['services.registro_imprese.token' => 'test-token']);
    Http::fake([
        '*ec.europa.eu/*' => Http::response(mdmViesBody()),
        '*company.openapi.com/IT-advanced/*' => Http::response(['data' => ['vatCode' => '00743110157', 'companyName' => 'ROSSI COSTRUZIONI S.R.L.', 'activityStatus' => 'ATTIVA', 'reaCode' => '1234567', 'cciaa' => 'MI', 'shareCapital' => 10000]]),
        '*company.openapi.com/IT-sdi/*' => Http::response(['data' => ['sdiCode' => 'ABC1234']]),
        '*pec.openapi.com/IT-pec/*' => Http::response(['data' => ['pec' => 'registry@pec.rossi.it']]),
    ]);
    $partner = mdmPartner(['company_name' => 'Rossi', 'vat_number' => '00743110157', 'pec' => 'mine@rossi.it']);
    $noIdentifier = mdmPartner(['company_name' => 'Senza partita iva']);

    dispatch_sync(new EnrichBusinessPartnersBatchJob($this->tenant->id, true, false));

    $fresh = Contact::query()->findOrFail($partner->id);
    expect($fresh->registry_source)->toBe('ItalianBusinessRegisterCciaa')
        ->and($fresh->rea_number_province)->toBe('MI-1234567')
        ->and($fresh->share_capital)->toBe('10000.00')
        ->and($fresh->legal_form)->toBe('SRL')
        ->and($fresh->vat_active_status)->toBe('Active')
        ->and($fresh->registry_last_verified_at)->not->toBeNull()
        ->and($fresh->sdi_code)->toBe('ABC1234')
        ->and($fresh->pec)->toBe('mine@rossi.it')
        ->and($fresh->vat_number)->toBe('00743110157')
        ->and($fresh->company_name)->toBe('Rossi')
        ->and(Contact::query()->findOrFail($noIdentifier->id)->registry_last_verified_at)->toBeNull();
});

test('a partner verified recently is not queried again', function (): void {
    Http::fake(['*' => Http::response(mdmViesBody())]);
    mdmPartner(['company_name' => 'Rossi', 'vat_number' => '00743110157', 'registry_last_verified_at' => now()->subDays(5)]);

    dispatch_sync(new EnrichBusinessPartnersBatchJob($this->tenant->id, true, false));

    Http::assertNothingSent();
});

test('when the call budget is spent the job queues its continuation one minute later from the partner it stopped at', function (): void {
    Queue::fake();
    Http::fake(['*' => Http::response(mdmViesBody())]);
    config(['mdm.batch.registry_calls_per_minute' => 1]);
    RateLimiter::clear('mdm:batch:'.$this->tenant->id);
    mdmPartner(['company_name' => 'Uno', 'vat_number' => '00743110157']);
    mdmPartner(['company_name' => 'Due', 'vat_number' => '01114601006']);
    $firstId = (string) Contact::query()->orderBy('id')->value('id');

    app()->call([new EnrichBusinessPartnersBatchJob($this->tenant->id, true, false), 'handle']);

    Queue::assertPushed(EnrichBusinessPartnersBatchJob::class, fn (EnrichBusinessPartnersBatchJob $job): bool => $job->afterId === $firstId && $job->delay !== null && $job->delay > 0);
});

test('the artisan command queues one job per company, or runs the chosen one', function (): void {
    Queue::fake();

    $this->artisan('mdm:enrich-partners', ['--tenant' => $this->tenant->id, '--no-scan' => true])->assertSuccessful();
    Queue::assertPushed(EnrichBusinessPartnersBatchJob::class, fn (EnrichBusinessPartnersBatchJob $job): bool => $job->tenantId === $this->tenant->id && $job->enrich && ! $job->scanDuplicates);

    $this->artisan('mdm:enrich-partners', ['--no-enrich' => true, '--no-scan' => true])->assertExitCode(2);
});

test('the search columns of partners stored before the module are backfilled by the batch job', function (): void {
    $partner = mdmPartner(['company_name' => 'Rossi Costruzioni S.r.l.']);
    DB::table('contacts')->where('id', $partner->id)->update(['normalized_legal_name' => null, 'phonetic_code' => null]);

    dispatch_sync(new EnrichBusinessPartnersBatchJob($this->tenant->id, false, false));

    expect(Contact::query()->findOrFail($partner->id)->normalized_legal_name)->toBe('rossi costruzioni');
});
