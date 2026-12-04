<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Services;

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\FiduciaryPortal\Domain\Enums\FiduciarySection;
use Modules\FiduciaryPortal\Domain\Enums\GrantAccessLevel;
use Modules\FiduciaryPortal\Domain\Exceptions\FiduciaryAccessException;
use Modules\FiduciaryPortal\Models\FiduciaryAccessGrant;
use Modules\FiduciaryPortal\Models\FiduciaryExportRun;

/**
 * Client-scoped access grants of external accountants: invitation, acceptance, revocation and the per-request decision
 * (section, read/write level, period, expiry). Roles listed in `fiduciary_portal.grant_required_roles` can use the portal
 * of a client only through an active grant; internal roles (owner, admin, accountant, finance director) are not affected.
 */
final readonly class FiduciaryAccessGrantService
{
    public const array AssignableRoles = ['external_fiduciary', 'accountant_readonly'];

    public function __construct(private FiduciaryAuditService $audit) {}

    /**
     * @param  array{invitee_email: string, invitee_name?: string|null, role: string, access_level: string, scopes?: list<string>|null, period_from?: string|null, period_to?: string|null, expires_at: string}  $data
     * @return array{grant: FiduciaryAccessGrant, token: string} the plain token is returned once and never stored
     */
    public function invite(string $tenantId, User $inviter, array $data): array
    {
        $token = Str::random(48);

        $grant = DB::transaction(function () use ($tenantId, $inviter, $data, $token): FiduciaryAccessGrant {
            $grant = new FiduciaryAccessGrant([
                'invitee_email' => mb_strtolower($data['invitee_email']), 'invitee_name' => $data['invitee_name'] ?? null, 'role' => $data['role'],
                'access_level' => GrantAccessLevel::from($data['access_level']), 'scopes' => $data['scopes'] ?? null,
                'period_from' => $data['period_from'] ?? null, 'period_to' => $data['period_to'] ?? null,
                'expires_at' => Carbon::parse($data['expires_at']), 'token_hash' => hash('sha256', $token), 'invited_by' => (string) $inviter->getKey(),
            ]);
            $grant->tenant_id = $tenantId;
            $grant->save();

            return $grant;
        });

        $this->audit->record($tenantId, 'grant_invited', "Invited {$grant->invitee_email} as {$grant->role}.", $inviter, 'fiduciary_access_grant', $grant->id, $grant->invitee_email, [
            'role' => $grant->role, 'access_level' => $grant->access_level->value, 'scopes' => $grant->scopes ?? [],
            'period_from' => $grant->period_from?->toDateString(), 'period_to' => $grant->period_to?->toDateString(), 'expires_at' => $grant->expires_at->toIso8601String(),
        ]);

        return ['grant' => $grant, 'token' => $token];
    }

    /**
     * @throws FiduciaryAccessException when the token is unknown, used, revoked or expired, or belongs to another e-mail
     */
    public function accept(User $user, string $token): FiduciaryAccessGrant
    {
        $grant = FiduciaryAccessGrant::withoutGlobalScopes()->where('token_hash', hash('sha256', $token))->first();

        if ($grant === null || $grant->status() !== 'pending' || strcasecmp((string) $user->email, $grant->invitee_email) !== 0) {
            throw new FiduciaryAccessException('The invitation is invalid or expired.');
        }

        DB::transaction(function () use ($grant, $user): void {
            $tenant = Tenant::findOrFail($grant->tenant_id);

            if (! $tenant->users()->where('users.id', $user->getKey())->exists()) {
                $tenant->users()->attach($user->getKey(), ['id' => (string) Str::uuid7(), 'role' => $grant->role]);
            }

            $grant->user_id = (string) $user->getKey();
            $grant->accepted_at = now();
            $grant->save();
        });

        $this->audit->record($grant->tenant_id, 'grant_accepted', "{$grant->invitee_email} accepted the invitation.", $user, 'fiduciary_access_grant', $grant->id, $grant->invitee_email);

        return $grant->refresh();
    }

    public function revoke(string $id, User $actor, ?string $reason): FiduciaryAccessGrant
    {
        $grant = FiduciaryAccessGrant::findOrFail($id);

        if ($grant->revoked_at === null) {
            $grant->revoked_at = now();
            $grant->revoked_by = (string) $actor->getKey();
            $grant->revoke_reason = $reason;
            $grant->save();

            $this->audit->record($grant->tenant_id, 'grant_revoked', "Revoked the access of {$grant->invitee_email}.", $actor, 'fiduciary_access_grant', $grant->id, $grant->invitee_email, ['reason' => $reason]);
        }

        return $grant;
    }

    /**
     * Why the request of the user is refused, or null when it is allowed (also for roles that need no grant).
     *
     * @param  array<string, mixed>  $input  query and body of the request
     */
    public function denialReason(User $user, string $tenantId, ?FiduciarySection $section, string $method, array $input, ?string $exportRunId = null, ?string $routeName = null): ?string
    {
        $role = $user->getRoleInTenant($tenantId);

        if (! in_array($role, (array) config('fiduciary_portal.grant_required_roles', self::AssignableRoles), true)) {
            return null;
        }

        $grants = FiduciaryAccessGrant::withoutGlobalScopes()->where('tenant_id', $tenantId)->where('user_id', (string) $user->getKey())
            ->whereNotNull('accepted_at')->whereNull('revoked_at')->where('expires_at', '>', now())->get();

        if ($grants->isEmpty()) {
            return 'no_active_grant';
        }

        $reason = 'no_active_grant';

        foreach ($grants as $grant) {
            $reason = $this->grantDenial($grant, $section, $method, $input, $exportRunId, $routeName);

            if ($reason === null) {
                return null;
            }
        }

        return $reason;
    }

    /**
     * @param  array<string, mixed>  $input
     */
    private function grantDenial(FiduciaryAccessGrant $grant, ?FiduciarySection $section, string $method, array $input, ?string $exportRunId, ?string $routeName): ?string
    {
        if ($section !== null && $grant->scopes !== null && $grant->scopes !== [] && ! in_array($section->value, $grant->scopes, true)) {
            return 'section_out_of_scope';
        }

        if (! in_array(strtoupper($method), ['GET', 'HEAD'], true) && $grant->access_level === GrantAccessLevel::Read) {
            return 'read_only_grant';
        }

        if ($section === null || ! $section->isPeriodBound() || ($grant->period_from === null && $grant->period_to === null)) {
            return null;
        }

        if ($section === FiduciarySection::Exports && $exportRunId !== null) {
            $run = FiduciaryExportRun::withoutGlobalScopes()->where('tenant_id', $grant->tenant_id)->find($exportRunId);
            [$from, $to] = [$run?->from_date?->toDateString(), $run?->to_date?->toDateString()];
        } elseif ($section === FiduciarySection::Exports && $routeName === 'fiduciary-portal.exports.index') {
            return 'period_out_of_scope';
        } else {
            [$from, $to] = $this->requestedRange($input);
        }

        if ($from === null || $to === null) {
            return 'period_required';
        }

        $lower = $grant->period_from?->toDateString();
        $upper = $grant->period_to?->toDateString();

        return ($lower !== null && $from < $lower) || ($upper !== null && $to > $upper) ? 'period_out_of_scope' : null;
    }

    /**
     * @param  array<string, mixed>  $input
     * @return array{0: string|null, 1: string|null}
     */
    private function requestedRange(array $input): array
    {
        $month = $input['month'] ?? null;

        if (is_string($month) && preg_match('/^\d{4}-(0[1-9]|1[0-2])$/', $month) === 1) {
            return [$month.'-01', Carbon::parse($month.'-01')->endOfMonth()->toDateString()];
        }

        $from = $input['from'] ?? $input['from_date'] ?? null;
        $to = $input['to'] ?? $input['to_date'] ?? null;
        $valid = static fn (mixed $value): ?string => is_string($value) && preg_match('/^\d{4}-\d{2}-\d{2}$/', $value) === 1 ? $value : null;

        return [$valid($from), $valid($to)];
    }
}
