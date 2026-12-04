<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Console;

use App\Models\Tenant;
use Illuminate\Console\Command;
use Modules\MasterDataManagement\Jobs\EnrichBusinessPartnersBatchJob;

/**
 * Queues the registry enrichment and duplicate scan of the partners of one company or of every company.
 */
final class EnrichPartnersCommand extends Command
{
    protected $signature = 'mdm:enrich-partners
        {--tenant= : Id of one company (default: every company)}
        {--no-enrich : Only scan for duplicates}
        {--no-scan : Only enrich against the registries}
        {--sync : Run in this process instead of queueing}';

    protected $description = 'Enrich the partners against the official registries and queue the duplicates found for review (Mod 145 MDM)';

    public function handle(): int
    {
        $enrich = ! $this->option('no-enrich');
        $scan = ! $this->option('no-scan');

        if (! $enrich && ! $scan) {
            $this->error('Nothing to do: --no-enrich and --no-scan exclude each other.');

            return self::INVALID;
        }

        $tenantIds = $this->option('tenant') !== null
            ? [(string) $this->option('tenant')]
            : Tenant::query()->pluck('id')->map(static fn (mixed $id): string => (string) $id)->all();

        foreach ($tenantIds as $tenantId) {
            $job = new EnrichBusinessPartnersBatchJob($tenantId, $enrich, $scan);
            $this->option('sync') ? dispatch_sync($job) : dispatch($job);
        }

        $this->info(count($tenantIds).' compan'.(count($tenantIds) === 1 ? 'y' : 'ies').($this->option('sync') ? ' processed.' : ' queued.'));

        return self::SUCCESS;
    }
}
