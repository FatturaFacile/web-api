<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\GeneralLedger\Models\EnasarcoParameter;
use Modules\GeneralLedger\Services\Tax\Decimal;

/**
 * Generic (tenant_id null) Enasarco parameters for the years of `withholding_recipients.agent.enasarco.years`, one row
 * per year and mandate type: contribution rate (agent plus company), the agent share, the commission ceiling and the
 * annual minimum contribution. The figures come from the same configuration the agent commission and the
 * withholding-recipient modules use, so there is one source. Idempotent: a row is found by year and agent type, and a
 * tenant row is never touched.
 */
final class EnasarcoReferenceSeeder extends GlobalDataSeeder
{
    private const string Source = 'Enasarco: aliquota contributiva, massimale provvigionale e minimale (config withholding_recipients.agent.enasarco)';

    /** Mandate type of the parameters table by the key the configuration uses. */
    private const array MandateKeys = ['single_mandate' => 'mono', 'multi_mandate' => 'pluri'];

    protected function seedGlobalData(): void
    {
        $config = (array) config('withholding_recipients.agent.enasarco');
        $agentRate = (string) $config['agent_rate'];
        $companyRate = (string) $config['company_rate'];
        $total = Decimal::add($agentRate, $companyRate);
        $agentShare = Decimal::round2(Decimal::div(Decimal::mul($agentRate, '100'), $total));

        foreach ((array) $config['years'] as $year) {
            foreach (self::MandateKeys as $agentType => $key) {
                EnasarcoParameter::updateOrCreateGlobal(
                    ['year' => (int) $year, 'agent_type' => $agentType],
                    [
                        'rate_percent' => Decimal::round2($total),
                        'agent_share_percent' => $agentShare,
                        'annual_ceiling' => Decimal::round2((string) $config['ceiling'][$key]),
                        'minimum_contribution' => Decimal::round2((string) $config['annual_minimum'][$key]),
                        'source' => self::Source,
                    ],
                );
            }
        }
    }
}
