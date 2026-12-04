<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests\Concerns;

use Illuminate\Support\Facades\Gate;

/**
 * Every write of the optimization workspace (consortium, purchase drafts) is the inventory manager's.
 */
trait AuthorizesInventoryManagement
{
    public function authorize(): bool
    {
        return Gate::allows('inventory.manage');
    }
}
