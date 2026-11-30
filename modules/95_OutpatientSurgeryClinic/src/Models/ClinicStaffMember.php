<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\OutpatientSurgeryClinic\Domain\Enums\StaffRole;

/**
 * Member of the surgical team (surgeon, assistant, anaesthesiologist, scrub nurse, nurse).
 *
 * @property string|null $user_id
 * @property string $name
 * @property StaffRole $role
 * @property string|null $license_number
 * @property string|null $email
 * @property bool $is_active
 */
final class ClinicStaffMember extends BaseEnterpriseModel
{
    protected $table = 'clinic_staff_members';

    protected function casts(): array
    {
        return [
            'role' => StaffRole::class,
            'is_active' => 'boolean',
        ];
    }
}
