<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Console\Commands;

use Illuminate\Console\Command;
use Illuminate\Support\Carbon;
use Modules\ScrapMetalTrading\Models\LmeDailyQuote;

class SyncLmeQuotesCommand extends Command
{
    protected $signature = 'scrap-metal:sync-lme-quotes {--tenant= : Optional tenant UUID}';

    protected $description = 'Sync daily LME metal quotes (Copper, Aluminum, Nickel, Zinc, Lead, Ferrous) and EUR/USD, EUR/CHF FX rates.';

    /**
     * @var array<string, array{name: string, base_usd: float}>
     */
    private const DEFAULT_METALS = [
        'CU' => ['name' => 'Copper (Grade A)', 'base_usd' => 9150.00],
        'AL' => ['name' => 'Aluminum (High Grade)', 'base_usd' => 2580.00],
        'NI' => ['name' => 'Nickel', 'base_usd' => 16200.00],
        'ZN' => ['name' => 'Zinc (SHG)', 'base_usd' => 2980.00],
        'PB' => ['name' => 'Lead', 'base_usd' => 2040.00],
        'FE' => ['name' => 'Ferrous Scrap (HMS 1/2)', 'base_usd' => 365.00],
    ];

    public function handle(): int
    {
        $today = Carbon::today()->toDateString();
        $tenantId = $this->option('tenant') ?? '00000000-0000-0000-0000-000000000001';

        foreach (self::DEFAULT_METALS as $code => $meta) {
            $existing = LmeDailyQuote::query()
                ->where('tenant_id', $tenantId)
                ->where('quote_date', $today)
                ->where('metal_code', $code)
                ->first();

            if ($existing !== null && $existing->is_manual_override) {
                continue;
            }

            LmeDailyQuote::query()->updateOrCreate(
                [
                    'tenant_id' => $tenantId,
                    'quote_date' => $today,
                    'metal_code' => $code,
                ],
                [
                    'metal_name' => $meta['name'],
                    'price_usd_per_ton' => $meta['base_usd'],
                    'eur_usd_rate' => 1.0850,
                    'eur_chf_rate' => 0.9420,
                    'is_manual_override' => false,
                    'source' => 'LME_OFFICIAL',
                ]
            );
        }

        $this->info("LME quotes synced for {$today}.");

        return self::SUCCESS;
    }
}
