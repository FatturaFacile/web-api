<?php

declare(strict_types=1);

namespace App\Services\Invoicing\Tax;

use App\Exceptions\FiscalRuleException;
use App\Models\EnasarcoAnnualLimit;
use App\Models\Invoice;
use App\Services\Tenancy\TenantContext;
use App\Support\Money;
use Modules\GeneralLedger\Models\EnasarcoParameter;
use Modules\GeneralLedger\Services\Tax\Decimal;

/**
 * ENASARCO figures for an agent (the tenant) towards one principal (the invoiced contact) in a calendar year:
 * yearly rate and ceiling, commissions already invoiced, remaining ceiling and the year-end minimum shortfall.
 */
class EnasarcoService
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * Rate, annual minimum and commission ceiling of a year, for the mandate type of the agent (the tenant setting
     * `enasarco_agent_type` when not given, multi-mandate otherwise: the lower ceiling and minimum).
     *
     * Order: an explicit tenant override of the year (`enasarco_annual_limits`), then the parameters table
     * (`enasarco_parameters`, tenant row before generic, latest year not after the one asked), then a generic override of
     * the year, then the reference configuration (latest configured year not after the one asked). A year after the last
     * configured one keeps its figures; a year before the first one is rejected.
     *
     * @return array{rate: string, annual_minimum: string, annual_maximum_commission: string}
     *
     * @throws FiscalRuleException when no figure exists for the year or any earlier one
     */
    public function limitsFor(int $year, ?string $agentType = null): array
    {
        $rows = EnasarcoAnnualLimit::query()->where('year', $year)->get();
        $tenantRow = $rows->first(fn (EnasarcoAnnualLimit $limit): bool => $limit->tenant_id !== null);

        if ($tenantRow !== null) {
            return $this->fromLimit($tenantRow);
        }

        $tenant = $this->tenantContext->getTenant();
        $agentType ??= (string) ($tenant?->settings['enasarco_agent_type'] ?? 'multi_mandate');

        $parameter = $this->tenantContext->getTenantId() !== null
            ? EnasarcoParameter::latestNotAfter((string) $this->tenantContext->getTenantId(), $year, $agentType)
            : null;

        if ($parameter !== null) {
            return [
                // The withheld share of the invoice: the agent part of the total contribution rate.
                'rate' => Decimal::round2(Decimal::div(Decimal::mul((string) $parameter->rate_percent, (string) $parameter->agent_share_percent), '100')),
                'annual_minimum' => (string) $parameter->minimum_contribution,
                'annual_maximum_commission' => (string) $parameter->annual_ceiling,
            ];
        }

        $shared = $rows->first();

        if ($shared !== null) {
            return $this->fromLimit($shared);
        }

        return $this->fromConfiguration($year, $agentType);
    }

    /**
     * @return array{rate: string, annual_minimum: string, annual_maximum_commission: string}
     */
    private function fromLimit(EnasarcoAnnualLimit $row): array
    {
        return [
            'rate' => (string) $row->rate,
            'annual_minimum' => (string) $row->annual_minimum,
            'annual_maximum_commission' => (string) $row->annual_maximum_commission,
        ];
    }

    /**
     * @return array{rate: string, annual_minimum: string, annual_maximum_commission: string}
     */
    private function fromConfiguration(int $year, string $agentType): array
    {
        $reference = (array) config('withholding_recipients.agent.enasarco');
        $years = array_filter(array_map('intval', (array) ($reference['years'] ?? [])), fn (int $configured): bool => $configured <= $year);
        $key = $agentType === 'single_mandate' ? 'mono' : 'pluri';

        if ($years === [] || ! isset($reference['agent_rate'], $reference['ceiling'][$key], $reference['annual_minimum'][$key])) {
            throw new FiscalRuleException('enasarco_rate_not_configured', 'enasarco', ['year' => $year]);
        }

        return [
            'rate' => Decimal::round2((string) $reference['agent_rate']),
            'annual_minimum' => Decimal::round2((string) $reference['annual_minimum'][$key]),
            'annual_maximum_commission' => Decimal::round2((string) $reference['ceiling'][$key]),
        ];
    }

    /**
     * Commissions subject to ENASARCO already invoiced to the contact in the year, in cents (credit notes subtract).
     */
    public function ytdCommissionsCents(string $contactId, int $year, ?string $excludeInvoiceId = null): int
    {
        return $this->sumForYear($contactId, $year, 'enasarco_commissions', $excludeInvoiceId);
    }

    /**
     * ENASARCO contributions already withheld for the contact in the year, in cents (credit notes subtract).
     */
    public function ytdContributionsCents(string $contactId, int $year): int
    {
        return $this->sumForYear($contactId, $year, 'enasarco_amount');
    }

    /**
     * Settings for a new invoice to the contact dated in `$year`.
     *
     * @param  string|int|float|null  $rateOverride  explicit rate from the request, if any
     */
    public function settingsFor(string $contactId, int $year, string|int|float|null $rateOverride = null, ?string $reason = null): EnasarcoSettings
    {
        $limits = $this->limitsFor($year);

        return new EnasarcoSettings(
            rate: $rateOverride !== null ? Money::fromScaled(Money::toScaled($rateOverride, 2), 2) : $limits['rate'],
            annualMaximumCommission: $limits['annual_maximum_commission'],
            ytdCommissions: Money::fromCents($this->ytdCommissionsCents($contactId, $year)),
            reason: $reason ?? (string) config('italian_tax.enasarco.default_reason', 'R'),
            annualMinimumContribution: $limits['annual_minimum'],
            ytdContribution: Money::fromCents($this->ytdContributionsCents($contactId, $year)),
        );
    }

    /**
     * Yearly status for the contact: commissions, ceiling, minimum and shortfall (decimal strings).
     *
     * @return array{contact_id: string, year: int, rate: string, ytd_commissions: string, annual_maximum: string, remaining_cap: string, annual_minimum: string, ytd_contributions: string, shortfall: string}
     */
    public function status(string $contactId, int $year): array
    {
        $limits = $this->limitsFor($year);
        $commissions = $this->ytdCommissionsCents($contactId, $year);
        $contributions = $this->ytdContributionsCents($contactId, $year);
        $maximum = Money::toCents($limits['annual_maximum_commission']);
        $minimum = Money::toCents($limits['annual_minimum']);

        return [
            'contact_id' => $contactId,
            'year' => $year,
            'rate' => $limits['rate'],
            'ytd_commissions' => Money::fromCents($commissions),
            'annual_maximum' => Money::fromCents($maximum),
            'remaining_cap' => Money::fromCents(max(0, $maximum - $commissions)),
            'annual_minimum' => Money::fromCents($minimum),
            'ytd_contributions' => Money::fromCents($contributions),
            'shortfall' => Money::fromCents(max(0, $minimum - $contributions)),
        ];
    }

    private function sumForYear(string $contactId, int $year, string $column, ?string $excludeInvoiceId = null): int
    {
        if ($contactId === '') {
            return 0;
        }

        $invoices = Invoice::query()
            ->where('contact_id', $contactId)
            ->whereDate('date', '>=', sprintf('%04d-01-01', $year))
            ->whereDate('date', '<=', sprintf('%04d-12-31', $year))
            ->where(function ($query) use ($column): void {
                $query->whereNotNull($column);
                if ($column === 'enasarco_commissions') {
                    $query->orWhereNotNull('enasarco_base');
                }
            })
            ->when($excludeInvoiceId !== null, fn ($query) => $query->whereKeyNot($excludeInvoiceId))
            ->get($column === 'enasarco_commissions' ? ['id', 'invoice_type', 'enasarco_commissions', 'enasarco_base'] : ['id', 'invoice_type', $column]);

        $total = 0;

        foreach ($invoices as $invoice) {
            $raw = $invoice->getAttribute($column);
            if ($raw === null && $column === 'enasarco_commissions') {
                $raw = $invoice->getAttribute('enasarco_base');
            }
            $amount = Money::toCents((string) ($raw ?? '0'));
            $total += $invoice->invoice_type === 'credit_note' ? -$amount : $amount;
        }

        return $total;
    }
}
