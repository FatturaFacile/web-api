<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SandboxProvisioning\Domain\Enums\DemoPersona;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;

/**
 * Creates the tenants of a sandbox (flagged in their settings, so the sink-hole recognises them) and the persona users that are members of them. The
 * persona users have a random password nobody knows: they are entered through the session endpoints of the environment, never through the login form.
 */
final class SandboxTenantFactory
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * A tenant of a seeded demo (or of its template) made from the company profile of a blueprint.
     *
     * @param  array<string, mixed>  $sandbox  the `settings.sandbox` flag: role, environment_id, blueprint_code
     */
    public function createFromProfile(string $tenantId, DemoSeedBlueprint $blueprint, array $sandbox, ?string $nameSuffix = null): Tenant
    {
        $profile = $blueprint->company_profile;
        $name = (string) ($profile['name'] ?? $blueprint->code);

        return $this->tenantContext->runWithoutTenant(fn (): Tenant => Tenant::query()->create([
            'id' => $tenantId,
            'name' => $nameSuffix === null ? $name : $name.' '.$nameSuffix,
            'legal_name' => $profile['legal_name'] ?? $name,
            'country' => $profile['country'] ?? 'CH',
            'default_currency' => $profile['default_currency'] ?? 'CHF',
            'vat_number' => $profile['vat_number'] ?? null,
            'uid_number' => $profile['uid_number'] ?? null,
            'fiscal_code' => $profile['fiscal_code'] ?? null,
            'sdi_code' => $profile['sdi_code'] ?? null,
            'pec_email' => $profile['pec_email'] ?? null,
            'iban' => $profile['iban'] ?? null,
            'qr_iban' => $profile['qr_iban'] ?? null,
            'status' => 'active',
            'settings' => ['sandbox' => $sandbox, 'branding' => ['default_theme' => 'light']],
        ]));
    }

    /**
     * The tenant of a masked clone: the identity and the branding of the production tenant, none of its credentials, channels or secrets.
     *
     * @param  array<string, mixed>  $sandbox
     */
    public function createFromProduction(string $tenantId, Tenant $source, array $sandbox, string $nameSuffix): Tenant
    {
        return $this->tenantContext->runWithoutTenant(fn (): Tenant => Tenant::query()->create([
            'id' => $tenantId,
            'name' => $source->name.' '.$nameSuffix,
            'legal_name' => $source->legal_name,
            'country' => $source->country,
            'default_currency' => $source->default_currency,
            'vat_number' => $source->vat_number,
            'uid_number' => $source->uid_number,
            'fiscal_code' => $source->fiscal_code,
            'status' => 'active',
            'settings' => ['sandbox' => $sandbox, 'branding' => $source->branding()],
        ]));
    }

    /**
     * One user per persona, member of every given tenant with the role of the persona.
     *
     * @param  list<Tenant>  $tenants
     * @return array<string, array{user_id: string, role: string, email: string}> persona code => user
     */
    public function createPersonas(string $environmentKey, array $tenants, string $locale, string $companyName): array
    {
        $personas = [];
        $domain = (string) config('sandbox_demo.persona_email_domain', 'sandbox.invalid');
        $short = substr(str_replace('-', '', $environmentKey), 0, 12);

        foreach (DemoPersona::cases() as $persona) {
            $email = $persona->emailSlug().'.'.$short.'@'.$domain;

            /** @var User $user */
            $user = $this->tenantContext->runWithoutTenant(fn (): User => User::query()->create([
                'name' => $persona->value.' · '.$companyName,
                'email' => $email,
                'password' => Str::random(64),
                'locale' => $locale,
                'is_active' => true,
                'email_verified_at' => now(),
            ]));

            foreach ($tenants as $tenant) {
                $this->attach($user, $tenant, $persona->role());
            }

            $personas[$persona->value] = ['user_id' => (string) $user->getKey(), 'role' => $persona->role(), 'email' => $email];
        }

        return $personas;
    }

    /**
     * Makes an existing user (the administrator who cloned a tenant) a member of the sandbox.
     */
    public function attach(User $user, Tenant $tenant, string $role): void
    {
        if (DB::table('tenant_user')->where('tenant_id', $tenant->getKey())->where('user_id', $user->getKey())->exists()) {
            return;
        }

        $user->tenants()->attach($tenant->getKey(), [
            'id' => (string) Str::uuid7(),
            'role' => $role,
            'permissions' => json_encode([]),
            'created_at' => now(),
            'updated_at' => now(),
        ]);
    }
}
