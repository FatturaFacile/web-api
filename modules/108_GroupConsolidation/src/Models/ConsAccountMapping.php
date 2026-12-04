<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\GroupConsolidation\Domain\Enums\IcTag;

/**
 * Mapping of a local account to the group chart of accounts, with the intercompany tag and the default counterparty.
 */
final class ConsAccountMapping extends BaseEnterpriseModel
{
    protected $table = 'cons_account_mappings';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'ic_tag' => IcTag::class,
        ];
    }
}
