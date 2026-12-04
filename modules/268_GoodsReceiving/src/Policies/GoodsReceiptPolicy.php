<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Policies;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Gate;
use Modules\GoodsReceiving\Enums\ReceiptStatus;
use Modules\GoodsReceiving\Models\GoodsReceipt;
use Modules\Procurement\Models\PurchaseOrder;

/**
 * Who works the goods receipts of the active company, by status and four-eyes rules. Reading is open to every member and writing to the purchasing roles
 * (module access "procurement"); the policy keeps every record inside the company and adds the rules of the workflow:
 * - posting follows the purchase order rule (the creator of the order does not receive it);
 * - a delivery held for its tolerance is authorised or refused by a buyer (role or permission goods_receiving.approve_tolerance), never by the creator of the receipt.
 */
final class GoodsReceiptPolicy
{
    /** Roles that authorise an out-of-tolerance delivery and manage the tolerance and quality-control settings. */
    private const array BUYER_ROLES = ['owner', 'admin', 'procurement_manager'];

    public function viewAny(User $user): bool
    {
        return $this->pivot($user) !== null;
    }

    public function view(User $user, GoodsReceipt $receipt): bool
    {
        return $this->pivot($user) !== null && $this->isOwn($receipt);
    }

    public function create(User $user): bool
    {
        return $this->pivot($user) !== null;
    }

    public function update(User $user, GoodsReceipt $receipt): bool
    {
        return $this->view($user, $receipt) && $receipt->status === ReceiptStatus::Draft;
    }

    public function delete(User $user, GoodsReceipt $receipt): bool
    {
        return $this->update($user, $receipt);
    }

    public function cancel(User $user, GoodsReceipt $receipt): bool
    {
        return $this->view($user, $receipt) && in_array($receipt->status, [ReceiptStatus::Draft, ReceiptStatus::PendingToleranceApproval], true);
    }

    public function post(User $user, GoodsReceipt $receipt): bool
    {
        if (! $this->update($user, $receipt)) {
            return false;
        }

        $order = $receipt->relationLoaded('purchaseOrder') ? $receipt->purchaseOrder : PurchaseOrder::query()->find($receipt->purchase_order_id);

        return $order !== null && Gate::forUser($user)->allows('receive', $order);
    }

    public function approveTolerance(User $user, GoodsReceipt $receipt): bool
    {
        return $this->view($user, $receipt)
            && $receipt->status === ReceiptStatus::PendingToleranceApproval
            && (string) $receipt->created_by !== (string) $user->getKey()
            && $this->isBuyer($user);
    }

    public function rejectTolerance(User $user, GoodsReceipt $receipt): bool
    {
        return $this->approveTolerance($user, $receipt);
    }

    public function resolveQuality(User $user, GoodsReceipt $receipt): bool
    {
        return $this->view($user, $receipt) && $receipt->status === ReceiptStatus::InQualityInspection;
    }

    public function raiseNcr(User $user, GoodsReceipt $receipt): bool
    {
        return $this->view($user, $receipt) && in_array($receipt->status, [ReceiptStatus::InQualityInspection, ReceiptStatus::Posted], true);
    }

    public function downloadVoucher(User $user, GoodsReceipt $receipt): bool
    {
        return $this->view($user, $receipt) && in_array($receipt->status, [ReceiptStatus::Posted, ReceiptStatus::InQualityInspection], true);
    }

    /**
     * Tolerance settings and quality-control protocols.
     */
    public function manageSettings(User $user): bool
    {
        return $this->isBuyer($user);
    }

    private function isOwn(GoodsReceipt $receipt): bool
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return $tenantId !== null && (string) $receipt->tenant_id === (string) $tenantId;
    }

    private function isBuyer(User $user): bool
    {
        $pivot = $this->pivot($user);

        if ($pivot === null) {
            return false;
        }

        if (in_array($pivot->role ?? null, self::BUYER_ROLES, true)) {
            return true;
        }

        $permissions = $pivot->permissions ?? [];

        while (is_string($permissions)) {
            $decoded = json_decode($permissions, true);

            if ($decoded === null) {
                return false;
            }

            $permissions = $decoded;
        }

        return is_array($permissions) && array_intersect(['*', 'goods_receiving.approve_tolerance', 'goods_receiving.*'], $permissions) !== [];
    }

    /**
     * The membership of the user in the active company, read once per request (the resources ask for every ability of every row).
     */
    private function pivot(User $user): ?object
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        if ($tenantId === null) {
            return null;
        }

        $attributes = request()->attributes;
        $key = 'goods_receiving.pivot.'.$user->getKey().'.'.$tenantId;

        if (! $attributes->has($key)) {
            $attributes->set($key, $user->tenants()->where('tenants.id', $tenantId)->first()?->pivot);
        }

        $pivot = $attributes->get($key);

        return is_object($pivot) ? $pivot : null;
    }
}
