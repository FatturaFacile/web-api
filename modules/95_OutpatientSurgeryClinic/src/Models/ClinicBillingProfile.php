<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Identifiers of the structure for the regulatory flows (ZSR and GLN in Switzerland, structure code in Italy).
 *
 * @property string|null $zsr_number
 * @property string|null $gln
 * @property string|null $canton
 * @property string|null $structure_code
 */
final class ClinicBillingProfile extends BaseEnterpriseModel
{
    protected $table = 'clinic_billing_profiles';

    protected function casts(): array
    {
        return [
        ];
    }
}
