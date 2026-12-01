<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use App\Exceptions\BusinessRuleException;
use Carbon\CarbonImmutable;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingMath;
use Modules\SupplierPortal\SelfBilling\Support\SourceItem;
use Modules\SwissVat\Services\SwissVatRateCatalogService;

/**
 * The VAT rates a Swiss self-billed document may carry are the ones configured for the company: the statutory rates in
 * force on the document date (catalogue of the Swiss VAT module) and the active tax codes of the company. A line at any
 * other rate is refused instead of printing a rate the company never configured. The rates are never written here.
 */
final readonly class SwissRateGuard
{
    public function __construct(private SwissVatRateCatalogService $catalog) {}

    /**
     * @return list<string> rates in percent with two decimals, ascending
     */
    public function configuredRates(string $tenantId, CarbonImmutable $date): array
    {
        $statutory = $this->catalog->ratesForDate($date);
        $rates = [$statutory['standard'], $statutory['reduced'], $statutory['accommodation'], $statutory['zero']];

        foreach ($this->catalog->listForTenant($tenantId, $date, true) as $code) {
            $rates[] = (string) $code->rate_percent;
        }

        $rates = array_values(array_unique(array_map(SelfBillingMath::rate(...), $rates)));
        usort($rates, static fn (string $a, string $b): int => Decimal::compare($a, $b));

        return $rates;
    }

    /**
     * @param  list<SourceItem>  $items
     *
     * @throws BusinessRuleException when a line carries a rate that is not configured
     */
    public function assertConfigured(string $tenantId, CarbonImmutable $date, array $items): void
    {
        $allowed = $this->configuredRates($tenantId, $date);

        foreach ($items as $item) {
            $rate = SelfBillingMath::rate($item->vatRate);

            if (! in_array($rate, $allowed, true)) {
                throw new BusinessRuleException(__('self_billing.errors.vat_rate_not_configured', ['rate' => $rate, 'reference' => (string) $item->reference]));
            }
        }
    }
}
