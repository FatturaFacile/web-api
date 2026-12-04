<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * @property int $max_bookings
 * @property string $status
 */
class ConferenceSlot extends BaseSchoolModel
{
    protected $table = 'school_conference_slots';

    protected $fillable = [
        'tenant_id',
        'academic_year_id',
        'teacher_id',
        'slot_date',
        'start_time',
        'end_time',
        'max_bookings',
        'location_or_link',
        'status',
    ];

    protected $casts = [
        'slot_date' => 'date',
        'max_bookings' => 'integer',
    ];

    /**
     * @return HasMany<ConferenceBooking, $this>
     */
    public function bookings(): HasMany
    {
        return $this->hasMany(ConferenceBooking::class, 'slot_id');
    }
}
