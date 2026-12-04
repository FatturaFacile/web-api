<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\MultiEchelonInventory\Domain\Enums\ConsortiumAllocationMethod;
use Modules\MultiEchelonInventory\Domain\Enums\ConsortiumMemberStatus;
use Modules\MultiEchelonInventory\Exceptions\OptimizationException;
use Modules\MultiEchelonInventory\Models\ConsortiumMember;
use Modules\MultiEchelonInventory\Models\ConsortiumPriceBreak;
use Modules\MultiEchelonInventory\Models\PurchasingConsortium;

/**
 * Purchasing consortia of the coordinating company: the agreement (supplier, allocation method, price breaks) and the members. A company takes part only
 * after its own acceptance: the coordinator invites it by company id and the invited company answers from its own session.
 */
final readonly class ConsortiumService
{
    public function __construct(private TenantContext $tenants) {}

    /**
     * @param  array{code: string, name: string, supplier_id?: string|null, currency?: string, allocation_method?: string, notes?: string|null}  $data
     */
    public function create(array $data, ?string $userId): PurchasingConsortium
    {
        $tenantId = $this->tenantId();

        if (PurchasingConsortium::query()->where('code', $data['code'])->exists()) {
            throw OptimizationException::refuse('consortium_code_taken', ['code' => $data['code']]);
        }

        return DB::transaction(function () use ($data, $userId, $tenantId): PurchasingConsortium {
            $consortium = PurchasingConsortium::query()->create([
                'code' => $data['code'],
                'name' => $data['name'],
                'supplier_id' => $data['supplier_id'] ?? null,
                'currency' => $data['currency'] ?? 'EUR',
                'allocation_method' => $data['allocation_method'] ?? ConsortiumAllocationMethod::Quantity->value,
                'status' => 'ACTIVE',
                'notes' => $data['notes'] ?? null,
                'created_by' => $userId,
            ]);

            // The coordinating company takes part in its own consortium: its consent is the creation.
            ConsortiumMember::query()->create([
                'consortium_id' => $consortium->id,
                'member_tenant_id' => $tenantId,
                'status' => ConsortiumMemberStatus::Accepted->value,
                'is_coordinator' => true,
                'invited_by' => $userId,
                'invited_at' => Carbon::now(),
                'consented_by' => $userId,
                'consented_at' => Carbon::now(),
                'created_by' => $userId,
            ]);

            return $consortium->load('members.memberTenant:id,name');
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(PurchasingConsortium $consortium, array $data, ?string $userId): PurchasingConsortium
    {
        $consortium->forceFill(array_merge($data, ['updated_by' => $userId]))->save();

        return $consortium->refresh();
    }

    /**
     * Replaces the price breaks of the agreement.
     *
     * @param  list<array{item_sku?: string|null, min_quantity: float|int|string, unit_price: float|int|string}>  $breaks
     * @return Collection<int, ConsortiumPriceBreak>
     */
    public function syncPriceBreaks(PurchasingConsortium $consortium, array $breaks, ?string $userId): Collection
    {
        return DB::transaction(function () use ($consortium, $breaks, $userId): Collection {
            ConsortiumPriceBreak::query()->where('consortium_id', $consortium->id)->delete();

            foreach ($breaks as $break) {
                ConsortiumPriceBreak::query()->create([
                    'consortium_id' => $consortium->id,
                    'item_sku' => $break['item_sku'] ?? null,
                    'min_quantity' => $break['min_quantity'],
                    'unit_price' => $break['unit_price'],
                    'created_by' => $userId,
                ]);
            }

            return ConsortiumPriceBreak::query()->where('consortium_id', $consortium->id)->orderBy('item_sku')->orderBy('min_quantity')->get();
        });
    }

    /**
     * Invites a company (or invites it again after it declined or withdrew).
     */
    public function invite(PurchasingConsortium $consortium, string $memberTenantId, ?float $sharePct, ?string $userId): ConsortiumMember
    {
        if (Tenant::query()->whereKey($memberTenantId)->doesntExist()) {
            throw OptimizationException::refuse('consortium_company_unknown');
        }

        $existing = ConsortiumMember::query()->where('consortium_id', $consortium->id)->where('member_tenant_id', $memberTenantId)->first();

        if ($existing !== null && in_array($existing->status, [ConsortiumMemberStatus::Invited->value, ConsortiumMemberStatus::Accepted->value], true)) {
            throw OptimizationException::refuse('consortium_member_exists', [], 409);
        }

        $attributes = [
            'status' => ConsortiumMemberStatus::Invited->value,
            'share_pct' => $sharePct,
            'invited_by' => $userId,
            'invited_at' => Carbon::now(),
            'consented_by' => null,
            'consented_at' => null,
            'withdrawn_at' => null,
        ];

        if ($existing !== null) {
            $existing->forceFill($attributes)->save();

            return $existing->refresh();
        }

        return ConsortiumMember::query()->create($attributes + [
            'consortium_id' => $consortium->id,
            'member_tenant_id' => $memberTenantId,
            'is_coordinator' => false,
            'created_by' => $userId,
        ]);
    }

    public function updateShare(ConsortiumMember $member, ?float $sharePct, ?string $userId): ConsortiumMember
    {
        $member->forceFill(['share_pct' => $sharePct, 'updated_by' => $userId])->save();

        return $member->refresh();
    }

    /**
     * Removes a member from the consortium (the coordinating company stays).
     */
    public function removeMember(ConsortiumMember $member): void
    {
        if ($member->is_coordinator) {
            throw OptimizationException::refuse('consortium_coordinator_fixed');
        }

        $member->delete();
    }

    /**
     * The invitations (and memberships) of the current company, whichever company coordinates the consortium.
     *
     * @return Collection<int, ConsortiumMember>
     */
    public function invitationsOfCurrentCompany(): Collection
    {
        return ConsortiumMember::withoutGlobalScope(TenantScope::class)
            ->where('member_tenant_id', $this->tenantId())
            ->where('is_coordinator', false)
            ->with(['consortium' => static fn ($query) => $query->withoutGlobalScope(TenantScope::class)->select('id', 'tenant_id', 'code', 'name', 'currency', 'allocation_method')])
            ->orderByDesc('invited_at')
            ->get();
    }

    /**
     * The invited company answers: accept or decline an invitation, or withdraw from a consortium it had accepted.
     */
    public function respond(string $memberId, string $decision, ?string $userId): ConsortiumMember
    {
        /** @var ConsortiumMember|null $member */
        $member = ConsortiumMember::withoutGlobalScope(TenantScope::class)
            ->whereKey($memberId)
            ->where('member_tenant_id', $this->tenantId())
            ->where('is_coordinator', false)
            ->first();

        if ($member === null) {
            throw OptimizationException::refuse('consortium_invitation_unknown', [], 404);
        }

        $current = $member->status;
        $next = match ($decision) {
            'accept' => $current === ConsortiumMemberStatus::Invited->value ? ConsortiumMemberStatus::Accepted : null,
            'decline' => $current === ConsortiumMemberStatus::Invited->value ? ConsortiumMemberStatus::Declined : null,
            'withdraw' => $current === ConsortiumMemberStatus::Accepted->value ? ConsortiumMemberStatus::Withdrawn : null,
            default => null,
        };

        if ($next === null) {
            throw OptimizationException::refuse('consortium_invitation_not_answerable', ['status' => $current], 409);
        }

        $member->forceFill([
            'status' => $next->value,
            'consented_by' => $next === ConsortiumMemberStatus::Accepted ? $userId : $member->consented_by,
            'consented_at' => $next === ConsortiumMemberStatus::Accepted ? Carbon::now() : $member->consented_at,
            'withdrawn_at' => $next === ConsortiumMemberStatus::Withdrawn ? Carbon::now() : null,
            'updated_by' => $userId,
        ])->save();

        return $member->refresh();
    }

    private function tenantId(): string
    {
        $tenantId = $this->tenants->getTenantId();

        if ($tenantId === null) {
            throw OptimizationException::refuse('consortium_company_unknown');
        }

        return $tenantId;
    }
}
