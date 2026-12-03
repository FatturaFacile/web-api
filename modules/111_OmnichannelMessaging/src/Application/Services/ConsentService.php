<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Illuminate\Pagination\LengthAwarePaginator;
use Modules\OmnichannelMessaging\Models\OmnichannelContactConsent;

/**
 * The consent register: what each phone number agreed to per channel family. A new opt-in lifts an earlier opt-out; an opt-out (STOP) removes both
 * opt-ins and blocks every later send.
 */
final class ConsentService
{
    /**
     * @return LengthAwarePaginator<int, OmnichannelContactConsent>
     */
    public function list(?string $phoneE164, ?string $contactId, int $perPage = 25): LengthAwarePaginator
    {
        $query = OmnichannelContactConsent::query();

        if ($phoneE164 !== null && $phoneE164 !== '') {
            $query->where('phone_e164', $phoneE164);
        }

        if ($contactId !== null && $contactId !== '') {
            $query->where('contact_id', $contactId);
        }

        return $query->orderByDesc('recorded_at')->paginate($perPage);
    }

    public function find(string $phoneE164, string $family): ?OmnichannelContactConsent
    {
        return OmnichannelContactConsent::query()->where('phone_e164', $phoneE164)->where('channel_type', $family)->first();
    }

    public function record(string $phoneE164, string $family, bool $utilityOptIn, bool $marketingOptIn, string $source, ?string $contactId = null): OmnichannelContactConsent
    {
        $consent = $this->find($phoneE164, $family) ?? new OmnichannelContactConsent(['phone_e164' => $phoneE164, 'channel_type' => $family]);
        $grants = $utilityOptIn || $marketingOptIn;

        $consent->fill([
            'contact_id' => $contactId ?? $consent->contact_id,
            'utility_opt_in' => $utilityOptIn,
            'marketing_opt_in' => $marketingOptIn,
            'consent_source' => $source,
            'recorded_at' => now(),
            'opted_out_at' => $grants ? null : $consent->opted_out_at,
            'opt_out_reason' => $grants ? null : $consent->opt_out_reason,
        ])->save();

        return $consent;
    }

    public function optOut(string $phoneE164, string $family, ?string $reason, string $source, ?string $contactId = null): OmnichannelContactConsent
    {
        $consent = $this->find($phoneE164, $family) ?? new OmnichannelContactConsent(['phone_e164' => $phoneE164, 'channel_type' => $family]);

        $consent->fill([
            'contact_id' => $contactId ?? $consent->contact_id,
            'utility_opt_in' => false,
            'marketing_opt_in' => false,
            'opted_out_at' => now(),
            'opt_out_reason' => $reason === null ? null : mb_substr($reason, 0, 255),
            'consent_source' => $source,
            'recorded_at' => now(),
        ])->save();

        return $consent;
    }
}
