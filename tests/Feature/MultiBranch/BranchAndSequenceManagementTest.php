<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\SectionalDocumentSequence;

require_once __DIR__.'/MultiBranchSupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function mbItalianBranch(array $overrides = []): array
{
    return array_merge([
        'branch_code' => 'it-mil',
        'name' => 'Filiale di Milano',
        'branch_type' => 'RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA',
        'rea_office_province' => 'mi',
        'rea_local_unit_number' => '123456',
        'address_street' => 'Via Torino 1',
        'address_city' => 'Milano',
        'address_postal_code' => '20123',
        'is_headquarters' => true,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function mbSwissBranch(array $overrides = []): array
{
    return array_merge([
        'branch_code' => 'ti-lug',
        'name' => 'Succursale di Lugano',
        'branch_type' => 'RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA',
        'canton_code' => 'ti',
        'default_language' => 'it',
        'bur_ree_establishment_id' => 'CH-12345678',
        'zefix_branch_uid' => 'CHE-123.456.789',
        'qr_iban' => 'CH44 3199 9123 0008 8901 2',
        'address_street' => 'Via Nassa 1',
        'address_city' => 'Lugano',
        'address_postal_code' => '6900',
    ], $overrides);
}

describe('an Italian company', function (): void {
    beforeEach(fn () => mbSetUp($this));

    test('a local unit is registered with its REA data, the code is upper-cased and the country defaults to Italy', function (): void {
        $this->postJson(MB_API.'/branches', mbItalianBranch())->assertCreated()
            ->assertJsonPath('data.branch_code', 'IT-MIL')
            ->assertJsonPath('data.rea_office_province', 'MI')
            ->assertJsonPath('data.address_country', 'IT')
            ->assertJsonPath('data.is_headquarters', true);
    });

    test('the REA data of a registered local unit is checked by the Italian strategy', function (): void {
        $this->postJson(MB_API.'/branches', mbItalianBranch(['rea_office_province' => 'ZZ', 'rea_local_unit_number' => 'A-1']))->assertStatus(422)
            ->assertJsonValidationErrors(['rea_office_province', 'rea_local_unit_number']);

        $this->postJson(MB_API.'/branches', mbItalianBranch(['rea_office_province' => null, 'rea_local_unit_number' => null]))->assertStatus(422)
            ->assertJsonValidationErrors(['rea_office_province', 'rea_local_unit_number']);

        // The message is the text of the seeded dictionary, in the language of the user.
        $message = $this->postJson(MB_API.'/branches', mbItalianBranch(['rea_office_province' => 'ZZ']))->json('errors.rea_office_province.0');

        expect($message)->not->toBe('BRANCH.ERR.rea_province_invalid')->and($message)->toContain('REA');
    });

    test('the Swiss registry fields are not asked of an Italian company but a separate VAT activity can be linked', function (): void {
        $activity = mbActivity($this->tenant, 'ATT-A');

        $this->postJson(MB_API.'/branches', mbItalianBranch(['separate_vat_activity_art36_id' => (string) $activity->id]))->assertCreated()
            ->assertJsonPath('data.separate_vat_activity_art36_id', (string) $activity->id)
            ->assertJsonPath('data.separate_vat_activity_code', 'ATT-A');
    });

    test('only one branch is the head office and the code is unique in the company', function (): void {
        $first = $this->postJson(MB_API.'/branches', mbItalianBranch())->assertCreated()->json('data.id');
        $second = $this->postJson(MB_API.'/branches', mbItalianBranch(['branch_code' => 'IT-ROM', 'rea_office_province' => 'RM', 'is_headquarters' => true]))->assertCreated()->json('data.id');

        expect(CompanyBranchLocation::query()->findOrFail($first)->is_headquarters)->toBeFalse()
            ->and(CompanyBranchLocation::query()->findOrFail($second)->is_headquarters)->toBeTrue();

        $this->postJson(MB_API.'/branches', mbItalianBranch(['branch_code' => 'IT-MIL']))->assertStatus(422)->assertJsonValidationErrors('branch_code');
    });

    test('the letterhead of a branch has its header, its REA footer and its language', function (): void {
        $id = $this->postJson(MB_API.'/branches', mbItalianBranch())->assertCreated()->json('data.id');

        $this->getJson(MB_API.'/branches/'.$id.'/letterhead')->assertOk()
            ->assertJsonPath('data.language', 'it')
            ->assertJsonPath('data.footer_html', 'REA MI-123456')
            ->assertJsonPath('data.registry.rea', 'MI-123456');

        $this->putJson(MB_API.'/branches/'.$id, ['letterhead_header_html' => '<h1>Intestazione</h1>', 'letterhead_footer_html' => 'Piè'])->assertOk();
        $this->getJson(MB_API.'/branches/'.$id.'/letterhead')->assertOk()->assertJsonPath('data.header_html', '<h1>Intestazione</h1>')->assertJsonPath('data.footer_html', 'Piè');
    });

    test('a branch that issued a number cannot be deleted, an unused one can', function (): void {
        $used = mbBranch($this->tenant, 'USED', ['rea_office_province' => 'MI', 'rea_local_unit_number' => '1']);
        mbSequence($this->tenant, $used, ['current_last_number' => 3, 'last_issued_document_date' => '2026-02-01']);
        $unused = mbBranch($this->tenant, 'FREE', ['rea_office_province' => 'MI', 'rea_local_unit_number' => '2']);
        mbSequence($this->tenant, $unused);

        $this->deleteJson(MB_API.'/branches/'.$used->id)->assertStatus(409)->assertJsonPath('code', 'branch_has_documents');
        $this->deleteJson(MB_API.'/branches/'.$unused->id)->assertOk();
        $this->getJson(MB_API.'/branches/'.$unused->id)->assertNotFound();
    });

    test('a sequence needs its own SDI series and a pattern with supported placeholders', function (): void {
        $milan = mbBranch($this->tenant, 'MI', ['rea_office_province' => 'MI', 'rea_local_unit_number' => '1']);
        $rome = mbBranch($this->tenant, 'RM', ['rea_office_province' => 'RM', 'rea_local_unit_number' => '2']);
        $payload = ['branch_id' => (string) $milan->id, 'document_type' => 'SalesInvoice', 'fiscal_year' => 2026, 'prefix_pattern' => '{{Year}}/{{BranchCode}}/', 'sdi_series_code' => 'mi'];

        $this->postJson(MB_API.'/sequences', $payload)->assertCreated()
            ->assertJsonPath('data.sdi_series_code', 'MI')
            ->assertJsonPath('data.padding_length', 4)
            ->assertJsonPath('data.strict_chronological_lock', true)
            ->assertJsonPath('data.next_formatted_number', '2026/MI/0001');

        // The same series in another branch, for the same type and year, is a duplicate.
        $this->postJson(MB_API.'/sequences', array_merge($payload, ['branch_id' => (string) $rome->id]))->assertStatus(422)->assertJsonValidationErrors('sdi_series_code');
        $this->postJson(MB_API.'/sequences', array_merge($payload, ['branch_id' => (string) $rome->id, 'sdi_series_code' => 'RM']))->assertCreated();
        $this->postJson(MB_API.'/sequences', array_merge($payload, ['sdi_series_code' => 'MI2']))->assertStatus(422)->assertJsonValidationErrors('prefix_pattern');
        $this->postJson(MB_API.'/sequences', array_merge($payload, ['document_type' => 'CreditNote', 'prefix_pattern' => '{{Year}}/{{Foo}}/', 'sdi_series_code' => 'NC']))->assertStatus(422)->assertJsonValidationErrors('prefix_pattern');
        $this->postJson(MB_API.'/sequences', array_merge($payload, ['document_type' => 'CreditNote', 'prefix_pattern' => '{{ActivityCode}}/', 'sdi_series_code' => 'NC']))->assertStatus(422)->assertJsonValidationErrors('prefix_pattern');

        // A delivery note has no SDI series.
        $this->postJson(MB_API.'/sequences', array_merge($payload, ['document_type' => 'DeliveryNote_DDT', 'sdi_series_code' => null]))->assertCreated();
    });

    test('the preview renders the next numbers of a pattern without saving anything', function (): void {
        $milan = mbBranch($this->tenant, 'MI');

        $this->postJson(MB_API.'/sequences/preview', ['branch_id' => (string) $milan->id, 'fiscal_year' => 2026, 'prefix_pattern' => '{{Year}}/{{BranchCode}}/', 'padding_length' => 5, 'current_last_number' => 53])->assertOk()
            ->assertJsonPath('data.next_number', 54)
            ->assertJsonPath('data.next_formatted', '2026/MI/00054')
            ->assertJsonPath('data.examples', ['2026/MI/00054', '2026/MI/00055', '2026/MI/00056']);

        expect(SectionalDocumentSequence::query()->count())->toBe(0);
    });

    test('a sequence that issued numbers keeps its identity and cannot be deleted', function (): void {
        $milan = mbBranch($this->tenant, 'MI', ['rea_office_province' => 'MI', 'rea_local_unit_number' => '1']);
        $sequence = mbSequence($this->tenant, $milan, ['current_last_number' => 5, 'last_issued_document_date' => '2026-02-01']);

        $this->putJson(MB_API.'/sequences/'.$sequence->id, ['prefix_pattern' => '{{Year}}/X/'])->assertStatus(409)->assertJsonPath('code', 'sequence_in_use');
        $this->putJson(MB_API.'/sequences/'.$sequence->id, ['strict_chronological_lock' => false, 'padding_length' => 6])->assertOk()
            ->assertJsonPath('data.strict_chronological_lock', false)
            ->assertJsonPath('data.last_formatted_number', '2026/MI/000005');
        $this->deleteJson(MB_API.'/sequences/'.$sequence->id)->assertStatus(409)->assertJsonPath('code', 'sequence_in_use');
    });

    test('a user without the write access of the module reads but cannot change the branches', function (): void {
        $member = mbUser($this->tenant, 'sales');
        mbActAs($this, $member);

        $this->getJson(MB_API.'/branches')->assertOk();
        $this->postJson(MB_API.'/branches', mbItalianBranch())->assertForbidden();
    });
});

describe('a Swiss company', function (): void {
    beforeEach(fn () => mbSetUp($this, 'admin', 'CH'));

    test('a ZEFIX branch is registered with its BUR / REE number, canton, language and QR-IBAN', function (): void {
        $this->postJson(MB_API.'/branches', mbSwissBranch())->assertCreated()
            ->assertJsonPath('data.branch_code', 'TI-LUG')
            ->assertJsonPath('data.canton_code', 'TI')
            ->assertJsonPath('data.qr_iban', 'CH4431999123000889012')
            ->assertJsonPath('data.address_country', 'CH');
    });

    test('the Swiss rules reject a wrong QR-IBAN, a language that is not cantonal and a missing UID', function (): void {
        $this->postJson(MB_API.'/branches', mbSwissBranch(['qr_iban' => 'CH9300762011623852957']))->assertStatus(422)->assertJsonValidationErrors('qr_iban');
        $this->postJson(MB_API.'/branches', mbSwissBranch(['canton_code' => 'ZH', 'default_language' => 'it']))->assertStatus(422)->assertJsonValidationErrors('default_language');
        $this->postJson(MB_API.'/branches', mbSwissBranch(['zefix_branch_uid' => null]))->assertStatus(422)->assertJsonValidationErrors('zefix_branch_uid');
        $this->postJson(MB_API.'/branches', mbSwissBranch(['bur_ree_establishment_id' => '12']))->assertStatus(422)->assertJsonValidationErrors('bur_ree_establishment_id');
    });

    test('the letterhead resolves the cantonal language, the registry data and the QR-IBAN of the branch', function (): void {
        $id = $this->postJson(MB_API.'/branches', mbSwissBranch())->assertCreated()->json('data.id');

        $this->getJson(MB_API.'/branches/'.$id.'/letterhead')->assertOk()
            ->assertJsonPath('data.language', 'it')
            ->assertJsonPath('data.qr_iban', 'CH4431999123000889012')
            ->assertJsonPath('data.registry.zefix_uid', 'CHE-123.456.789')
            ->assertJsonPath('data.registry.canton', 'TI');
    });

    test('a branch of a Swiss company cannot be tied to an Art. 36 activity and its sequences have no SDI series', function (): void {
        $this->postJson(MB_API.'/branches', mbSwissBranch(['separate_vat_activity_art36_id' => (string) Str::uuid()]))->assertStatus(422);

        $branch = mbBranch($this->tenant, 'TI-LUG', ['canton_code' => 'TI', 'address_country' => 'CH']);

        $this->postJson(MB_API.'/sequences', ['branch_id' => (string) $branch->id, 'document_type' => 'SalesInvoice', 'fiscal_year' => 2026, 'prefix_pattern' => '{{Year}}/{{BranchCode}}/'])->assertCreated()
            ->assertJsonPath('data.next_formatted_number', '2026/TI-LUG/0001');

        $this->postJson(MB_API.'/sequences', ['branch_id' => (string) $branch->id, 'document_type' => 'InternalTransferInvoice_Art36', 'fiscal_year' => 2026, 'prefix_pattern' => 'T/'])->assertStatus(422)->assertJsonValidationErrors('document_type');
    });
});
