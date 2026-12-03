<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * Environmental (CONAI) status of a customer or partner.
 *
 * @property string $contact_id
 * @property string $conai_status
 * @property string $exemption_plafond_percentage
 * @property string|null $exemption_protocol_reference
 * @property Carbon|null $exemption_valid_until
 * @property string|null $display_mode
 */
final class PartnerEnvironmentalProfile extends BaseEnterpriseModel
{
    protected $table = 'partner_environmental_profiles';

    protected function casts(): array
    {
        return [
            'exemption_plafond_percentage' => 'decimal:2',
            'exemption_valid_until' => 'date',
        ];
    }
}
