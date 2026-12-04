<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\InternationalTaxEngine\Models\ExchangeRate;

/**
 * Upserts the rates of the company by day and currency; returns the number of rates stored.
 */
final readonly class ImportExchangeRatesHandler
{
    public function __construct(private TenantContext $tenantContext) {}

    public function handle(ImportExchangeRatesCommand $command): int
    {
        return DB::transaction(function () use ($command): int {
            foreach ($command->rates as $rate) {
                $currency = strtoupper($rate['currency']);
                $row = ExchangeRate::query()->where('tenant_id', $this->tenantContext->getTenantId())->whereDate('rate_date', $rate['rate_date'])->where('currency', $currency)->first();

                if ($row === null) {
                    ExchangeRate::create(['tenant_id' => $this->tenantContext->getTenantId(), 'rate_date' => $rate['rate_date'], 'currency' => $currency, 'rate_per_eur' => $rate['rate_per_eur'], 'created_by' => $command->actorUserId]);
                } else {
                    $row->forceFill(['rate_per_eur' => $rate['rate_per_eur']])->save();
                }
            }

            return count($command->rates);
        });
    }
}
