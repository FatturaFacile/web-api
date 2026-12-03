<?php

declare(strict_types=1);

use Database\Seeders\SurgeryClinicDemoDataSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Models\ClinicPayerConvention;
use Modules\OutpatientSurgeryClinic\Models\OperatingRoom;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

require_once __DIR__.'/SurgeryClinicSupport.php';

uses(RefreshDatabase::class);

test('the dictionary serves the texts of the vertical in the language of the request and the catalogues next to them', function (): void {
    scSetUp($this);

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $data = $this->withHeader('Accept-Language', $locale)->getJson('/api/v1/verticals/surgery-clinic/dictionary')->assertOk()->json('data');

        expect($data['locale'])->toBe($locale)
            ->and($data['texts'])->toHaveKey('SURGERY.V.PROCEDURE_STATUS.scheduled')->toHaveKey('SURGERY.CHECKLIST.sign_in.patient_identity_confirmed')->toHaveKey('SURGERY.ERR.sign_in_required')
            ->and($data['catalogs']['checklist_templates'])->toHaveKeys(['sign_in', 'time_out', 'sign_out'])
            ->and(collect($data['catalogs']['payer_conventions'])->pluck('code')->all())->toContain('LAMAL', 'LCA', 'FASI', 'UNISALUTE')
            ->and(collect($data['catalogs']['tariff_codes'])->pluck('system')->unique()->sort()->values()->all())->toBe(['it_nomenclature', 'swissdrg', 'tardoc', 'tarmed']);
    }

    expect(DB::table('translations')->where('group', 'SURGERY_CLINIC')->where('locale', 'de')->where('key', 'SURGERY.V.STAFF_ROLE.scrub_nurse')->value('value'))->toBe('Instrumentierende Pflegefachperson');
});

test('a company can override a text of the dictionary for its own clinic', function (): void {
    scSetUp($this);
    DB::table('translations')->insert(['tenant_id' => $this->tenant->id, 'locale' => 'en', 'group' => 'SURGERY_CLINIC', 'key' => 'SURGERY.V.STAFF_ROLE.scrub_nurse', 'value' => 'Theatre nurse', 'is_locked' => false, 'created_at' => now(), 'updated_at' => now()]);

    $texts = $this->withHeader('Accept-Language', 'en')->getJson('/api/v1/verticals/surgery-clinic/dictionary')->assertOk()->json('data.texts');

    expect($texts['SURGERY.V.STAFF_ROLE.scrub_nurse'])->toBe('Theatre nurse')->and($texts['SURGERY.V.STAFF_ROLE.surgeon'])->toBe('Lead surgeon');
});

test('master data is created, changed, filtered and deleted when no procedure uses it', function (): void {
    scSetUp($this);

    $room = scMaster($this, 'rooms', ['code' => 'OR9', 'name' => 'Hybrid room', 'room_type' => 'operating_room', 'capabilities' => ['c_arm', 'laparoscopy'], 'turnover_minutes' => 20, 'sanitization_minutes' => 30]);
    $this->putJson(SC_API.'/master/rooms/'.$room, ['sanitization_minutes' => 45, 'is_active' => false])->assertOk()->assertJsonPath('data.sanitization_minutes', 45)->assertJsonPath('data.is_active', false);

    $this->getJson(SC_API.'/master/rooms?room_type=operating_room')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(SC_API.'/master/rooms?room_type=recovery_bed')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(SC_API.'/master/rooms?is_active=0')->assertOk()->assertJsonCount(1, 'data');

    $this->postJson(SC_API.'/master/rooms', ['code' => 'OR9', 'name' => 'Duplicate', 'room_type' => 'operating_room'])->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->getJson(SC_API.'/master/unknown')->assertNotFound();

    $this->deleteJson(SC_API.'/master/rooms/'.$room)->assertOk();
    expect(OperatingRoom::query()->count())->toBe(0);
});

test('a room, a doctor or a kit used by a procedure cannot be deleted', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    scProcedure($this, $clinic);

    foreach ([['rooms', 'or1'], ['staff', 'surgeon'], ['kits', 'kit']] as [$entity, $key]) {
        $this->deleteJson(SC_API.'/master/'.$entity.'/'.$clinic[$key])->assertUnprocessable()->assertJsonPath('code', 'master_in_use');
    }

    $this->deleteJson(SC_API.'/master/rooms/'.$clinic['or2'])->assertOk();
});

test('the global payer conventions are read only and a company adds its own', function (): void {
    scSetUp($this);
    $global = ClinicPayerConvention::query()->where('code', 'LAMAL')->firstOrFail();

    $this->putJson(SC_API.'/master/payer-conventions/'.$global->id, ['coverage_percent' => 50])->assertForbidden();
    $this->deleteJson(SC_API.'/master/payer-conventions/'.$global->id)->assertForbidden();

    $own = scMaster($this, 'payer-conventions', ['code' => 'MYFUND', 'name' => 'My fund', 'payer_type' => 'fasi', 'jurisdiction' => 'IT', 'coverage_percent' => 90, 'deductible_amount' => 100, 'copay_percent' => 5, 'ceiling_amount' => 20000]);
    $this->putJson(SC_API.'/master/payer-conventions/'.$own, ['coverage_percent' => 95])->assertOk()->assertJsonPath('data.coverage_percent', 95)->assertJsonPath('data.is_global', false);

    $codes = collect($this->getJson(SC_API.'/master/payer-conventions')->assertOk()->json('data'))->pluck('code')->all();
    expect($codes)->toContain('LAMAL', 'MYFUND');
});

test('implant stock lots are validated by their GTIN and fee rules cannot be written for the clinic role', function (): void {
    scSetUp($this);

    $this->postJson(SC_API.'/master/stock-lots', ['gtin' => '123', 'lot_number' => 'L1', 'device_name' => 'Mesh', 'manufacturer' => 'M'])->assertUnprocessable()->assertJsonValidationErrors(['gtin']);
    scMaster($this, 'stock-lots', ['gtin' => '07612345000121', 'lot_number' => 'L1', 'device_name' => 'Mesh', 'manufacturer' => 'M', 'quantity_on_hand' => 5, 'is_consignment' => true]);

    $this->postJson(SC_API.'/master/fee-rules', ['role' => 'clinic', 'rule_type' => 'percentage', 'rule_value' => 10])->assertUnprocessable()->assertJsonValidationErrors(['role']);
});

test('the demo seeder gives every company rooms, a team, kits, fee rules, implant stock and one booked procedure, and runs twice without duplicates', function (): void {
    scSetUp($this);

    (new SurgeryClinicDemoDataSeeder)->run();
    (new SurgeryClinicDemoDataSeeder)->run();

    expect(OperatingRoom::query()->count())->toBe(4)
        ->and(SurgicalProcedure::query()->count())->toBe(1);

    $this->getJson(SC_API.'/master/staff')->assertOk()->assertJsonCount(4, 'data');
    $this->getJson(SC_API.'/master/fee-rules')->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(SC_API.'/master/stock-lots')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(SC_API.'/procedures')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.status', 'scheduled');
});
