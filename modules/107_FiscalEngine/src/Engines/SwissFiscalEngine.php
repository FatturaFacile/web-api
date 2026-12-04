<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Engines;

use Carbon\CarbonImmutable;
use Modules\FiscalEngine\Contracts\FiscalRuleLookupInterface;
use Modules\MultiCountryTaxEngine\Services\TaxEngineResolverService;
use Modules\SwissVat\Services\SwissVatRateCatalogService;

/**
 * Swiss strategy. The VAT rates come from the Swiss VAT rate catalog (which reads the effective-dated rule table), the tax treatment
 * of a supply from the multi-country tax engine; Switzerland has no stamp duty on invoices and the Verrechnungssteuer is a rule row.
 */
final class SwissFiscalEngine extends AbstractFiscalEngine
{
    public function __construct(
        FiscalRuleLookupInterface $rules,
        private readonly SwissVatRateCatalogService $catalog,
        private readonly TaxEngineResolverService $resolver,
    ) {
        parent::__construct($rules);
    }

    public function country(): string
    {
        return 'CH';
    }

    public function vatRates(CarbonImmutable $on): array
    {
        $rates = $this->catalog->ratesForDate($on);

        return ['standard' => $rates['standard'], 'reduced' => $rates['reduced'], 'accommodation' => $rates['accommodation'], 'zero' => $rates['zero']];
    }

    public function resolveTax(array $input): array
    {
        return $this->resolver->resolve($input + ['seller_country' => 'CH']);
    }

    public function stampDuty(string $exemptAmount, CarbonImmutable $on): array
    {
        return ['due' => false, 'amount' => '0.00', 'threshold' => null];
    }
}
