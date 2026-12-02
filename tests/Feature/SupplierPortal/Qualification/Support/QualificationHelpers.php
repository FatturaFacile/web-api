<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Models\SupplierOnboarding;
use Modules\SupplierPortal\Models\SupplierPortalUser;

/*
| Shared helpers of the supplier qualification tests (compliance dossier, gate, overrides, expiry scan, portal login).
| Every function is prefixed sq and guarded, so the test files of the other supplier portal parts never clash.
*/

if (! function_exists('sqTenant')) {
    function sqTenant(string $name = 'Qualifica'): Tenant
    {
        return Tenant::create(['name' => $name.' '.Str::random(4), 'legal_name' => $name.' Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    }
}

if (! function_exists('sqMember')) {
    /**
     * @param  list<string>  $permissions
     */
    function sqMember(Tenant $tenant, string $role, array $permissions = [], string $locale = 'it'): User
    {
        $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@qualifica.example', 'password' => Str::password(20), 'locale' => $locale]);
        $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => $permissions === [] ? null : json_encode($permissions)]);

        return $user;
    }
}

if (! function_exists('sqAct')) {
    /**
     * Acts as an internal user of the company: Sanctum token and tenant header.
     */
    function sqAct(User $user, Tenant $tenant): mixed
    {
        Sanctum::actingAs($user);
        test()->flushHeaders();

        return test()->withHeader('X-Tenant-Id', (string) $tenant->id);
    }
}

if (! function_exists('sqSupplier')) {
    /**
     * @param  array<string, mixed>  $attributes
     */
    function sqSupplier(Tenant $tenant, array $attributes = [], string $country = 'IT'): Supplier
    {
        return app(TenantContext::class)->runWithTenant($tenant, static function () use ($tenant, $attributes, $country): Supplier {
            $supplier = Supplier::factory()->approved()->create(['tenant_id' => $tenant->id, ...$attributes]);
            Contact::query()->whereKey($supplier->contact_id)->update(['country' => $country, 'email' => 'fornitore'.Str::random(5).'@qualifica.example']);

            return $supplier->refresh();
        });
    }
}

if (! function_exists('sqRequirement')) {
    /**
     * @param  array<string, mixed>  $attributes
     */
    function sqRequirement(Tenant $tenant, string $code = 'DURC', array $attributes = []): DocumentRequirement
    {
        return app(TenantContext::class)->runWithTenant($tenant, static fn (): DocumentRequirement => DocumentRequirement::create([
            'tenant_id' => $tenant->id,
            'code' => $code,
            'name' => $code.' document',
            'country' => null,
            'is_mandatory' => true,
            'requires_expiry' => true,
            'validity_days' => 120,
            'alert_days' => 30,
            'criticality' => 'BLOCKING',
            'is_active' => true,
            'sort_order' => 10,
            ...$attributes,
        ]));
    }
}

if (! function_exists('sqDocument')) {
    /**
     * A document of a supplier in the given stored status ("accepted", "submitted", "rejected", "expired", "superseded").
     *
     * @param  array<string, mixed>  $attributes
     */
    function sqDocument(Tenant $tenant, Supplier $supplier, DocumentRequirement $requirement, string $status = 'accepted', ?string $expiresAt = '2028-12-31', array $attributes = []): SupplierDocumentSubmission
    {
        // A second apart, so the order of creation is the order of the history.
        test()->travel(1)->second();

        return app(TenantContext::class)->runWithTenant($tenant, static fn (): SupplierDocumentSubmission => SupplierDocumentSubmission::create([
            'tenant_id' => $tenant->id,
            'supplier_id' => $supplier->id,
            'requirement_id' => $requirement->id,
            'status' => $status,
            'reference' => $requirement->code.'-1',
            'issued_at' => '2028-01-01',
            'expires_at' => $expiresAt,
            'submitted_via' => 'internal',
            ...$attributes,
        ]));
    }
}

if (! function_exists('sqOnboarding')) {
    function sqOnboarding(Tenant $tenant, Supplier $supplier, string $country = 'IT', string $status = 'approved'): SupplierOnboarding
    {
        return app(TenantContext::class)->runWithTenant($tenant, static fn (): SupplierOnboarding => SupplierOnboarding::create([
            'tenant_id' => $tenant->id,
            'supplier_id' => $supplier->id,
            'status' => $status,
            'country' => $country,
            'invitation_email' => 'forn@qualifica.example',
            'invited_at' => now(),
        ]));
    }
}

if (! function_exists('sqPortalUser')) {
    /**
     * A portal user of the supplier, in the given status and organisation role.
     *
     * @param  array<string, mixed>  $attributes
     */
    function sqPortalUser(Tenant $tenant, Supplier $supplier, string $role = 'OWNER', string $status = 'ACTIVE', array $attributes = []): SupplierPortalUser
    {
        return app(TenantContext::class)->runWithTenant($tenant, static fn (): SupplierPortalUser => SupplierPortalUser::create([
            'tenant_id' => $tenant->id,
            'supplier_id' => $supplier->id,
            'name' => 'Portal '.Str::random(4),
            'email' => Str::lower(Str::random(8)).'@fornitore.example',
            'org_role' => $role,
            'status' => $status,
            'locale' => 'it',
            ...$attributes,
        ]));
    }
}

if (! function_exists('sqBearer')) {
    /**
     * Calls the supplier portal with a bearer session token.
     */
    function sqBearer(string $token): mixed
    {
        test()->flushHeaders();

        return test()->withHeader('Authorization', 'Bearer '.$token);
    }
}
