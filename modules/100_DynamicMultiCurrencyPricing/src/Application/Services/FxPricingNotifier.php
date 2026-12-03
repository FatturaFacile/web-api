<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\Notification;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorBreachProposal;
use Modules\DynamicMultiCurrencyPricing\Notifications\FxCorridorBreachNotification;

/**
 * Notifies the commercial managers and directors of the active company (the roles of `fx_pricing.notify_roles`).
 */
final class FxPricingNotifier
{
    public function __construct(private readonly TenantContext $tenants) {}

    public function breach(CurrencyPriceList $list, FxCorridorBreachProposal $proposal): void
    {
        $recipients = $this->managers();

        if ($recipients->isEmpty()) {
            return;
        }

        Notification::send($recipients, new FxCorridorBreachNotification((string) $list->id, (string) $proposal->id, [
            'code' => (string) $list->code,
            'pair' => $list->base_currency->value.'/'.$list->target_currency->value,
            'reference' => (string) $proposal->reference_rate,
            'spot' => (string) $proposal->detected_spot_rate,
            'deviation' => (string) $proposal->deviation_pct,
            'days' => (string) $proposal->breach_days,
        ]));
    }

    /**
     * @return Collection<int, User>
     */
    private function managers(): Collection
    {
        $tenantId = $this->tenants->getTenantId();

        if ($tenantId === null) {
            return collect();
        }

        return User::query()
            ->whereHas('tenants', static fn ($query) => $query
                ->where('tenants.id', $tenantId)
                ->whereIn('tenant_user.role', (array) config('fx_pricing.notify_roles', ['owner', 'admin', 'sales_manager'])))
            ->get();
    }
}
