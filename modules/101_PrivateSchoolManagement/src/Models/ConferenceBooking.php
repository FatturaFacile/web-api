<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;

class ConferenceBooking extends BaseSchoolModel
{
    protected $table = 'school_conference_bookings';

    protected $fillable = [
        'tenant_id',
        'slot_id',
        'student_id',
        'guardian_id',
        'status',
        'notes',
        'booked_at',
    ];

    protected $casts = [
        'booked_at' => 'datetime',
    ];

    /**
     * @return BelongsTo<ConferenceSlot, $this>
     */
    public function slot(): BelongsTo
    {
        return $this->belongsTo(ConferenceSlot::class, 'slot_id');
    }
}
