<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\UserBranchAssignment;

/**
 * Assignment of the users to the branches (and the grant of the consolidated view), and the branch context of the signed-in user.
 */
final class BranchAssignmentService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly ActiveBranchContext $context,
    ) {}

    /**
     * @return Collection<int, UserBranchAssignment>
     */
    public function forUser(string $userId): Collection
    {
        return UserBranchAssignment::query()->with('branch')->where('user_id', $userId)->orderByDesc('is_default_branch')->get();
    }

    /**
     * Replaces the assignments of a user.
     *
     * @param  list<array{branch_id?: string|null, is_default_branch?: bool, can_view_all_branches?: bool}>  $assignments
     * @return Collection<int, UserBranchAssignment>
     */
    public function replace(string $userId, array $assignments): Collection
    {
        $branchIds = array_values(array_filter(array_map(static fn (array $row): ?string => $row['branch_id'] ?? null, $assignments)));

        if (CompanyBranchLocation::query()->whereIn('id', $branchIds)->count() !== count(array_unique($branchIds))) {
            throw MultiBranchRuleViolation::because('branch_not_found', [], 404);
        }

        if (count(array_filter($assignments, static fn (array $row): bool => (bool) ($row['is_default_branch'] ?? false))) > 1) {
            throw MultiBranchRuleViolation::because('default_branch_ambiguous', [], 422);
        }

        DB::transaction(function () use ($userId, $assignments): void {
            UserBranchAssignment::query()->where('user_id', $userId)->forceDelete();

            foreach ($assignments as $row) {
                UserBranchAssignment::create([
                    'tenant_id' => $this->tenantContext->getTenantId(),
                    'user_id' => $userId,
                    'branch_id' => $row['branch_id'] ?? null,
                    'is_default_branch' => (bool) ($row['is_default_branch'] ?? false),
                    'can_view_all_branches' => (bool) ($row['can_view_all_branches'] ?? false),
                ]);
            }
        });

        $this->context->reset();

        return $this->forUser($userId);
    }

    /**
     * The branches the signed-in user may work in, the default one and whether the consolidated view is allowed.
     *
     * @return array{branches: list<array<string, mixed>>, default_branch_id: string|null, can_view_all_branches: bool, active_branch_id: string|null, scoping_in_use: bool}
     */
    public function context(string $userId): array
    {
        $accessible = $this->context->accessibleBranchIds();
        $unrestricted = $accessible === null;
        $branches = CompanyBranchLocation::query()
            ->where('is_active', true)
            ->when($accessible !== null, static fn ($query) => $query->whereIn('id', $accessible))
            ->orderByDesc('is_headquarters')
            ->orderBy('branch_code')
            ->get(['id', 'branch_code', 'name', 'branch_type', 'is_headquarters', 'address_country']);

        $mine = UserBranchAssignment::query()->where('user_id', $userId)->get();
        $default = $mine->first(static fn (UserBranchAssignment $row): bool => $row->is_default_branch && $row->branch_id !== null)?->branch_id;
        $every = $unrestricted || $mine->contains(static fn (UserBranchAssignment $row): bool => $row->can_view_all_branches);

        return [
            'branches' => $branches->map(static fn (CompanyBranchLocation $branch): array => [
                'id' => (string) $branch->id,
                'branch_code' => $branch->branch_code,
                'name' => $branch->name,
                'branch_type' => $branch->branch_type->value,
                'is_headquarters' => $branch->is_headquarters,
                'address_country' => $branch->address_country,
            ])->values()->all(),
            'default_branch_id' => $default === null ? null : (string) $default,
            'can_view_all_branches' => $every,
            'active_branch_id' => $this->context->requested(),
            'scoping_in_use' => UserBranchAssignment::query()->exists(),
        ];
    }
}
