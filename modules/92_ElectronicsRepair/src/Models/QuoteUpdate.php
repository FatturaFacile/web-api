<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\NotifyChannel;
use Modules\ElectronicsRepair\Domain\Enums\QuoteStatus;

/**
 * A microscope finding (oxidised board, torn FPC) photographed during the repair with the extra cost it causes. The customer answers on a
 * public page reached by the single use approval token.
 *
 * @property string $ticket_id
 * @property string $photo_path
 * @property string|null $finding
 * @property string $quote_delta
 * @property string $approval_token
 * @property QuoteStatus $status
 * @property NotifyChannel|null $sent_channel
 * @property Carbon|null $sent_at
 * @property Carbon|null $expires_at
 * @property Carbon|null $responded_at
 * @property string|null $responded_ip
 */
final class QuoteUpdate extends BaseEnterpriseModel
{
    protected $table = 'erepair_microscope_quote_photos';

    /** @var list<string> */
    protected $hidden = ['approval_token'];

    protected function casts(): array
    {
        return [
            'quote_delta' => 'decimal:2',
            'status' => QuoteStatus::class,
            'sent_channel' => NotifyChannel::class,
            'sent_at' => 'datetime',
            'expires_at' => 'datetime',
            'responded_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<RepairTicket, $this>
     */
    public function ticket(): BelongsTo
    {
        return $this->belongsTo(RepairTicket::class, 'ticket_id');
    }

    public function isExpired(): bool
    {
        return $this->expires_at !== null && $this->expires_at->isPast();
    }
}
