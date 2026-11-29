<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\NotaryVertical\Domain\Enums\MaritalRegime;
use Modules\NotaryVertical\Domain\Enums\PartyRole;

/**
 * Appearing party (comparente) of a deed.
 *
 * @property string $dossier_id
 * @property PartyRole $role
 * @property string $name
 * @property string|null $fiscal_code
 * @property string|null $uid
 * @property bool $is_company
 * @property string|null $civil_status
 * @property MaritalRegime $marital_regime
 * @property bool $is_pep
 */
final class DossierParty extends BaseEnterpriseModel
{
    protected $table = 'notary_dossier_parties';

    protected function casts(): array
    {
        return ['role' => PartyRole::class, 'marital_regime' => MaritalRegime::class, 'is_company' => 'boolean', 'is_pep' => 'boolean'];
    }
}
