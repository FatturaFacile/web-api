<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;
use Symfony\Component\HttpKernel\Exception\AccessDeniedHttpException;

/**
 * Whose voice data an actor may see and change: their own, or all of the company for a voice administrator (module "voice_assistant_admin").
 */
final class VoiceActorScope
{
    public function __construct(private readonly ModuleAccessGate $gate, private readonly TenantContext $tenants) {}

    public function isAdmin(User $user, string $access = 'read'): bool
    {
        return $this->gate->allows($user, $this->tenants->getTenantId(), VoiceAccessGuard::MODULE_ADMIN, $access);
    }

    /**
     * The linking, when it belongs to the actor or the actor administers the voice assistants of the company.
     */
    public function linking(string $id, User $actor, string $access = 'write'): VoiceAssistantAccountLinking
    {
        /** @var VoiceAssistantAccountLinking $linking */
        $linking = VoiceAssistantAccountLinking::query()->findOrFail($id);

        if ((string) $linking->user_id !== (string) $actor->id && ! $this->isAdmin($actor, $access)) {
            throw new AccessDeniedHttpException(__('voice_assistant.errors.not_your_linking'));
        }

        return $linking;
    }
}
