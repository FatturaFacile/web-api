<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\WorkshopTireShop\Application\Commands\CheckInTireSetToHotelCommand;
use Modules\WorkshopTireShop\Application\Commands\CreateOrUpdateWorkshopWorkOrderCommand;
use Modules\WorkshopTireShop\Application\Handlers\CheckInTireSetToHotelHandler;
use Modules\WorkshopTireShop\Application\Handlers\CreateOrUpdateWorkshopWorkOrderHandler;
use Modules\WorkshopTireShop\Application\Services\ProvisioningService;
use Modules\WorkshopTireShop\Application\Services\ServiceHistoryService;
use Modules\WorkshopTireShop\Application\Services\VehicleService;
use Modules\WorkshopTireShop\Models\BayProfile;
use Modules\WorkshopTireShop\Models\Vehicle;

/**
 * Demo data of the workshop and tire shop vertical (Mod 124), for every existing company that has no vehicle yet: the default bays and a sample tire rack,
 * a Swiss and an Italian customer with their vehicles (the demo registry plates TI 123456 and FZ 123 AB), a service book entry, two tire sets in the hotel
 * and a booked tire change. The dictionary and the reference tariffs come from WorkshopTireShopDictionarySeeder and WorkshopTireShopReferenceDataSeeder.
 * Idempotent. Not part of TestingSeeder.
 */
final class WorkshopTireShopDemoSeeder extends Seeder
{
    public function run(): void
    {
        $this->call([WorkshopTireShopDictionarySeeder::class, WorkshopTireShopReferenceDataSeeder::class]);

        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, fn () => $this->seedTenant($tenant));
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        if (Vehicle::query()->exists()) {
            return;
        }

        $tenantId = (string) $tenant->id;
        app(ProvisioningService::class)->provision();

        $swiss = Contact::query()->create(['tenant_id' => $tenantId, 'type' => 'customer', 'first_name' => 'Luca', 'last_name' => 'Bernasconi', 'country' => 'CH', 'email' => 'luca.bernasconi@example.com', 'phone' => '+41 79 123 45 67']);
        $italian = Contact::query()->create(['tenant_id' => $tenantId, 'type' => 'customer', 'company_name' => 'Rossi Trasporti Srl', 'country' => 'IT', 'email' => 'info@rossi-trasporti.example', 'phone' => '+39 333 1234567']);

        $vehicles = app(VehicleService::class);
        $golf = $vehicles->create([
            'customer_id' => (string) $swiss->id, 'license_plate' => 'TI 123456', 'vin_number' => 'WVWZZZCDZMW123456', 'swiss_type_approval_code' => '1AB234', 'country_code' => 'CH',
            'make' => 'Volkswagen', 'model' => 'Golf VIII', 'version' => '1.5 TSI Life', 'engine_code' => 'DACA', 'fuel_type' => 'petrol', 'kw_power' => 96,
            'first_registration_date' => '2021-03-12', 'current_mileage_km' => 48200, 'approved_tire_sizes' => ['205/55 R16 91V', '225/45 R17 94W'],
        ], null);
        $panda = $vehicles->create([
            'customer_id' => (string) $italian->id, 'license_plate' => 'FZ123AB', 'country_code' => 'IT', 'make' => 'Fiat', 'model' => 'Panda', 'version' => '1.0 Hybrid City Life',
            'fuel_type' => 'petrol_hybrid', 'kw_power' => 51, 'first_registration_date' => '2021-02-10', 'current_mileage_km' => 36100, 'approved_tire_sizes' => ['175/65 R14 82T', '185/55 R15 82H'],
        ], null);

        app(ServiceHistoryService::class)->add((string) $golf->id, [
            'entry_date' => now()->subMonths(6)->toDateString(), 'mileage_km' => 42000, 'entry_type' => 'service',
            'parts' => [['description' => 'Engine oil 5W-30 4.5 l', 'quantity' => 1], ['description' => 'Oil filter', 'quantity' => 1]],
            'batch_lots' => [['description' => 'Engine oil 5W-30', 'batch_lot' => 'L2026-0412']], 'technician_notes' => 'Annual service done.',
        ], null);

        $checkIn = app(CheckInTireSetToHotelHandler::class);
        $checkIn->handle(new CheckInTireSetToHotelCommand((string) $golf->id, 'winter', '205/55 R16 91H', 'Continental', 'WinterContact TS 870', '2223', ['fl' => 6.5, 'fr' => 6.4, 'rl' => 5.8, 'rr' => 3.9], true, 'alloy', 'Light curb marks on the rear left rim.', null, null, null, null, null, 'it'));
        $checkIn->handle(new CheckInTireSetToHotelCommand((string) $panda->id, 'summer', '175/65 R14 82T', 'Michelin', 'Energy Saver', '1021', ['fl' => 3.2, 'fr' => 3.1, 'rl' => 1.5, 'rr' => 1.6], false, 'none', null, null, null, null, null, null, 'it'));

        $bay = BayProfile::query()->where('bay_type', 'tire_change')->first();
        app(CreateOrUpdateWorkshopWorkOrderHandler::class)->handle(new CreateOrUpdateWorkshopWorkOrderCommand(null, [
            'vehicle_id' => (string) $golf->id, 'bay_id' => $bay?->bay_id, 'service_kind' => 'tire_change',
            'scheduled_start' => now()->addDays(3)->setTime(9, 0)->toDateTimeString(), 'scheduled_end' => now()->addDays(3)->setTime(9, 45)->toDateTimeString(),
            'intake_mileage_km' => 48200, 'fuel_level_percentage' => 50,
            'labor_lines' => [['labor_guide_code' => 'TC-4', 'description' => 'Mount and balance four wheels', 'hours' => 0.75, 'hourly_rate' => 140]],
        ]));
    }
}
