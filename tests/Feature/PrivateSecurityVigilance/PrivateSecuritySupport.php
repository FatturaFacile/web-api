<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Illuminate\Support\Str;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const PS_API = '/api/v1/private-security';

/**
 * Builders of the private security tests (Mod 282): an Italian company, a member signed in with a role, and guards, documents, tours, shifts and
 * contracts created through the API. The clock stands on Monday 18 January 2027, 09:00.
 */
function psSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Vigilanza '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Vigilanza Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Vigilanza', 'legal_name' => 'Altra Vigilanza Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function psGuard(object $test, array $overrides = []): SecurityGuard
{
    $id = (string) $test->postJson(PS_API.'/security-guards', array_merge([
        'badge_number' => 'G-'.strtoupper(Str::random(6)), 'full_name' => 'Marco Rossi', 'qualification' => 'armed_gpg', 'jurisdiction_profile' => 'IT_DM_269_2010',
    ], $overrides))->assertCreated()->json('data.id');

    return SecurityGuard::query()->findOrFail($id);
}

/**
 * Adds a document to a guard. $expiry is the expiry day.
 *
 * @param  array<string, mixed>  $overrides
 */
function psLicense(object $test, SecurityGuard $guard, string $type, string $expiry, array $overrides = []): string
{
    return (string) $test->postJson(PS_API.'/security-guards/'.$guard->id.'/firearm-licenses', array_merge([
        'document_type' => $type, 'document_number' => strtoupper(substr($type, 0, 3)).'-1', 'expiry_date' => $expiry,
    ], $overrides))->assertCreated()->json('data.id');
}

/**
 * A guard that may stand every service: all the documents of an armed Italian GPG valid until the end of 2028.
 *
 * @param  array<string, mixed>  $overrides
 */
function psCompliantGuard(object $test, array $overrides = []): SecurityGuard
{
    $guard = psGuard($test, $overrides);

    foreach (['prefectural_decree', 'firearm_carry_license', 'medical_fitness_certificate', 'shooting_range_qualification'] as $type) {
        psLicense($test, $guard, $type, '2028-12-31');
    }

    return $guard;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function psShiftPayload(SecurityGuard $guard, array $overrides = []): array
{
    return array_merge([
        'security_guard_id' => (string) $guard->id, 'service_type' => 'mobile_patrol', 'requires_armed_guard' => true,
        'scheduled_start_at' => '2027-01-19 20:00:00', 'scheduled_end_at' => '2027-01-20 04:00:00',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function psShift(object $test, SecurityGuard $guard, array $overrides = []): string
{
    return (string) $test->postJson(PS_API.'/guard-shifts', psShiftPayload($guard, $overrides))->assertCreated()->json('data.id');
}

function psSite(object $test, string $code = 'S-01'): string
{
    return (string) $test->postJson(PS_API.'/sites', ['site_code' => $code, 'name' => 'Magazzino Nord', 'latitude' => 45.4045, 'longitude' => 10.9981])->assertCreated()->json('data.id');
}

function psCustomer(object $test, string $name = 'Logistica Nord Srl'): Contact
{
    return Contact::factory()->create(['tenant_id' => $test->tenant->id, 'company_name' => $name, 'country' => 'IT']);
}

/**
 * A tour of four NFC checkpoints (NFC-1 .. NFC-4), starting at 22:00 with ten minutes of tolerance, at the offsets 0, 10, 20 and 35 minutes.
 *
 * @param  array<string, mixed>  $overrides
 */
function psTour(object $test, ?string $siteId = null, array $overrides = []): string
{
    $checkpoints = [];

    foreach ([[1, 0], [2, 10], [3, 20], [4, 35]] as [$order, $offset]) {
        $checkpoints[] = [
            'sequence_order' => $order, 'checkpoint_name' => 'Checkpoint '.$order, 'nfc_tag_uid' => 'NFC-'.$order, 'latitude' => 45.4045, 'longitude' => 10.9981,
            'geofence_radius_meters' => 50, 'expected_offset_minutes' => $offset,
        ];
    }

    return (string) $test->postJson(PS_API.'/patrol-tours', array_merge([
        'site_id' => $siteId, 'tour_code' => 'T-'.strtoupper(Str::random(5)), 'name' => 'Night round', 'scheduled_start_time' => '22:00', 'tolerance_minutes' => 10, 'checkpoints' => $checkpoints,
    ], $overrides))->assertCreated()->json('data.id');
}

/**
 * A contract in force since December 2026: 480.00 a month, one free callout, 45.00 per extra callout, 20.00 of false alarm surcharge, 22% VAT.
 *
 * @param  array<string, mixed>  $overrides
 */
function psContract(object $test, Contact $customer, ?string $siteId = null, array $overrides = []): string
{
    return (string) $test->postJson(PS_API.'/vigilance-contracts', array_merge([
        'contract_code' => 'VIG-'.strtoupper(Str::random(5)), 'customer_id' => (string) $customer->id, 'site_id' => $siteId, 'service_category' => 'hybrid_package',
        'start_date' => '2026-12-01', 'billing_cycle' => 'monthly', 'recurring_fee_amount' => 480, 'currency' => 'EUR', 'vat_rate' => 22,
        'included_free_callouts_per_period' => 1, 'extra_callout_unit_price' => 45, 'false_alarm_surcharge_amount' => 20, 'sla_target_minutes' => 15, 'status' => 'active',
    ], $overrides))->assertCreated()->json('data.id');
}

/**
 * Replaces the invoicing writer with one that returns an unsaved invoice, so the billing tests do not depend on the fiscal rules of the sales module.
 */
function psFakeInvoicing(): void
{
    $mock = Mockery::mock(InvoicingServiceInterface::class);
    $mock->shouldReceive('createInvoice')->andReturnUsing(static fn (): SalesInvoice => (new SalesInvoice)->forceFill(['id' => (string) Str::uuid7()]));
    app()->instance(InvoicingServiceInterface::class, $mock);
}
