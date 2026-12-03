<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Illuminate\Support\Carbon;
use Modules\PrivateSecurityVigilance\Domain\Services\AlarmSlaCalculator;
use Modules\PrivateSecurityVigilance\Models\AlarmIntervention;
use Modules\PrivateSecurityVigilance\Models\FirearmLicense;
use Modules\PrivateSecurityVigilance\Models\GuardShiftSchedule;
use Modules\PrivateSecurityVigilance\Models\PatrolTour;
use Modules\PrivateSecurityVigilance\Models\PatrolTourCheckpoint;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;
use Modules\PrivateSecurityVigilance\Models\Site;
use Modules\PrivateSecurityVigilance\Models\VigilanceContract;

/**
 * Demo data of the private security vertical (Mod 282), for every existing company that has no guard yet: an Italian and a Swiss protected site, a roster of
 * guards that shows every compliance case (all documents valid, an expired firearm carry licence that blocks the armed assignment, a shooting range
 * qualification that expires within two weeks, an unarmed Swiss guard and a control room operator), a night patrol tour with four NFC checkpoints, an active
 * monthly vigilance contract with a free allowance of two callouts, a planned shift and the closed alarm interventions of the previous month (one of them a
 * user false alarm and one an SLA breach) that the billing wizard turns into extra callouts. Idempotent. Not part of TestingSeeder.
 * The texts of the screens come from FrontendTranslationSeeder.
 */
final class PrivateSecurityVigilanceDemoDataSeeder extends Seeder
{
    public function run(): void
    {
        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, fn () => $this->seedTenant($tenant));
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        if (SecurityGuard::query()->exists()) {
            return;
        }

        $tenantId = (string) $tenant->id;
        $today = Carbon::today();

        $customerIt = Contact::query()->create(['tenant_id' => $tenantId, 'type' => 'customer', 'company_name' => 'Logistica Nord Srl', 'country' => 'IT']);
        $customerCh = Contact::query()->create(['tenant_id' => $tenantId, 'type' => 'customer', 'company_name' => 'Gioielleria Ceresio SA', 'country' => 'CH']);

        $siteIt = Site::query()->create([
            'tenant_id' => $tenantId, 'customer_id' => (string) $customerIt->id, 'site_code' => 'LN-01', 'name' => 'Magazzino Logistica Nord', 'address' => 'Via dell\'Industria 12',
            'city' => 'Verona', 'postal_code' => '37135', 'country' => 'IT', 'latitude' => 45.4045, 'longitude' => 10.9981, 'access_instructions' => 'Cancello B, codice in centrale.',
        ]);
        Site::query()->create([
            'tenant_id' => $tenantId, 'customer_id' => (string) $customerCh->id, 'site_code' => 'GC-01', 'name' => 'Gioielleria Ceresio', 'address' => 'Via Nassa 5',
            'city' => 'Lugano', 'postal_code' => '6900', 'country' => 'CH', 'latitude' => 46.0037, 'longitude' => 8.9511,
        ]);

        $rossi = $this->guard($tenantId, 'GPG-001', 'Marco Rossi', 'armed_gpg', 'IT_DM_269_2010', ['weapon_serial' => 'BR123456', 'weapon_caliber' => '9x21']);
        $bianchi = $this->guard($tenantId, 'GPG-002', 'Luca Bianchi', 'armed_gpg', 'IT_DM_269_2010', ['weapon_serial' => 'BR654321', 'weapon_caliber' => '9x21']);
        $verdi = $this->guard($tenantId, 'GPG-003', 'Paolo Verdi', 'armed_gpg', 'IT_DM_269_2010', ['weapon_serial' => 'BR777888', 'weapon_caliber' => '.38']);
        $keller = $this->guard($tenantId, 'CH-010', 'Anna Keller', 'unarmed_security', 'CH_VSSU_CCL');
        $this->guard($tenantId, 'COR-001', 'Sara Conti', 'control_room_operator', 'IT_DM_269_2010');

        // Marco Rossi: everything valid.
        $this->licenses($tenantId, $rossi, ['prefectural_decree' => 730, 'firearm_carry_license' => 365, 'medical_fitness_certificate' => 240, 'shooting_range_qualification' => 120]);
        // Luca Bianchi: the firearm carry licence expired ten days ago, so every armed assignment is blocked.
        $this->licenses($tenantId, $bianchi, ['prefectural_decree' => 500, 'firearm_carry_license' => -10, 'medical_fitness_certificate' => 200, 'shooting_range_qualification' => 90]);
        // Paolo Verdi: the shooting range qualification expires within two weeks (proactive alert).
        $this->licenses($tenantId, $verdi, ['prefectural_decree' => 600, 'firearm_carry_license' => 300, 'medical_fitness_certificate' => 150, 'shooting_range_qualification' => 12]);
        // Anna Keller: unarmed, Swiss profile.
        $this->licenses($tenantId, $keller, ['medical_fitness_certificate' => 180, 'vssu_training_certificate' => 400]);

        $tour = PatrolTour::query()->create([
            'tenant_id' => $tenantId, 'site_id' => (string) $siteIt->id, 'tour_code' => 'RN-NORD', 'name' => 'Ronda notturna Magazzino Nord',
            'route_description' => 'Ingresso, banchine di carico, deposito merci pericolose, recinzione est.', 'scheduled_start_time' => '22:00',
            'expected_duration_minutes' => 45, 'recurrence' => 'daily', 'tolerance_minutes' => 10,
        ]);

        foreach ([
            [1, 'Ingresso carraio', 'NFC-LN-0001', 45.40450, 10.99810, 0],
            [2, 'Banchine di carico', 'NFC-LN-0002', 45.40470, 10.99850, 10],
            [3, 'Deposito merci pericolose', 'NFC-LN-0003', 45.40490, 10.99890, 20],
            [4, 'Recinzione est', 'NFC-LN-0004', 45.40430, 10.99930, 35],
        ] as [$order, $name, $uid, $latitude, $longitude, $offset]) {
            PatrolTourCheckpoint::query()->create([
                'tenant_id' => $tenantId, 'patrol_tour_id' => (string) $tour->id, 'sequence_order' => $order, 'checkpoint_name' => $name, 'nfc_tag_uid' => $uid,
                'latitude' => $latitude, 'longitude' => $longitude, 'geofence_radius_meters' => 30, 'expected_offset_minutes' => $offset, 'mandatory_photo' => $order === 3,
            ]);
        }

        $contract = VigilanceContract::query()->create([
            'tenant_id' => $tenantId, 'contract_code' => 'VIG-2027-001', 'customer_id' => (string) $customerIt->id, 'site_id' => (string) $siteIt->id,
            'service_category' => 'hybrid_package', 'start_date' => $today->copy()->subMonths(6)->startOfMonth()->toDateString(), 'billing_cycle' => 'monthly',
            'recurring_fee_amount' => 480, 'currency' => 'EUR', 'vat_rate' => 22, 'included_free_callouts_per_period' => 2, 'extra_callout_unit_price' => 45,
            'false_alarm_surcharge_amount' => 20, 'sla_target_minutes' => 15, 'status' => 'active',
        ]);

        GuardShiftSchedule::query()->create([
            'tenant_id' => $tenantId, 'customer_id' => (string) $customerIt->id, 'site_id' => (string) $siteIt->id, 'security_guard_id' => (string) $rossi->id,
            'patrol_tour_id' => (string) $tour->id, 'service_type' => 'mobile_patrol', 'scheduled_start_at' => $today->copy()->addDay()->setTime(20, 0),
            'scheduled_end_at' => $today->copy()->addDays(2)->setTime(4, 0), 'requires_armed_guard' => true, 'shift_status' => 'planned', 'vehicle_code' => 'AUTO-07',
        ]);

        // The closed interventions of the previous month: three (one user false alarm, one SLA breach) against a free allowance of two.
        $month = $today->copy()->subMonthNoOverflow()->startOfMonth();

        foreach ([
            [3, 'intrusion', 'verified_break_in', 8, 6],
            [11, 'tamper', 'false_alarm_user', 6, 12],
            [21, 'intrusion', 'false_alarm_technical', 9, 22],
        ] as $index => [$day, $type, $outcome, $reaction, $travel]) {
            $received = $month->copy()->addDays($day)->setTime(2, 10);
            $dispatched = $received->copy()->addMinutes($reaction);
            $arrived = $dispatched->copy()->addMinutes($travel);
            $closed = $arrived->copy()->addMinutes(25);
            $sla = (new AlarmSlaCalculator)->measure($received->toImmutable(), $dispatched->toImmutable(), $arrived->toImmutable(), 15);

            AlarmIntervention::query()->create([
                'tenant_id' => $tenantId, 'report_number' => sprintf('AL-%s-%06d', $month->format('Y'), $index + 1), 'customer_id' => (string) $customerIt->id,
                'site_id' => (string) $siteIt->id, 'vigilance_contract_id' => (string) $contract->id, 'assigned_guard_id' => (string) $rossi->id, 'alarm_zone' => 'Zona '.($index + 1),
                'alarm_type' => $type, 'alarm_received_at' => $received, 'guard_dispatched_at' => $dispatched, 'guard_arrived_at' => $arrived, 'intervention_closed_at' => $closed,
                'dispatch_reaction_seconds' => $sla['dispatch_reaction_seconds'], 'travel_seconds' => $sla['travel_seconds'], 'total_response_minutes' => $sla['total_response_minutes'],
                'sla_target_minutes' => 15, 'sla_met' => $sla['sla_met'], 'outcome' => $outcome, 'findings_summary' => 'Sopralluogo completato, nessuna anomalia residua.',
                'billable_extra_callout' => $index >= 2,
            ]);
        }
    }

    /**
     * @param  array<string, mixed>  $extra
     */
    private function guard(string $tenantId, string $badge, string $name, string $qualification, string $profile, array $extra = []): SecurityGuard
    {
        return SecurityGuard::query()->create([
            'tenant_id' => $tenantId, 'badge_number' => $badge, 'full_name' => $name, 'qualification' => $qualification, 'jurisdiction_profile' => $profile,
            'radio_terminal_id' => 'RT-'.$badge, 'availability_status' => 'available', 'is_active' => true,
        ] + $extra);
    }

    /**
     * Documents of a guard: type => days until the expiry (negative: already expired).
     *
     * @param  array<string, int>  $documents
     */
    private function licenses(string $tenantId, SecurityGuard $guard, array $documents): void
    {
        foreach ($documents as $type => $days) {
            $expiry = Carbon::today()->addDays($days);
            $status = $days < 0 ? 'expired' : ($days <= 30 ? 'expiring_soon' : 'valid');

            FirearmLicense::query()->create([
                'tenant_id' => $tenantId, 'security_guard_id' => (string) $guard->id, 'document_type' => $type, 'document_number' => strtoupper(substr($type, 0, 3)).'-'.$guard->badge_number,
                'issuing_authority' => $guard->jurisdiction_profile->value === 'IT_DM_269_2010' ? 'Prefettura di Verona' : 'Dipartimento delle istituzioni, Ticino',
                'issue_date' => $expiry->copy()->subYears(2)->toDateString(), 'expiry_date' => $expiry->toDateString(), 'grace_days' => 0, 'verification_status' => $status,
            ]);
        }
    }
}
