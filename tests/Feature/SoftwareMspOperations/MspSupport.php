<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Modules\ServiceManagement\Models\Ticket;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;
use Modules\SoftwareMspOperations\Models\MspContract;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const MSP_API = '/api/v1/msp';

/**
 * Builders of the software house / MSP tests (Mod 281): an Italian company with a second company next to it, a finance user signed in, customers,
 * prepaid-hours contracts and helpdesk tickets. The clock stands on Monday 18 January 2027, 10:00 in Rome (09:00 UTC), inside the business hours.
 */
function mspSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create(['name' => 'MSP '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'MSP Srl', 'country' => 'IT', 'default_currency' => 'EUR', 'vat_number' => 'IT01234567897']);
    $test->otherTenant = Tenant::create(['name' => 'Other MSP', 'legal_name' => 'Other MSP Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function mspCustomer(object $test, array $overrides = [], ?Tenant $tenant = null): Contact
{
    $tenant ??= $test->tenant;

    return Contact::factory()->create(array_merge(['tenant_id' => $tenant->id, 'company_name' => 'Cliente '.Str::random(5).' Srl', 'first_name' => 'Mario', 'last_name' => 'Rossi', 'country' => 'IT', 'email' => Str::random(6).'@example.com'], $overrides));
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function mspContractPayload(Contact $customer, array $overrides = []): array
{
    return array_merge([
        'customer_id' => (string) $customer->id, 'name' => 'Monte ore supporto', 'starts_on' => '2027-01-01', 'ends_on' => '2027-12-31', 'purchased_hours' => 20,
        'min_hours_threshold' => 5, 'increment_minutes' => 15, 'grace_minutes' => 5, 'renewal_pack_hours' => 20, 'renewal_hourly_rate' => 80, 'monthly_fee' => 1000,
    ], $overrides);
}

/**
 * A contract created through the API and activated.
 *
 * @param  array<string, mixed>  $overrides
 */
function mspContract(object $test, ?Contact $customer = null, array $overrides = [], bool $activate = true): MspContract
{
    $customer ??= mspCustomer($test);
    $id = (string) $test->postJson(MSP_API.'/contracts', mspContractPayload($customer, $overrides))->assertCreated()->json('data.id');

    if ($activate) {
        $test->postJson(MSP_API.'/contracts/'.$id.'/activate')->assertOk();
    }

    return MspContract::query()->findOrFail($id);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function mspTicket(Contact $customer, array $overrides = []): Ticket
{
    return Ticket::query()->create(array_merge([
        'tenant_id' => $customer->tenant_id, 'customer_id' => (string) $customer->id, 'ticket_number' => 'TK-'.Str::upper(Str::random(6)), 'subject' => 'Server down',
        'description' => 'The file server does not answer.', 'priority' => 'medium', 'status' => 'open',
    ], $overrides));
}

/**
 * The four SLA tiers of the matrix payload.
 *
 * @return list<array<string, mixed>>
 */
function mspTiers(): array
{
    return [
        ['priority' => 'P1', 'frt_minutes' => 30, 'resolution_minutes' => 240, 'penalty_type' => 'percent_of_fee', 'penalty_value' => 5],
        ['priority' => 'P2', 'frt_minutes' => 60, 'resolution_minutes' => 480, 'penalty_type' => 'percent_of_fee', 'penalty_value' => 2],
        ['priority' => 'P3', 'frt_minutes' => 240, 'resolution_minutes' => 1440, 'penalty_type' => 'none', 'penalty_value' => 0],
        ['priority' => 'P4', 'frt_minutes' => 480, 'resolution_minutes' => 4320, 'penalty_type' => 'none', 'penalty_value' => 0],
    ];
}

function mspAsTenant(object $test, Tenant $tenant, callable $callback): mixed
{
    return app(TenantContext::class)->runWithTenant($tenant, $callback);
}

/**
 * A Microsoft 365 subscription of 10 seats at 10.00 per seat and month, started on 1 January 2027.
 *
 * @param  array<string, mixed>  $overrides
 */
function mspSubscription(object $test, ?Contact $customer = null, array $overrides = []): MspCloudSubscription
{
    $customer ??= mspCustomer($test);
    $id = (string) $test->postJson(MSP_API.'/cloud-subscriptions', array_merge([
        'customer_id' => (string) $customer->id, 'vendor' => 'microsoft_csp', 'sku' => 'M365-BP', 'product_name' => 'Microsoft 365 Business Premium', 'unit' => 'seat',
        'quantity' => 10, 'unit_price' => 10, 'unit_cost' => 6, 'billing_cycle' => 'monthly', 'started_on' => '2027-01-01', 'distributor_ref' => 'tenant-'.$customer->id,
    ], $overrides))->assertCreated()->json('data.id');

    return MspCloudSubscription::query()->findOrFail($id);
}
