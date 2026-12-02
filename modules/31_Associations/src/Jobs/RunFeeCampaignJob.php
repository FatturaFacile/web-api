<?php

declare(strict_types=1);

namespace Modules\Associations\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Modules\Associations\Models\FeeCampaign;
use Modules\Associations\Services\FeeCampaignService;

/**
 * Charges a large fee campaign off the request: the items were created when it was started and the progress is read from the campaign.
 */
final class RunFeeCampaignJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable;

    public int $timeout = 1800;

    public function __construct(public readonly string $tenantId, public readonly string $campaignId)
    {
        $this->afterCommit();
    }

    public function handle(TenantContext $tenantContext, FeeCampaignService $campaigns): void
    {
        $tenantContext->runWithTenant(Tenant::query()->findOrFail($this->tenantId), function () use ($campaigns): void {
            $campaigns->process(FeeCampaign::query()->findOrFail($this->campaignId));
        });
    }
}
