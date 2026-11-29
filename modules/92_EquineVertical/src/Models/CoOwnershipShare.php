<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Share of a horse owned by a syndicate member; the active shares of a horse total 100.0000 %.
 *
 * @property string $equine_patient_dossier_id
 * @property string $owner_customer_id
 * @property string $ownership_percentage
 * @property bool $is_syndicate_manager
 * @property Carbon $valid_from
 * @property Carbon|null $valid_to
 */
final class CoOwnershipShare extends BaseEnterpriseModel
{
    protected $table = 'equine_coownership_shares';

    protected function casts(): array
    {
        return [
            'ownership_percentage' => 'decimal:4',
            'is_syndicate_manager' => 'boolean',
            'valid_from' => 'date:Y-m-d',
            'valid_to' => 'date:Y-m-d',
        ];
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function owner(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'owner_customer_id');
    }

    /**
     * @return BelongsTo<PatientDossier, $this>
     */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(PatientDossier::class, 'equine_patient_dossier_id');
    }
}
