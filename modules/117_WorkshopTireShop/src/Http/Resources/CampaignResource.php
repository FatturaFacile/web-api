<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\WorkshopTireShop\Models\CampaignDispatch;
use Modules\WorkshopTireShop\Models\CampaignRun;

/**
 * A campaign run or one dispatch of a run.
 *
 * @mixin CampaignRun|CampaignDispatch
 */
final class CampaignResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        if ($this->resource instanceof CampaignDispatch) {
            return [
                'id' => $this->id, 'campaign_run_id' => $this->campaign_run_id, 'vehicle_id' => $this->vehicle_id, 'deposit_id' => $this->deposit_id,
                'customer_id' => $this->customer_id, 'kind' => $this->kind->value, 'window_days' => $this->window_days, 'period' => $this->period,
                'channel' => $this->channel?->value, 'status' => $this->status->value, 'sent_at' => $this->sent_at?->toIso8601String(),
                'booking_link' => $this->booking_link, 'error' => $this->error,
            ];
        }

        return [
            'id' => $this->id, 'run_date' => $this->run_date->toDateString(), 'trigger' => $this->trigger, 'dry_run' => $this->dry_run,
            'candidates_count' => $this->candidates_count, 'dispatched_count' => $this->dispatched_count, 'skipped_count' => $this->skipped_count,
            'failed_count' => $this->failed_count, 'started_at' => $this->started_at->toIso8601String(), 'finished_at' => $this->finished_at?->toIso8601String(),
        ];
    }
}
