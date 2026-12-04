<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const MDM_API = '/api/v1/mdm';

/**
 * Builders of the master data management tests (Mod 145): an Italian company, a second company that must never be reachable, and a member signed in
 * with a role. Partners are created through the model, so the search columns are filled by the contact observer exactly as in production.
 */
function mdmSetUp(object $test, string $role = 'accountant'): void
{
    $test->tenant = Tenant::create(['name' => 'Azienda '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'Azienda Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->otherTenant = Tenant::create(['name' => 'Altra Azienda', 'legal_name' => 'Altra Azienda Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $attributes
 */
function mdmPartner(array $attributes = [], ?Tenant $tenant = null): Contact
{
    $create = static fn (): Contact => Contact::create(array_merge(['type' => 'customer', 'country' => 'IT', 'company_name' => 'Partner '.Str::random(6)], $attributes));

    return $tenant === null ? $create() : treasuryInTenant($tenant, $create);
}

/**
 * Rows that reference a partner and must follow it when the partner is merged: an address and a contact person.
 */
function mdmLinkRows(Contact $partner): void
{
    DB::table('contact_addresses')->insert([
        'id' => (string) Str::uuid7(), 'tenant_id' => $partner->tenant_id, 'contact_id' => $partner->id,
        'street' => 'Via Roma', 'postal_code' => '20100', 'city' => 'Milano', 'country' => 'IT', 'type' => 'billing',
        'created_at' => now(), 'updated_at' => now(),
    ]);
    DB::table('contact_persons')->insert([
        'id' => (string) Str::uuid7(), 'tenant_id' => $partner->tenant_id, 'contact_id' => $partner->id,
        'last_name' => 'Rossi', 'role' => 'other', 'created_at' => now(), 'updated_at' => now(),
    ]);
}

/**
 * A VIES answer for a valid VAT number.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function mdmViesBody(array $overrides = []): array
{
    return array_merge(['isValid' => true, 'userError' => 'VALID', 'name' => 'ROSSI COSTRUZIONI S.R.L.', 'address' => "VIA ROMA 1\n20100 MILANO MI"], $overrides);
}
