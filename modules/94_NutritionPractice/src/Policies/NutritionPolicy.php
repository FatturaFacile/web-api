<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;
use Modules\NutritionPractice\Models\NutritionRecord;

/**
 * Who reads and writes the practice data is decided by the module access rules (config/permissions.php, modules "nutrition" and "nutrition_patient").
 * The policy keeps every record inside the active company and limits the patient app: a member who is not a practitioner only reaches the record
 * that is linked to the own user (`patient_user_id`).
 */
final class NutritionPolicy
{
    use ResolvesTenantMembership;

    /** Roles that work the records of every patient. */
    private const array PRACTITIONER_ROLES = ['owner', 'admin', 'accountant', 'operations_manager'];

    public function viewAny(User $user): bool
    {
        return $this->isMember($user);
    }

    public function view(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }

    public function create(User $user): bool
    {
        return $this->isMember($user);
    }

    public function update(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }

    public function delete(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record);
    }

    /**
     * Patient app: practitioners reach every patient, a patient only the own record.
     */
    public function patientApp(User $user, NutritionRecord $record): bool
    {
        if (! $this->isMember($user) || ! $this->isOwnRecord($record)) {
            return false;
        }

        return $this->hasRoleOrPermission($user, self::PRACTITIONER_ROLES, ['nutrition.*', 'nutrition.write'])
            || ($record->patient_user_id !== null && (string) $record->patient_user_id === (string) $user->getKey());
    }
}
