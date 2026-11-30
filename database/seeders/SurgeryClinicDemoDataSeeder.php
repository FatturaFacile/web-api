<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\OutpatientSurgeryClinic\Application\Commands\ScheduleProcedureCommand;
use Modules\OutpatientSurgeryClinic\Application\Handlers\ScheduleProcedureHandler;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRole;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRuleType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\RoomType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\StaffRole;
use Modules\OutpatientSurgeryClinic\Models\ClinicStaffMember;
use Modules\OutpatientSurgeryClinic\Models\FeeSplitRule;
use Modules\OutpatientSurgeryClinic\Models\ImplantStockLot;
use Modules\OutpatientSurgeryClinic\Models\OperatingRoom;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Demo data of the outpatient surgery clinic vertical (Mod 309), for every existing company that has no operating room yet: two operating rooms and two
 * recovery beds, a team (surgeon, assistant, anaesthesiologist, scrub nurse), sterile kits, the fee split rules, implant stock (own and consignment, valid
 * GTIN check digits) and one booked day-surgery procedure for tomorrow. The reference data comes from SurgeryClinicReferenceDataSeeder. Idempotent. Not
 * part of TestingSeeder.
 */
final class SurgeryClinicDemoDataSeeder extends Seeder
{
    public function run(): void
    {
        $this->call(SurgeryClinicVerticalDictionarySeeder::class);
        $this->call(SurgeryClinicReferenceDataSeeder::class);

        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, fn () => $this->seedTenant($tenant));
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        if (OperatingRoom::query()->exists()) {
            return;
        }

        $tenantId = (string) $tenant->id;
        $country = $tenant->country === 'IT' ? 'IT' : 'CH';

        $rooms = [];

        foreach ([['OR1', 'Operating room 1', RoomType::OPERATING_ROOM, 15, 20], ['OR2', 'Operating room 2', RoomType::OPERATING_ROOM, 15, 20], ['REC1', 'Recovery bed 1', RoomType::RECOVERY_BED, 0, 10], ['REC2', 'Recovery bed 2', RoomType::RECOVERY_BED, 0, 10]] as [$code, $name, $type, $turnover, $sanitization]) {
            $rooms[$code] = OperatingRoom::query()->create([
                'tenant_id' => $tenantId, 'code' => $code, 'name' => $name, 'room_type' => $type->value,
                'capabilities' => $type === RoomType::OPERATING_ROOM ? ['laparoscopy', 'c_arm'] : ['monitoring'],
                'turnover_minutes' => $turnover, 'sanitization_minutes' => $sanitization, 'is_active' => true,
            ]);
        }

        $staff = [];

        foreach ([['surgeon', 'Dr. Anna Keller', StaffRole::SURGEON], ['assistant', 'Dr. Luca Moretti', StaffRole::ASSISTANT_SURGEON], ['anesthesiologist', 'Dr. Sara Brunner', StaffRole::ANESTHESIOLOGIST], ['scrub', 'Giulia Conti', StaffRole::SCRUB_NURSE]] as [$key, $name, $role]) {
            $staff[$key] = ClinicStaffMember::query()->create(['tenant_id' => $tenantId, 'name' => $name, 'role' => $role->value, 'is_active' => true]);
        }

        $kit = SterileInstrumentKit::query()->create([
            'tenant_id' => $tenantId, 'code' => 'KIT-LAP-01', 'name' => 'Laparoscopy set', 'instrument_count' => 28,
            'status' => KitStatus::STERILE->value, 'last_sterilized_at' => now()->subDay(), 'sterile_until' => now()->addDays(180),
        ]);
        SterileInstrumentKit::query()->create([
            'tenant_id' => $tenantId, 'code' => 'KIT-GEN-02', 'name' => 'General surgery set', 'instrument_count' => 36,
            'status' => KitStatus::STERILE->value, 'last_sterilized_at' => now()->subDay(), 'sterile_until' => now()->addDays(180),
        ]);

        foreach ([[FeeRole::LEAD_SURGEON, 60.0], [FeeRole::ASSISTANT_SURGEON, 15.0], [FeeRole::ANESTHESIOLOGIST, 15.0]] as [$role, $percent]) {
            FeeSplitRule::query()->create([
                'tenant_id' => $tenantId, 'role' => $role->value, 'rule_type' => FeeRuleType::PERCENTAGE->value, 'rule_value' => $percent,
                'deduct_room_rental' => true, 'deduct_materials' => true, 'is_active' => true,
            ]);
        }

        ImplantStockLot::query()->create([
            'tenant_id' => $tenantId, 'gtin' => '07612345000121', 'lot_number' => 'LOT2026A', 'expiry_date' => now()->addYears(3)->toDateString(),
            'device_name' => 'Hernia mesh 15x10 cm', 'manufacturer' => 'MedSurg AG', 'supplier' => 'MedSurg AG', 'is_consignment' => false, 'quantity_on_hand' => 10, 'unit_cost' => 180,
        ]);
        ImplantStockLot::query()->create([
            'tenant_id' => $tenantId, 'gtin' => '07612345000299', 'lot_number' => 'CONS-77', 'serial_number' => 'SN0001', 'expiry_date' => now()->addYears(5)->toDateString(),
            'device_name' => 'Intraocular lens +21.0 D', 'manufacturer' => 'OptiLens SA', 'supplier' => 'OptiLens SA', 'is_consignment' => true, 'quantity_on_hand' => 1, 'unit_cost' => 420,
        ]);

        if (SurgicalProcedure::query()->exists()) {
            return;
        }

        app(ScheduleProcedureHandler::class)->handle(new ScheduleProcedureCommand([
            'patient_name' => 'Demo Patient', 'jurisdiction' => $country, 'care_setting' => 'ambulatory',
            'tariff_system' => $country === 'IT' ? 'it_nomenclature' : 'tarmed', 'tariff_code' => $country === 'IT' ? '53.00' : '39.0300',
            'procedure_name' => 'Inguinal hernia repair', 'room_rental_amount' => 250, 'materials_amount' => 180,
            'operating_room_id' => (string) $rooms['OR1']->id, 'recovery_room_id' => (string) $rooms['REC1']->id,
            'lead_surgeon_id' => (string) $staff['surgeon']->id, 'assistant_surgeon_id' => (string) $staff['assistant']->id,
            'anesthesiologist_id' => (string) $staff['anesthesiologist']->id, 'scrub_nurse_id' => (string) $staff['scrub']->id,
            'sterile_instrument_kit_id' => (string) $kit->id,
            'surgery_start_at' => now()->addDay()->setTime(9, 0)->toIso8601String(), 'duration_minutes' => 75, 'recovery_minutes' => 90,
        ], null));
    }
}
