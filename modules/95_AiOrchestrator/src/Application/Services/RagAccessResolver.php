<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Modules\AiOrchestrator\Domain\ValueObjects\RagAccess;

/**
 * The permissions a user holds in the active company, for the filter of the RAG search. Owners and admins read everything of the
 * company; everybody else reads the chunks without a required permission and those whose permission the member was granted
 * (tenant_user.permissions, exact or `module.*`). A user who is not a member of the company reads only the chunks open to everybody.
 */
final readonly class RagAccessResolver
{
    private const array UNRESTRICTED_ROLES = ['owner', 'admin'];

    public function __construct(private TenantContext $tenantContext) {}

    public function forUser(?User $user): RagAccess
    {
        $tenantId = $this->tenantContext->getTenantId();

        if ($user === null || $tenantId === null) {
            return RagAccess::granted([]);
        }

        $pivot = $user->tenants()->where('tenants.id', $tenantId)->first()?->pivot;

        if ($pivot === null) {
            return RagAccess::granted([]);
        }

        if (in_array($pivot->getAttribute('role'), self::UNRESTRICTED_ROLES, true)) {
            return RagAccess::everything();
        }

        return RagAccess::granted($this->permissionsOf($pivot->getAttribute('permissions')));
    }

    /**
     * The pivot is not cast, and some writers encode the JSON twice.
     *
     * @return list<string>
     */
    private function permissionsOf(mixed $permissions): array
    {
        while (is_string($permissions)) {
            $decoded = json_decode($permissions, true);

            if ($decoded === null) {
                return [];
            }

            $permissions = $decoded;
        }

        return is_array($permissions) ? array_values(array_filter($permissions, 'is_string')) : [];
    }
}
