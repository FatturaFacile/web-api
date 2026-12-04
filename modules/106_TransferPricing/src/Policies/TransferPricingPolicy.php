<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Policies;

use App\Models\User;
use App\Policies\Concerns\ResolvesTenantMembership;
use Illuminate\Database\Eloquent\Model;
use Modules\TransferPricing\Models\AllocationRun;
use Modules\TransferPricing\Models\BenchmarkCorridor;

/**
 * Who reads and writes is decided by the module access rules (config/permissions.php, modules "responsibility_centers" and "transfer_pricing"). The policy
 * keeps every record inside the active company and adds the two sensitive actions: approving a run (it issues invoices in two companies and locks the
 * evidence) is for owners, administrators and the holders of tp_runs.approve; exporting the country file needs tp_country_file.export or write access.
 */
final class TransferPricingPolicy
{
    use ResolvesTenantMembership;

    public function viewAny(User $user): bool
    {
        return $this->isMember($user);
    }

    public function view(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isVisibleRecord($record);
    }

    public function create(User $user): bool
    {
        return $this->isMember($user);
    }

    public function update(User $user, Model $record): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($record) && ! ($record instanceof BenchmarkCorridor && $record->isGlobal());
    }

    public function delete(User $user, Model $record): bool
    {
        return $this->update($user, $record);
    }

    public function approve(User $user, AllocationRun $run): bool
    {
        return $this->isMember($user) && $this->isOwnRecord($run) && $this->hasRoleOrPermission($user, ['owner', 'admin'], ['tp_runs.approve', 'tp_runs.*', 'transfer_pricing.*']);
    }

    public function export(User $user): bool
    {
        return $this->hasRoleOrPermission($user, ['owner', 'admin', 'accountant'], ['tp_country_file.export', 'transfer_pricing.*']);
    }
}
