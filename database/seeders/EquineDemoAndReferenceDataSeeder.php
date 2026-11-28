<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\EquineVertical\Models\CoOwnershipShare;
use Modules\EquineVertical\Models\CryoStraw;
use Modules\EquineVertical\Models\MedicationLot;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\StableBox;

/**
 * Demo data of the equine vertical (Mod 377), for every existing company that has no equine dossier yet: stable boxes and a paddock, realistic horses
 * (a DPA mare in a 50 / 30 / 20 syndicate, a NON-DPA stallion in Switzerland, a DPA gelding), their co-owners, medication lots of the clinic and the
 * van and a cryo tank batch. The dictionary and the substance catalogue come from EquineVerticalDictionarySeeder. Idempotent. Not part of TestingSeeder.
 */
final class EquineDemoAndReferenceDataSeeder extends Seeder
{
    public function run(): void
    {
        $this->call(EquineVerticalDictionarySeeder::class);

        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, fn () => $this->seedTenant($tenant));
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        if (PatientDossier::query()->exists()) {
            return;
        }

        $tenantId = (string) $tenant->id;
        $boxes = [];

        foreach ([['A1', 'MAIN_BARN'], ['A2', 'MAIN_BARN'], ['A3', 'MAIN_BARN'], ['ISO1', 'ISOLATION'], ['FOAL1', 'FOALING_BOX'], ['PAD1', 'PADDOCK']] as [$code, $zone]) {
            $boxes[$code] = StableBox::query()->create(['tenant_id' => $tenantId, 'box_code' => $code, 'zone' => $zone, 'status' => 'AVAILABLE']);
        }

        $owners = [];

        foreach (['Scuderia Aurora Srl', 'Marco Bianchi', 'Allevamento del Lago SA'] as $name) {
            $owners[] = Contact::query()->create(['tenant_id' => $tenantId, 'type' => 'customer', 'company_name' => $name, 'country' => str_contains($name, 'SA') ? 'CH' : 'IT']);
        }

        $mare = $this->horse($tenantId, [
            'name' => 'Stella di Monte', 'sex' => 'MARE', 'breed' => 'Selle Italien', 'coat_color' => 'Baio', 'jurisdiction' => 'IT', 'ueln_code' => '380A00123456789',
            'microchip_code' => '380260000123456', 'passport_number' => 'IT-FISE-0001', 'passport_authority' => 'FISE', 'food_chain_status' => 'DPA',
            'last_fei_flu_vaccination_date' => now()->subMonths(5)->toDateString(), 'next_fei_flu_due_date' => now()->addMonth()->addDays(7)->toDateString(),
            'next_farrier_due_date' => now()->addWeeks(2)->toDateString(), 'owner_customer_id' => (string) $owners[0]->id, 'stall_box_id' => (string) $boxes['A1']->id,
            'fei_silhouette_markings' => ['coat_color' => 'Baio', 'whorls' => [['x' => 52.0, 'y' => 18.0, 'note' => '']], 'socks' => [['limb' => 'LH', 'x' => 22.0, 'y' => 82.0, 'note' => '']], 'scars' => [], 'lameness' => ['LF' => 0, 'RF' => 0, 'LH' => 0, 'RH' => 0]],
            'feeding_plan' => ['hay_kg' => 8, 'oats_kg' => 2, 'electrolytes' => '30 g', 'supplements' => [], 'schedule' => ['morning' => [['feed' => 'hay', 'quantity' => '4 kg']], 'noon' => [['feed' => 'oats', 'quantity' => '1 kg']], 'evening' => [['feed' => 'hay', 'quantity' => '4 kg']]]],
        ]);
        $stallion = $this->horse($tenantId, [
            'name' => 'Nero del Lago', 'sex' => 'STALLION', 'breed' => 'Swiss Warmblood', 'coat_color' => 'Morello', 'jurisdiction' => 'CH', 'ueln_code' => '756B00987654321',
            'microchip_code' => '756098000987654', 'passport_number' => 'CH-SWE-0007', 'passport_authority' => 'SWISS_EQUESTRIAN', 'food_chain_status' => 'NON_DPA',
            'food_chain_locked_at' => now(), 'owner_customer_id' => (string) $owners[2]->id, 'stall_box_id' => (string) $boxes['A2']->id,
        ]);
        $gelding = $this->horse($tenantId, [
            'name' => 'Bianco Alpino', 'sex' => 'GELDING', 'breed' => 'Haflinger', 'coat_color' => 'Sauro', 'jurisdiction' => 'IT', 'ueln_code' => '380C00555666777',
            'microchip_code' => '380260000555666', 'passport_number' => 'IT-FISE-0002', 'passport_authority' => 'FISE', 'food_chain_status' => 'DPA', 'owner_customer_id' => (string) $owners[1]->id,
            'stall_box_id' => (string) $boxes['A3']->id,
        ]);

        foreach ([[$owners[0], 50, true], [$owners[1], 30, false], [$owners[2], 20, false]] as [$owner, $percent, $manager]) {
            CoOwnershipShare::query()->create([
                'tenant_id' => $tenantId, 'equine_patient_dossier_id' => (string) $mare->id, 'owner_customer_id' => (string) $owner->id,
                'ownership_percentage' => number_format($percent, 4, '.', ''), 'is_syndicate_manager' => $manager, 'valid_from' => now()->subYear()->toDateString(),
            ]);
        }

        foreach ([[$stallion, $owners[2]], [$gelding, $owners[1]]] as [$horse, $owner]) {
            CoOwnershipShare::query()->create([
                'tenant_id' => $tenantId, 'equine_patient_dossier_id' => (string) $horse->id, 'owner_customer_id' => (string) $owner->id,
                'ownership_percentage' => '100.0000', 'is_syndicate_manager' => true, 'valid_from' => now()->subYear()->toDateString(),
            ]);
        }

        foreach ([
            ['CLINIC', 'Farmacia della clinica', 'Finadyne 50 mg/ml', 'flunixin_meglumine', 'FLU-2027-01', 100, 0.45],
            ['CLINIC', 'Farmacia della clinica', 'Kenalog-10', 'triamcinolone_acetonide', 'TRI-2027-02', 50, 3.2],
            ['VAN', 'Furgone ambulatoriale 1', 'Domosedan 10 mg/ml', 'detomidine', 'DET-2027-03', 20, 2.1],
        ] as [$location, $label, $product, $substance, $lot, $ml, $cost]) {
            MedicationLot::query()->create([
                'tenant_id' => $tenantId, 'location_type' => $location, 'location_label' => $label, 'product_name' => $product, 'substance_code' => $substance, 'lot_code' => $lot,
                'expires_on' => now()->addYear()->toDateString(), 'ml_total' => $ml, 'ml_remaining' => $ml, 'unit_cost_per_ml' => $cost,
            ]);
        }

        CryoStraw::query()->create([
            'tenant_id' => $tenantId, 'tank_code' => 'T1', 'canister_number' => '1', 'goblet_color_code' => 'BLUE', 'stallion_name' => 'Nero del Lago',
            'stallion_ueln' => '756B00987654321', 'batch_code' => 'B27-01', 'straws_available' => 20, 'straws_reserved' => 2,
        ]);
    }

    /**
     * @param  array<string, mixed>  $attributes
     */
    private function horse(string $tenantId, array $attributes): PatientDossier
    {
        $dossier = PatientDossier::query()->create(['tenant_id' => $tenantId, 'passport_endorsements' => []] + $attributes);

        if (! empty($attributes['stall_box_id'])) {
            StableBox::query()->whereKey($attributes['stall_box_id'])->update(['status' => 'OCCUPIED']);
        }

        return $dossier;
    }
}
