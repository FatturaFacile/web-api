<?php

declare(strict_types=1);

namespace App\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;

/**
 * One sign-in waiting for the approval of the user on a mobile device (Mod 114). Not tenant scoped: it exists before
 * the access is opened, and is named by the challenge token of the login.
 *
 * @property string $id
 * @property string $user_id
 * @property string|null $tenant_id
 * @property string $challenge_hash
 * @property int $match_number
 * @property string $status
 * @property int $failed_attempts
 * @property Carbon $expires_at
 * @property Carbon|null $decided_at
 * @property Carbon|null $consumed_at
 */
class PushApprovalRequest extends Model
{
    use HasUuids;

    public const STATUS_PENDING = 'pending';

    public const STATUS_APPROVED = 'approved';

    public const STATUS_DENIED = 'denied';

    protected $guarded = ['id'];

    protected function casts(): array
    {
        return [
            'match_number' => 'integer',
            'failed_attempts' => 'integer',
            'expires_at' => 'datetime',
            'decided_at' => 'datetime',
            'consumed_at' => 'datetime',
        ];
    }

    public function isExpired(): bool
    {
        return $this->expires_at->isPast();
    }
}
