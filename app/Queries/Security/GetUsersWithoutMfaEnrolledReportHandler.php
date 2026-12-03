<?php

declare(strict_types=1);

namespace App\Queries\Security;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Auth\RegistrationAudit;
use App\Services\Auth\Security\TenantSecurityPolicies;
use App\Services\Auth\TwoFactorAuthentication;
use Enterprise\AuditLedger\Models\AuditLedgerEntry;
use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;

/**
 * Lists the members of a tenant with their second factor status: compliant, in grace, non compliant (required, no factor,
 * grace over) or not required. Without a status filter it lists only the members who have no factor.
 */
final class GetUsersWithoutMfaEnrolledReportHandler
{
    public function __construct(
        private readonly TenantSecurityPolicies $policies,
        private readonly TwoFactorAuthentication $twoFactor,
    ) {}

    /**
     * @return array{rows: list<array<string, mixed>>, total: int, page: int, per_page: int, last_page: int}
     */
    public function handle(GetUsersWithoutMfaEnrolledReportQuery $query): array
    {
        $tenant = Tenant::query()->findOrFail($query->tenantId);

        /** @var Collection<int, User> $members */
        $members = $tenant->users()
            ->where('users.is_active', true)
            ->when($query->role !== null, fn ($q) => $q->wherePivot('role', $query->role))
            ->when($query->search !== null && $query->search !== '', function ($q) use ($query): void {
                $needle = '%'.mb_strtolower((string) $query->search).'%';
                $q->where(fn ($w) => $w->whereRaw('LOWER(users.name) LIKE ?', [$needle])->orWhereRaw('LOWER(users.email) LIKE ?', [$needle]));
            })
            ->orderBy('users.name')
            ->get();

        $lastLogins = $this->lastLogins($tenant->id, $members->pluck('id')->map(static fn (mixed $id): string => (string) $id)->all());

        $rows = $members
            ->map(fn (User $member): array => $this->row($tenant, $member, $lastLogins[(string) $member->id] ?? null))
            ->filter(fn (array $row): bool => $query->status === null
                ? $row['status'] !== GetUsersWithoutMfaEnrolledReportQuery::STATUS_COMPLIANT
                : $row['status'] === $query->status)
            ->values();

        $perPage = max(5, min($query->perPage, 100));
        $page = max(1, $query->page);

        return [
            'rows' => $rows->forPage($page, $perPage)->values()->all(),
            'total' => $rows->count(),
            'page' => $page,
            'per_page' => $perPage,
            'last_page' => max(1, (int) ceil($rows->count() / $perPage)),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function row(Tenant $tenant, User $member, ?string $lastLoginAt): array
    {
        $role = $member->getRoleInTenant((string) $tenant->id);
        $methods = $this->twoFactor->availableMethods($member);
        $enrolled = $methods !== [];
        $required = $this->policies->requiresTwoFactor($tenant, $role);
        $graceEnds = $enrolled || ! $required ? null : $this->policies->graceEndsAt($member, $tenant);

        $status = match (true) {
            $enrolled => GetUsersWithoutMfaEnrolledReportQuery::STATUS_COMPLIANT,
            ! $required => GetUsersWithoutMfaEnrolledReportQuery::STATUS_NOT_REQUIRED,
            $graceEnds !== null && $graceEnds->isFuture() => GetUsersWithoutMfaEnrolledReportQuery::STATUS_GRACE,
            default => GetUsersWithoutMfaEnrolledReportQuery::STATUS_NON_COMPLIANT,
        };

        return [
            'user_id' => (string) $member->id,
            'name' => $member->name,
            'email' => $member->email,
            'role' => $role,
            'mfa_required' => $required,
            'mfa_enrolled' => $enrolled,
            'methods' => array_values(array_diff($methods, [TwoFactorAuthentication::METHOD_RECOVERY_CODE])),
            'status' => $status,
            'grace_ends_at' => $graceEnds?->toIso8601String(),
            'last_login_at' => $lastLoginAt,
        ];
    }

    /**
     * The newest successful sign-in of each member in the tenant, from the audit ledger.
     *
     * @param  list<string>  $userIds
     * @return array<string, string>
     */
    private function lastLogins(string $tenantId, array $userIds): array
    {
        if ($userIds === []) {
            return [];
        }

        $logins = [];

        AuditLedgerEntry::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('action', [RegistrationAudit::LOGIN_SUCCEEDED, RegistrationAudit::SSO_LOGIN_SUCCEEDED])
            ->whereIn('resource_id', $userIds)
            ->selectRaw('resource_id, MAX(event_timestamp) as last_at')
            ->groupBy('resource_id')
            ->get()
            ->each(function (AuditLedgerEntry $entry) use (&$logins): void {
                $logins[(string) $entry->getAttribute('resource_id')] = Carbon::parse((string) $entry->getAttribute('last_at'), 'UTC')->toIso8601String();
            });

        return $logins;
    }
}
