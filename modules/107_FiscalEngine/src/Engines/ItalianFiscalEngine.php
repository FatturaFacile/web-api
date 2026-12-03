<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Engines;

use App\Services\Invoicing\Tax\FiscalRules;
use App\Support\Money;
use Carbon\CarbonImmutable;
use Modules\FiscalEngine\Contracts\FiscalRuleLookupInterface;
use Modules\FiscalEngine\Models\FiscalRule;
use Modules\MultiCountryTaxEngine\Services\TaxEngineResolverService;

/**
 * Italian strategy. The stamp duty uses the effective-dated rule rows and falls back to the rules of the invoicing service
 * (FiscalRules, configured in fiscal_it.stamp_duty) when the table has no row for the date; the withholding arithmetic is the
 * integer-cent percentage of the invoice calculator; the tax treatment of a supply comes from the multi-country tax engine.
 */
final class ItalianFiscalEngine extends AbstractFiscalEngine
{
    public function __construct(FiscalRuleLookupInterface $rules, private readonly TaxEngineResolverService $resolver)
    {
        parent::__construct($rules);
    }

    public function country(): string
    {
        return 'IT';
    }

    public function vatRates(CarbonImmutable $on): array
    {
        return $this->tableVatRates($on) ?: ['standard' => '22.00', 'reduced' => '10.00', 'super_reduced' => '5.00', 'minimum' => '4.00'];
    }

    public function resolveTax(array $input): array
    {
        return $this->resolver->resolve($input + ['seller_country' => 'IT']);
    }

    public function stampDuty(string $exemptAmount, CarbonImmutable $on): array
    {
        $cents = Money::toCents($exemptAmount);
        $threshold = $this->rule(FiscalRule::TypeStampDuty, 'invoice_threshold', $on)?->decimal(2);
        $amount = $this->rule(FiscalRule::TypeStampDuty, 'invoice_amount', $on)?->decimal(2);

        if ($threshold === null || $amount === null) {
            $due = FiscalRules::stampDutyDue($cents);

            return [
                'due' => $due,
                'amount' => $due ? Money::fromCents(FiscalRules::stampDutyAmountCents()) : '0.00',
                'threshold' => (string) config('fiscal_it.stamp_duty.threshold', '77.47'),
            ];
        }

        // Due strictly above the threshold: exactly the threshold is not subject.
        $due = $cents > Money::toCents($threshold);

        return ['due' => $due, 'amount' => $due ? Money::fromCents(Money::toCents($amount)) : '0.00', 'threshold' => $threshold];
    }
}
