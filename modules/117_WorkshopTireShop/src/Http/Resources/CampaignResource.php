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
 * @property CampaignRun|CampaignDispatch $resource
 */
final class CampaignResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $item = $this->resource;

        if ($item instanceof CampaignDispatch) {
            return [
                'id' => $item->id, 'campaign_run_id' => $item->campaign_run_id, 'vehicle_id' => $item->vehicle_id, 'deposit_id' => $item->deposit_id,
                'customer_id' => $item->customer_id, 'kind' => $item->kind->value, 'window_days' => $item->window_days, 'period' => $item->period,
                'channel' => $item->channel?->value, 'status' => $item->status->value, 'sent_at' => $item->sent_at?->toIso8601String(),
                'booking_link' => $item->booking_link, 'error' => $item->error,
            ];
        }

        return [
            'id' => $item->id, 'run_date' => $item->run_date->toDateString(), 'trigger' => $item->trigger, 'dry_run' => $item->dry_run,
            'candidates_count' => $item->candidates_count, 'dispatched_count' => $item->dispatched_count, 'skipped_count' => $item->skipped_count,
            'failed_count' => $item->failed_count, 'started_at' => $item->started_at->toIso8601String(), 'finished_at' => $item->finished_at?->toIso8601String(),
        ];
    }
}
