<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * What a phone number agreed to on one channel family (whatsapp, telegram, sms): transactional (utility) messages, marketing, or nothing after a STOP.
 * An opt-out blocks every later send until a new opt-in is recorded.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $contact_id
 * @property string $phone_e164
 * @property string $channel_type channel family
 * @property bool $utility_opt_in
 * @property bool $marketing_opt_in
 * @property CarbonInterface|null $opted_out_at
 * @property string|null $opt_out_reason
 * @property string $consent_source
 * @property CarbonInterface $recorded_at
 */
final class OmnichannelContactConsent extends BaseEnterpriseModel
{
    protected $table = 'omni_contact_consents';

    protected function casts(): array
    {
        return [
            'utility_opt_in' => 'boolean',
            'marketing_opt_in' => 'boolean',
            'opted_out_at' => 'datetime',
            'recorded_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function contact(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'contact_id');
    }

    public function isOptedOut(): bool
    {
        return $this->opted_out_at !== null;
    }
}
