<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use App\Models\Tenant;
use App\Models\User;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

/**
 * Maps what a chat platform reports (workspace and account of the sender) to the company and the ERP user, the one place where the identity of a chat
 * request is established. Only an active workspace of a company, a verified link and an active membership of that company count.
 */
final class ChatActorResolver
{
    /**
     * The company that connected the workspace. When several companies connected the same workspace the one where the sender linked an account wins,
     * otherwise the oldest connection.
     */
    public function tenantFor(PlatformType $platform, string $externalWorkspaceId, ?string $externalUserId = null): ?Tenant
    {
        $integrations = CollaborationWorkspaceIntegration::query()->withoutGlobalScope(TenantScope::class)
            ->where('platform_type', $platform->value)
            ->where('external_tenant_or_workspace_id', $externalWorkspaceId)
            ->where('is_active', true)
            ->orderBy('created_at')
            ->get();

        if ($integrations->isEmpty()) {
            return null;
        }

        if ($externalUserId !== null) {
            foreach ($integrations as $integration) {
                $linked = CollaborationUserIdentity::query()->withoutGlobalScope(TenantScope::class)
                    ->where('tenant_id', $integration->tenant_id)->where('platform_type', $platform->value)
                    ->where('external_user_id', $externalUserId)->whereNotNull('verified_at')->exists();

                if ($linked) {
                    return Tenant::query()->find($integration->tenant_id);
                }
            }
        }

        return Tenant::query()->find($integrations->first()?->tenant_id);
    }

    /**
     * The verified identity and the active member of the current company behind a platform account; must run inside the tenant context.
     *
     * @return array{identity: CollaborationUserIdentity, user: User}|null
     */
    public function actor(PlatformType $platform, string $externalUserId, string $tenantId): ?array
    {
        $identity = CollaborationUserIdentity::query()
            ->where('platform_type', $platform->value)->where('external_user_id', $externalUserId)->whereNotNull('verified_at')->first();

        if ($identity === null) {
            return null;
        }

        $user = User::query()->find($identity->user_id);

        if ($user === null || ! $user->tenants()->where('tenants.id', $tenantId)->whereNull('tenant_user.suspended_at')->exists()) {
            return null;
        }

        return ['identity' => $identity, 'user' => $user];
    }
}
