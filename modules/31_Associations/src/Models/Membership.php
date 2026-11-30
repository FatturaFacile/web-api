<?php

declare(strict_types=1);

namespace Modules\Associations\Models;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Associations\Enums\MembershipStatus;

/**
 * The membership of a person in a year. A renewal is a new row of the next year with the same card number.
 *
 * @property string $id
 * @property MembershipStatus $status
 * @property ?string $card_number
 * @property string $member_id
 * @property string $membership_type_id
 * @property Carbon|CarbonImmutable|null $issued_on
 * @property-read Member $member
 * @property-read AssociativeYear $year
 * @property-read MembershipType $membershipType
 */
final class Membership extends AssociationRecord
{
    protected $table = 'assoc_memberships';

    protected function casts(): array
    {
        return [
            'status' => MembershipStatus::class,
            'issued_on' => 'date',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'ceased_on' => 'date',
            'card_sequence' => 'integer',
        ];
    }

    public function member(): BelongsTo
    {
        return $this->belongsTo(Member::class, 'member_id');
    }

    public function year(): BelongsTo
    {
        return $this->belongsTo(AssociativeYear::class, 'year_id');
    }

    public function membershipType(): BelongsTo
    {
        return $this->belongsTo(MembershipType::class, 'membership_type_id');
    }
}
