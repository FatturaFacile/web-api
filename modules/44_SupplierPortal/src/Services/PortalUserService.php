<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\PortalUserRole;
use Modules\SupplierPortal\Enums\PortalUserStatus;
use Modules\SupplierPortal\Exceptions\SupplierQualificationException;
use Modules\SupplierPortal\Mail\SupplierPortalLoginMail;
use Modules\SupplierPortal\Models\SupplierPortalUser;

/**
 * The users of a supplier organisation on the portal: invited by the purchasing staff (backoffice) or by an owner or
 * administrator of the organisation itself, suspended and reactivated. An invitation mails the one-time code and magic
 * link of the first login. An organisation always keeps one active owner; only an owner manages owners.
 */
final readonly class PortalUserService
{
    public function __construct(private PortalAuthService $auth, private SupplierPortalLedger $ledger) {}

    /**
     * @return Collection<int, SupplierPortalUser>
     */
    public function listFor(string $supplierId): Collection
    {
        return SupplierPortalUser::query()->where('supplier_id', $supplierId)->orderBy('name')->get();
    }

    /**
     * Invites a person of the supplier. $actor is the portal user who invites (organisation side) or null (the purchasing
     * staff, whose id is $internalUserId).
     *
     * @throws SupplierQualificationException
     */
    public function invite(Supplier $supplier, string $name, string $email, PortalUserRole $role, ?string $locale, ?SupplierPortalUser $actor, ?string $internalUserId, ?string $ip): SupplierPortalUser
    {
        $email = Str::lower(trim($email));

        if ($actor !== null && $role === PortalUserRole::Owner && $actor->roleEnum() !== PortalUserRole::Owner) {
            throw SupplierQualificationException::forbidden('only_owner_manages_owners');
        }

        if (SupplierPortalUser::query()->where('supplier_id', $supplier->id)->where('email', $email)->exists()) {
            throw SupplierQualificationException::conflict('portal_user_exists');
        }

        $user = DB::transaction(function () use ($supplier, $name, $email, $role, $locale, $actor, $internalUserId): SupplierPortalUser {
            $user = SupplierPortalUser::create([
                'tenant_id' => $supplier->tenant_id,
                'supplier_id' => $supplier->id,
                'name' => $name,
                'email' => $email,
                'org_role' => $role->value,
                'status' => PortalUserStatus::Invited->value,
                'locale' => $locale,
                'invited_by_user_id' => $internalUserId,
                'invited_by_portal_user_id' => $actor?->id,
                'invited_at' => now(),
            ]);

            $this->ledger->record('SUPPLIER_PORTAL_USER_INVITED', $user, ['supplier_id' => $supplier->id, 'role' => $role->value]);

            return $user;
        });

        $this->auth->issueLoginChallenge($user, SupplierPortalLoginMail::Invitation, $ip, null, false);

        return $user;
    }

    /**
     * The owner account created by the invitation of a supplier to the portal: reuses the user with that email, otherwise
     * creates it, and mails the one-time login to it.
     */
    public function inviteOwner(Supplier $supplier, string $email, string $name, ?string $internalUserId, ?string $ip): SupplierPortalUser
    {
        $existing = SupplierPortalUser::query()->where('supplier_id', $supplier->id)->where('email', Str::lower(trim($email)))->first();

        if ($existing === null) {
            return $this->invite($supplier, $name, $email, PortalUserRole::Owner, null, null, $internalUserId, $ip);
        }

        if ($existing->statusEnum() !== PortalUserStatus::Suspended) {
            $this->auth->issueLoginChallenge($existing, SupplierPortalLoginMail::Invitation, $ip, null, false);
        }

        return $existing;
    }

    /**
     * @throws SupplierQualificationException
     */
    public function resendInvitation(SupplierPortalUser $user, ?string $ip): void
    {
        if ($user->statusEnum() !== PortalUserStatus::Invited) {
            throw SupplierQualificationException::conflict('portal_user_not_invited');
        }

        $this->auth->issueLoginChallenge($user, SupplierPortalLoginMail::Invitation, $ip, null, false);
    }

    /**
     * Changes name, role and language of a user of the organisation.
     *
     * @param  array{name?: string, org_role?: string, locale?: ?string}  $data
     *
     * @throws SupplierQualificationException
     */
    public function update(SupplierPortalUser $user, array $data, ?SupplierPortalUser $actor): SupplierPortalUser
    {
        $this->assertCanManage($user, $actor);

        if (isset($data['org_role'])) {
            $role = PortalUserRole::from($data['org_role']);

            if ($actor !== null && $role === PortalUserRole::Owner && $actor->roleEnum() !== PortalUserRole::Owner) {
                throw SupplierQualificationException::forbidden('only_owner_manages_owners');
            }

            if ($actor !== null && $user->roleEnum() === PortalUserRole::Owner && $role !== PortalUserRole::Owner) {
                $this->assertAnotherOwner($user);
            }
        }

        $user->update($data);
        $this->ledger->record('SUPPLIER_PORTAL_USER_UPDATED', $user, ['supplier_id' => $user->supplier_id, 'role' => $user->org_role]);

        return $user;
    }

    /**
     * Suspends a user: the sessions end at once and no code is sent any more.
     *
     * @throws SupplierQualificationException
     */
    public function suspend(SupplierPortalUser $user, ?SupplierPortalUser $actor): SupplierPortalUser
    {
        $this->assertCanManage($user, $actor);

        if ($actor !== null && $actor->id === $user->id) {
            throw SupplierQualificationException::conflict('cannot_suspend_yourself');
        }

        if ($user->statusEnum() === PortalUserStatus::Suspended) {
            throw SupplierQualificationException::conflict('portal_user_already_suspended');
        }

        if ($actor !== null && $user->roleEnum() === PortalUserRole::Owner) {
            $this->assertAnotherOwner($user);
        }

        DB::transaction(function () use ($user): void {
            $user->update(['status' => PortalUserStatus::Suspended->value, 'suspended_at' => now()]);
            $this->ledger->record('SUPPLIER_PORTAL_USER_SUSPENDED', $user, ['supplier_id' => $user->supplier_id]);
        });

        $this->auth->revokeSessions($user);

        return $user;
    }

    /**
     * @throws SupplierQualificationException
     */
    public function reactivate(SupplierPortalUser $user, ?SupplierPortalUser $actor): SupplierPortalUser
    {
        $this->assertCanManage($user, $actor);

        if ($user->statusEnum() !== PortalUserStatus::Suspended) {
            throw SupplierQualificationException::conflict('portal_user_not_suspended');
        }

        $user->update(['status' => $user->last_login_at === null ? PortalUserStatus::Invited->value : PortalUserStatus::Active->value, 'suspended_at' => null]);
        $this->ledger->record('SUPPLIER_PORTAL_USER_REACTIVATED', $user, ['supplier_id' => $user->supplier_id]);

        return $user;
    }

    /**
     * The organisation side may only manage the users of its own supplier, and only an owner manages owners.
     *
     * @throws SupplierQualificationException
     */
    private function assertCanManage(SupplierPortalUser $user, ?SupplierPortalUser $actor): void
    {
        if ($actor === null) {
            return;
        }

        if ($actor->supplier_id !== $user->supplier_id || ! $actor->managesUsers()) {
            throw SupplierQualificationException::forbidden('portal_user_admin_required');
        }

        if ($user->roleEnum() === PortalUserRole::Owner && $actor->roleEnum() !== PortalUserRole::Owner) {
            throw SupplierQualificationException::forbidden('only_owner_manages_owners');
        }
    }

    /**
     * @throws SupplierQualificationException
     */
    private function assertAnotherOwner(SupplierPortalUser $user): void
    {
        $others = SupplierPortalUser::query()
            ->where('supplier_id', $user->supplier_id)
            ->where('org_role', PortalUserRole::Owner->value)
            ->where('status', '!=', PortalUserStatus::Suspended->value)
            ->whereKeyNot($user->id)
            ->exists();

        if (! $others) {
            throw SupplierQualificationException::conflict('last_owner');
        }
    }
}
