<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Handlers;

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Application\Commands\SwitchDemoPersonaCommand;
use Modules\SandboxProvisioning\Application\Services\SandboxContext;
use Modules\SandboxProvisioning\Domain\Enums\DemoPersona;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;

/**
 * Resolves the persona user a session switches to, inside the same sandbox tenant. Strictly refused for a tenant that is not a sandbox (a production tenant
 * has no persona users and no environment), and for an acting user who is not a member of the sandbox. The session itself is opened by the caller through
 * the login responder, so the cookie, the token mode and the session limits behave as in a normal login.
 */
final class SwitchDemoPersonaHandler
{
    /**
     * @return array{user: User, tenant: Tenant, environment: SandboxEnvironment, persona: DemoPersona}
     */
    public function handle(SwitchDemoPersonaCommand $command): array
    {
        $persona = DemoPersona::tryFrom($command->persona) ?? throw SandboxException::unknownPersona($command->persona);
        $tenant = Tenant::query()->find($command->tenantId);

        if ($tenant === null || ! SandboxContext::isSandboxTenant($tenant)) {
            throw SandboxException::notASandbox();
        }

        $settings = (array) $tenant->settings;
        $environmentId = (string) ($settings['sandbox']['environment_id'] ?? '');
        $environment = SandboxEnvironment::query()->find($command->environmentId ?? $environmentId);

        if ($environment === null || ! in_array($tenant->getKey(), $environment->tenantIds(), true)) {
            throw SandboxException::notASandbox();
        }

        if ($environment->source_production_tenant_id === (string) $tenant->getKey()) {
            throw SandboxException::productionTenant();
        }

        if (! $environment->isReady() || $environment->isExpired()) {
            throw SandboxException::notReady();
        }

        if ($command->actingUserId !== null && ! DB::table('tenant_user')->where('tenant_id', $tenant->getKey())->where('user_id', $command->actingUserId)->exists()) {
            throw SandboxException::notAMember();
        }

        $userId = (string) ($environment->metadata['personas'][$persona->value]['user_id'] ?? '');
        $user = $userId === '' ? null : User::query()->find($userId);

        if ($user === null || ! DB::table('tenant_user')->where('tenant_id', $tenant->getKey())->where('user_id', $user->getKey())->exists()) {
            throw SandboxException::unknownPersona($persona->value);
        }

        return ['user' => $user, 'tenant' => $tenant, 'environment' => $environment, 'persona' => $persona];
    }
}
