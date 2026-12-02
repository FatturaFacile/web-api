<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Domain\Enums\BuyerType;
use Modules\InternationalTaxEngine\Domain\Enums\ProductTaxGroup;
use Modules\InternationalTaxEngine\Domain\Services\EuCountries;
use Modules\InternationalTaxEngine\Domain\Services\Money;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;
use Modules\InternationalTaxEngine\Models\CompanyTaxSetting;
use Modules\InternationalTaxEngine\Models\CrossBorderTransaction;

/**
 * The two cross-border thresholds of a company, computed from the transaction ledger: EUR 10,000 of intra-Community B2C distance sales and TBE services
 * (one threshold for the whole Union, current or preceding calendar year) and CHF 100,000 of Swiss mail-order supplies by a seller outside Switzerland.
 * A voluntary election counts as exceeded. The year-to-date snapshots on the settings row feed the dashboard.
 */
final class ThresholdTracker
{
    /** Product groups that are distance sales of goods or TBE services (the supplies that count towards the thresholds). */
    private const array COUNTED_GROUPS = [ProductTaxGroup::StandardGoods->value, ProductTaxGroup::FoodBooksReduced->value, ProductTaxGroup::DigitalServicesTbe->value];

    private const array GOODS_GROUPS = [ProductTaxGroup::StandardGoods->value, ProductTaxGroup::FoodBooksReduced->value];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * The settings of the company, created from the tenant profile on first use.
     */
    public function settings(): CompanyTaxSetting
    {
        $existing = CompanyTaxSetting::query()->first();

        if ($existing !== null) {
            return $existing;
        }

        $tenant = $this->tenantContext->getTenant();
        $country = strtoupper((string) ($tenant->country ?? 'IT'));

        return CompanyTaxSetting::create([
            'tenant_id' => $this->tenantContext->getTenantId(),
            'fiscal_country' => strlen($country) === 2 ? $country : 'IT',
            'vat_identification_number' => $tenant?->vat_number,
            'oss_voluntary_opt_in' => false,
            'ch_mail_order_opt_in' => false,
        ]);
    }

    /**
     * The thresholds on a date, including a supply that is about to be recorded (EUR / CHF, minor units) so the supply that crosses the threshold already
     * falls under the regime.
     */
    public function stateOn(CarbonImmutable $date, int $pendingEurMinor = 0, int $pendingChfMinor = 0, ?bool $ossOverride = null, ?bool $mailOrderOverride = null): ThresholdState
    {
        $settings = $this->settings();
        $year = $date->year;

        $euCurrent = $this->euVolume($year, $date) + $pendingEurMinor;
        $euPrevious = $this->euVolume($year - 1, null);
        $chCurrent = $this->chVolume($year, $date) + $pendingChfMinor;
        $chPrevious = $this->chVolume($year - 1, null);

        $ossLimit = Money::toMinor(ThresholdState::OSS_THRESHOLD_EUR);
        $chLimit = Money::toMinor(ThresholdState::MAIL_ORDER_THRESHOLD_CHF);

        $ossExceeded = $settings->oss_voluntary_opt_in || $euCurrent > $ossLimit || $euPrevious > $ossLimit;
        $mailOrderExceeded = $settings->ch_mail_order_opt_in || $chCurrent > $chLimit || $chPrevious > $chLimit;

        return new ThresholdState(
            ossExceeded: $ossOverride ?? $ossExceeded,
            mailOrderExceeded: $mailOrderOverride ?? $mailOrderExceeded,
            euVolumeEur: Money::fromMinor($euCurrent),
            chVolumeChf: Money::fromMinor($chCurrent),
            ossOptIn: $settings->oss_voluntary_opt_in,
            mailOrderOptIn: $settings->ch_mail_order_opt_in,
        );
    }

    /**
     * Writes the year-to-date volumes of the ledger on the settings row.
     */
    public function refresh(CarbonImmutable $date): CompanySettingsSnapshot
    {
        $settings = $this->settings();
        $eu = $this->euVolume($date->year, $date);
        $ch = $this->chVolume($date->year, $date);

        $settings->forceFill([
            'eu_b2c_volume_eur_ytd' => Money::fromMinor($eu),
            'ch_mail_order_volume_chf_ytd' => Money::fromMinor($ch),
            'volume_year' => $date->year,
        ])->save();

        return new CompanySettingsSnapshot($eu, $ch);
    }

    /**
     * Volume of the year (EUR minor units) up to a date: B2C supplies of goods and TBE services to another Member State.
     */
    public function euVolume(int $year, ?CarbonImmutable $upTo): int
    {
        $query = CrossBorderTransaction::query()
            ->where('buyer_type', BuyerType::B2cPrivateConsumer->value)
            ->whereIn('product_tax_group', self::COUNTED_GROUPS)
            ->whereIn('ship_to_country', EuCountries::MEMBERS)
            ->whereColumn('ship_to_country', '!=', 'seller_country')
            ->where('seller_country', '!=', 'CH')
            ->whereDate('supply_date', '>=', sprintf('%04d-01-01', $year))
            ->whereDate('supply_date', '<=', $upTo?->toDateString() ?? sprintf('%04d-12-31', $year));

        return $this->sumMinor($query->pluck('net_amount_eur'));
    }

    /**
     * Volume of the year (CHF minor units) up to a date: supplies of goods into Switzerland by a seller outside Switzerland.
     */
    public function chVolume(int $year, ?CarbonImmutable $upTo): int
    {
        $query = CrossBorderTransaction::query()
            ->where('ship_to_country', 'CH')
            ->where('seller_country', '!=', 'CH')
            ->whereIn('product_tax_group', self::GOODS_GROUPS)
            ->whereDate('supply_date', '>=', sprintf('%04d-01-01', $year))
            ->whereDate('supply_date', '<=', $upTo?->toDateString() ?? sprintf('%04d-12-31', $year));

        return $this->sumMinor($query->pluck('net_amount_chf'));
    }

    /**
     * @param  iterable<mixed>  $amounts
     */
    private function sumMinor(iterable $amounts): int
    {
        $sum = 0;

        foreach ($amounts as $amount) {
            $sum += Money::toMinor((string) $amount);
        }

        return $sum;
    }
}
