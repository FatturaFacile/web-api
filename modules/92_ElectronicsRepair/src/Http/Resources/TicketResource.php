<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Models\RepairTicket;

/**
 * A repair ticket for the staff screens. The PIN, the pattern and the signature image are never part of it: only whether credentials are
 * still held and when they were wiped.
 *
 * @mixin RepairTicket
 */
final class TicketResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'ticket_number' => $this->ticket_number,
            'tracking_token' => $this->tracking_token,
            'contact_id' => $this->contact_id,
            'customer_name' => $this->customer_name,
            'customer_phone' => $this->customer_phone,
            'customer_email' => $this->customer_email,
            'customer_locale' => $this->customer_locale,
            'notify_channel' => $this->notify_channel->value,
            'device_type' => $this->device_type->value,
            'device_brand' => $this->device_brand,
            'device_model' => $this->device_model,
            'imei_or_serial' => $this->imei_or_serial,
            'imei_valid' => $this->imei_valid,
            'fmi_status' => $this->fmi_status->value,
            'damage_type' => $this->damage_type->value,
            'problem_description' => $this->problem_description,
            'liquid_damage_no_warranty' => $this->liquid_damage_no_warranty,
            'untestable_on_intake_blank_screen' => $this->untestable_on_intake_blank_screen,
            'credentials_held' => $this->hasStoredCredentials(),
            'auto_wipe_on_pickup' => $this->auto_wipe_on_pickup,
            'passcode_wiped_at' => $this->passcode_wiped_at?->toIso8601String(),
            'esd_tray_number' => $this->esd_tray_number,
            'loaner_device_id' => $this->loaner_device_id,
            'loaner_label' => $this->whenLoaded('loaner', fn () => $this->loaner?->label),
            'promised_minutes' => $this->promised_minutes,
            'estimated_completion_at' => $this->estimated_completion_at?->toIso8601String(),
            'seconds_remaining' => $this->estimated_completion_at === null || ! $this->status->isOnBench() ? null : (int) Carbon::now()->diffInSeconds($this->estimated_completion_at, false),
            'status' => $this->status->value,
            'quoted_amount' => $this->quoted_amount,
            'extra_quote_amount' => $this->extra_quote_amount,
            'total_due' => $this->totalDue(),
            'currency' => $this->currency,
            'b2b_dealer_account_id' => $this->b2b_dealer_account_id,
            'invoice_id' => $this->invoice_id,
            'intake_at' => $this->intake_at?->toIso8601String(),
            'ready_at' => $this->ready_at?->toIso8601String(),
            'delivered_at' => $this->delivered_at?->toIso8601String(),
            'checklists' => ChecklistResource::collection($this->whenLoaded('checklists')),
            'parts' => TicketPartResource::collection($this->whenLoaded('parts')),
            'quote_updates' => QuoteUpdateResource::collection($this->whenLoaded('quoteUpdates')),
        ];
    }
}
