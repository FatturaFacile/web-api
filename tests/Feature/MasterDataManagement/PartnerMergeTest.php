<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Database\QueryException;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\MasterDataManagement\Application\Services\PartnerRelationReassigner;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;
use Modules\MasterDataManagement\Models\PartnerMergeAuditRecord;

require_once __DIR__.'/MdmSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mdmSetUp($this);
});

test('a merge moves every reference to the survivor, applies the chosen fields and soft deletes the absorbed partner', function (): void {
    $survivor = mdmPartner(['company_name' => 'Rossi Srl', 'vat_number' => '00743110157', 'email' => null, 'payment_terms_days' => 30]);
    $absorbed = mdmPartner(['company_name' => 'Rossi Costruzioni S.r.l.', 'vat_number' => '00743110157', 'email' => 'info@rossi.it', 'sdi_code' => 'ABC1234', 'phone' => '02 1234567']);
    mdmLinkRows($absorbed);
    mdmLinkRows($survivor);

    $response = $this->postJson(MDM_API.'/merge', [
        'survivor_partner_id' => $survivor->id,
        'absorbed_partner_ids' => [$absorbed->id],
        'field_resolutions' => ['company_name' => $absorbed->id],
    ])->assertOk();

    $response->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.survivor_partner_id', $survivor->id)
        ->assertJsonPath('data.0.absorbed_partner_id', $absorbed->id)
        ->assertJsonPath('data.0.field_resolution_map.company_name.winner', 'absorbed')
        ->assertJsonPath('data.0.field_resolution_map.company_name.new_value', 'Rossi Costruzioni S.r.l.')
        ->assertJsonPath('data.0.field_resolution_map.email.winner', 'filled')
        ->assertJsonPath('data.0.absorbed_partner_snapshot.company_name', 'Rossi Costruzioni S.r.l.');

    $fresh = Contact::query()->findOrFail($survivor->id);
    expect($fresh->company_name)->toBe('Rossi Costruzioni S.r.l.')
        ->and($fresh->email)->toBe('info@rossi.it')
        ->and($fresh->sdi_code)->toBe('ABC1234')
        ->and($fresh->phone)->toBe('02 1234567')
        ->and($fresh->normalized_legal_name)->toBe('rossi costruzioni')
        ->and(DB::table('contact_addresses')->where('contact_id', $survivor->id)->count())->toBe(2)
        ->and(DB::table('contact_addresses')->where('contact_id', $absorbed->id)->count())->toBe(0)
        ->and(DB::table('contact_persons')->where('contact_id', $survivor->id)->count())->toBe(2);

    $gone = Contact::withTrashed()->findOrFail($absorbed->id);
    expect($gone->trashed())->toBeTrue()
        ->and($gone->merged_into_partner_id)->toBe($survivor->id)
        ->and(Contact::query()->whereKey($absorbed->id)->exists())->toBeFalse();
});

test('the audit record keeps the snapshot, the field resolution and the counters of what moved', function (): void {
    $survivor = mdmPartner(['company_name' => 'Alfa']);
    $absorbed = mdmPartner(['company_name' => 'Alfa Srl', 'iban' => 'IT60X0542811101000000123456']);
    mdmLinkRows($absorbed);

    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id, 'absorbed_partner_ids' => [$absorbed->id]])->assertOk();

    $record = PartnerMergeAuditRecord::query()->firstOrFail();

    expect($record->tenant_id)->toBe($this->tenant->id)
        ->and($record->survivor_partner_id)->toBe($survivor->id)
        ->and($record->absorbed_partner_id)->toBe($absorbed->id)
        ->and($record->executed_by_user_id)->toBe($this->actor->id)
        ->and($record->absorbed_partner_snapshot['company_name'])->toBe('Alfa Srl')
        ->and($record->absorbed_partner_snapshot['iban'])->toEndWith('3456')->not->toContain('IT60X')
        ->and($record->absorbed_partner_snapshot)->not->toHaveKey('iban_bidx')
        ->and($record->reassigned_relations_summary['repointed'])->toHaveKey('contact_addresses.contact_id')
        ->and($record->reassigned_relations_summary['repointed']['contact_persons.contact_id'])->toBe(1)
        ->and($record->reassigned_invoices_count)->toBe(0)
        ->and($record->field_resolution_map['iban']['winner'])->toBe('filled')
        ->and(json_encode($record->field_resolution_map))->not->toContain('IT60X0542811101000000123456');

    $this->getJson(MDM_API.'/merge-audits')->assertOk()
        ->assertJsonPath('meta.total', 1)
        ->assertJsonPath('data.0.survivor_partner.display_name', 'Alfa')
        ->assertJsonPath('data.0.absorbed_partner.display_name', 'Alfa Srl');

    $this->getJson(MDM_API.'/merge-audits?absorbed_partner_id='.(string) Str::uuid())->assertOk()->assertJsonPath('meta.total', 0);
});

test('several partners are absorbed at once and each gets its own audit record', function (): void {
    $survivor = mdmPartner(['company_name' => 'Alfa']);
    $one = mdmPartner(['company_name' => 'Alfa Uno']);
    $two = mdmPartner(['company_name' => 'Alfa Due']);

    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id, 'absorbed_partner_ids' => [$one->id, $two->id]])->assertOk()->assertJsonCount(2, 'data');

    expect(PartnerMergeAuditRecord::query()->count())->toBe(2)
        ->and(Contact::query()->whereIn('id', [$one->id, $two->id])->count())->toBe(0);
});

test('a partner of another company cannot be merged and nothing changes', function (): void {
    $survivor = mdmPartner(['company_name' => 'Alfa']);
    $foreign = mdmPartner(['company_name' => 'Alfa Altrove'], $this->otherTenant);

    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id, 'absorbed_partner_ids' => [$foreign->id]])
        ->assertNotFound()
        ->assertHeader('Content-Type', 'application/problem+json');

    expect(Contact::withoutGlobalScopes()->whereKey($foreign->id)->first()?->trashed())->toBeFalse()
        ->and(PartnerMergeAuditRecord::query()->count())->toBe(0);
});

test('a partner cannot be merged into itself and a field source must be one of the merged partners', function (): void {
    $survivor = mdmPartner(['company_name' => 'Alfa']);
    $absorbed = mdmPartner(['company_name' => 'Beta']);

    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id, 'absorbed_partner_ids' => [$survivor->id]])->assertStatus(422);
    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id, 'absorbed_partner_ids' => [$absorbed->id], 'field_resolutions' => ['company_name' => (string) Str::uuid()]])
        ->assertStatus(422)
        ->assertHeader('Content-Type', 'application/problem+json');
    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id, 'absorbed_partner_ids' => [$absorbed->id], 'field_resolutions' => ['tenant_id' => $absorbed->id]])->assertStatus(422);
    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id])->assertStatus(422);

    expect(Contact::query()->whereKey($absorbed->id)->exists())->toBeTrue();
});

test('the merge is atomic: when a reference cannot be moved, nothing is merged', function (): void {
    $survivor = mdmPartner(['company_name' => 'Alfa']);
    $absorbed = mdmPartner(['company_name' => 'Alfa Srl', 'email' => 'a@alfa.it']);
    mdmLinkRows($absorbed);

    $this->partialMock(PartnerRelationReassigner::class, function ($mock): void {
        $mock->shouldReceive('reassign')->andThrow(new QueryException('sqlite', 'update', [], new Exception('constraint refused')));
    });

    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id, 'absorbed_partner_ids' => [$absorbed->id]])
        ->assertStatus(422)
        ->assertHeader('Content-Type', 'application/problem+json');

    expect(Contact::query()->whereKey($absorbed->id)->exists())->toBeTrue()
        ->and(Contact::query()->findOrFail($survivor->id)->email)->toBeNull()
        ->and(DB::table('contact_addresses')->where('contact_id', $absorbed->id)->count())->toBe(1)
        ->and(PartnerMergeAuditRecord::query()->count())->toBe(0);
});

test('the preview shows each partner with its fields and the documents a merge would move', function (): void {
    $left = mdmPartner(['company_name' => 'Alfa', 'iban' => 'IT60X0542811101000000123456']);
    $right = mdmPartner(['company_name' => 'Alfa Srl']);
    mdmLinkRows($right);
    mdmLinkRows($right);

    $response = $this->getJson(MDM_API.'/merge-preview?partner_ids[]='.$left->id.'&partner_ids[]='.$right->id)->assertOk();

    $response->assertJsonCount(2, 'data')
        ->assertJsonPath('data.0.partner.id', $left->id)
        ->assertJsonPath('data.0.fields.company_name', 'Alfa')
        ->assertJsonPath('data.1.linked_documents.addresses', 2)
        ->assertJsonPath('data.1.linked_documents.contacts', 2)
        ->assertJsonPath('data.1.linked_documents.invoices', 0);
    expect($response->json('data.0.fields.iban'))->toEndWith('3456')->not->toContain('IT60');

    $this->getJson(MDM_API.'/merge-preview?partner_ids[]='.$left->id)->assertStatus(422);
    $this->getJson(MDM_API.'/merge-preview?partner_ids[]='.$left->id.'&partner_ids[]='.(string) Str::uuid())->assertNotFound();
});

test('the references are classified into invoices, orders, ledger entries and the rest', function (): void {
    $groups = app(PartnerRelationReassigner::class)->classify([
        'invoices.contact_id' => 4, 'credit_notes.contact_id' => 1, 'invoice_items.contact_id' => 9,
        'sales_orders.contact_id' => 2, 'purchase_orders.supplier_id' => 3, 'quotes.contact_id' => 5,
        'journal_entry_lines.contact_id' => 7, 'contact_addresses.contact_id' => 2, 'payments.contact_id' => 6,
    ]);

    expect($groups)->toBe(['invoices' => 5, 'orders' => 10, 'ledger_entries' => 7, 'other' => 17]);
});

test('every foreign key to contacts is discovered from the database catalogue', function (): void {
    $columns = collect(app(PartnerRelationReassigner::class)->referencingColumns())->map(fn (array $c): string => $c[0].'.'.$c[1]);

    expect($columns)->toContain('contact_addresses.contact_id', 'contact_persons.contact_id', 'contacts.parent_id');
});

test('children of an absorbed partner in the corporate hierarchy follow the survivor', function (): void {
    $survivor = mdmPartner(['company_name' => 'Holding Alfa']);
    $absorbed = mdmPartner(['company_name' => 'Holding Alfa Srl']);
    $child = mdmPartner(['company_name' => 'Filiale', 'parent_id' => $absorbed->id]);

    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id, 'absorbed_partner_ids' => [$absorbed->id]])->assertOk();

    expect(Contact::query()->findOrFail($child->id)->parent_id)->toBe($survivor->id);
});

test('a direct merge closes the review queue: the pair is marked Merge and the other candidates of the absorbed partner are discarded', function (): void {
    $survivor = mdmPartner(['company_name' => 'Alfa']);
    $absorbed = mdmPartner(['company_name' => 'Alfa Srl']);
    $other = mdmPartner(['company_name' => 'Alfa Spa']);
    $row = fn (Contact $left, Contact $right) => MasterDataDeduplicationCandidate::create([
        'tenant_id' => $this->tenant->id, 'existing_partner_id' => $left->id, 'other_partner_id' => $right->id, 'incoming_partner_payload' => [],
        'similarity_score_percentage' => 90, 'match_reasons' => ['FuzzyNameTrigram'], 'source' => 'batch_scan', 'resolution_action' => 'Pending',
    ]);
    $pair = $row($survivor, $absorbed);
    $sibling = $row($absorbed, $other);
    $untouched = $row($survivor, $other);

    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => $survivor->id, 'absorbed_partner_ids' => [$absorbed->id]])->assertOk();

    expect($pair->refresh()->resolution_action->value)->toBe('Merge')
        ->and($pair->resolved_by_user_id)->toBe($this->actor->id)
        ->and($sibling->refresh()->resolution_action->value)->toBe('Discard')
        ->and($untouched->refresh()->resolution_action->value)->toBe('Pending');
});
