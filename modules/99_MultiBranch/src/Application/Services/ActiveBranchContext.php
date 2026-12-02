<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\UserBranchAssignment;

/**
 * The branches the current request works on (header `X-Active-Branch-Id`, "all" for the consolidated view) and the branches the user may see.
 *
 * - A company that has no branch assignment at all does not use the branch scoping: nothing is restricted (existing companies keep working).
 * - Once the company assigns users to branches, owners, admins and accountants, and users granted `can_view_all_branches`, see every branch; any other user
 *   sees only the branches assigned to them (the accessible branches).
 * - The active branch narrows the data to one branch; a branch the user cannot access is refused.
 *
 * The result is resolved lazily (the first scoped query) and memoised for the request.
 */
class ActiveBranchContext
{
    public const string HEADER = 'X-Active-Branch-Id';

    public const string ALL = 'all';

    /** Roles that always see every branch once the scoping is in use. */
    private const array CONSOLIDATED_ROLES = ['owner', 'admin', 'accountant', 'accountant_readonly', 'external_fiduciary'];

    private ?string $requested = null;

    private bool $resolved = false;

    /** @var list<string>|null Branches the data is narrowed to (null: not narrowed). */
    private ?array $branchIds = null;

    /** @var list<string>|null Branches the user may work in (null: all). */
    private ?array $accessible = null;

    private ?string $defaultBranchId = null;

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function request(?string $branchId): void
    {
        $branchId = $branchId === null ? null : trim($branchId);
        $this->requested = $branchId === '' || strtolower((string) $branchId) === self::ALL ? null : $branchId;
        $this->forget();
    }

    public function requested(): ?string
    {
        return $this->requested;
    }

    /** Forgets the active branch and the memoised result (tests, queue workers, a changed assignment). */
    public function reset(): void
    {
        $this->requested = null;
        $this->forget();
    }

    /**
     * The branches the data is narrowed to; null when the request is not restricted to any branch (consolidated view).
     *
     * @return list<string>|null
     *
     * @throws MultiBranchRuleViolation When the requested branch does not exist or is not accessible to the user.
     */
    public function branchIds(): ?array
    {
        $this->resolve();

        return $this->branchIds;
    }

    /**
     * The branches the user may work in, whatever the active branch; null when every branch.
     *
     * @return list<string>|null
     */
    public function accessibleBranchIds(): ?array
    {
        $this->resolve();

        return $this->accessible;
    }

    /** The branch new documents are filed under: the single active branch, else the default (or only) branch of the user, else none. */
    public function defaultBranchId(): ?string
    {
        $this->resolve();

        return $this->defaultBranchId;
    }

    /** Whether the user may work on the branch (the active branch does not matter). */
    public function canAccess(string $branchId): bool
    {
        $ids = $this->accessibleBranchIds();

        return $ids === null || in_array($branchId, $ids, true);
    }

    private function forget(): void
    {
        $this->resolved = false;
        $this->branchIds = null;
        $this->accessible = null;
        $this->defaultBranchId = null;
    }

    private function resolve(): void
    {
        if ($this->resolved) {
            return;
        }

        // Marked first: the queries below must not resolve the context again.
        $this->resolved = true;
        $this->branchIds = null;
        $this->accessible = null;
        $this->defaultBranchId = null;

        $tenantId = $this->tenantContext->getTenantId();
        $user = auth()->user();

        if ($tenantId === null || ! $user instanceof User) {
            return;
        }

        // One query: the assignments of the company (a company that has none does not use the scoping and nothing else is read).
        $everyone = UserBranchAssignment::query()->get(['id', 'user_id', 'branch_id', 'is_default_branch', 'can_view_all_branches']);
        $assignments = $everyone->filter(static fn (UserBranchAssignment $row): bool => (string) $row->user_id === (string) $user->getKey())->values();
        $allBranches = $everyone->isEmpty() || $assignments->contains(static fn (UserBranchAssignment $row): bool => $row->can_view_all_branches) || $this->hasConsolidatedRole($user, $tenantId);
        $assigned = $assignments->pluck('branch_id')->filter()->map(static fn (mixed $id): string => (string) $id)->values()->all();
        $defaultAssigned = $assignments->where('is_default_branch', true)->pluck('branch_id')->filter()->first()
            ?? (count($assigned) === 1 ? $assigned[0] : null);
        $this->accessible = $allBranches ? null : $assigned;

        if ($this->requested !== null) {
            if (! CompanyBranchLocation::query()->whereKey($this->requested)->where('is_active', true)->exists()) {
                throw MultiBranchRuleViolation::because('active_branch_not_found', ['branch_id' => $this->requested], 404);
            }

            if ($this->accessible !== null && ! in_array($this->requested, $this->accessible, true)) {
                throw MultiBranchRuleViolation::because('active_branch_forbidden', ['branch_id' => $this->requested], 403);
            }

            $this->branchIds = [$this->requested];
            $this->defaultBranchId = $this->requested;

            return;
        }

        $this->branchIds = $this->accessible;
        $this->defaultBranchId = $defaultAssigned === null ? null : (string) $defaultAssigned;
    }

    private function hasConsolidatedRole(User $user, string $tenantId): bool
    {
        $role = $user->tenants()->where('tenants.id', $tenantId)->first()?->pivot?->role;

        return in_array((string) $role, self::CONSOLIDATED_ROLES, true);
    }
}
