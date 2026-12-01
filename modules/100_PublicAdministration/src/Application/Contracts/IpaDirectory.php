<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Contracts;

use Modules\PublicAdministration\Domain\Exceptions\IpaDirectoryUnavailable;

/**
 * The online directory of the IPA registry (indicepa.gov.it open data), queried by Codice Univoco Ufficio.
 */
interface IpaDirectory
{
    /**
     * @return array{office_code: string, office_name: ?string, administration_code: ?string, administration_name: ?string, fiscal_code: ?string, city: ?string, province: ?string, pec: ?string, status: string, e_invoicing_active: bool, split_payment_applicable: ?bool, is_healthcare: bool}|null null when the registry does not know the code
     *
     * @throws IpaDirectoryUnavailable
     */
    public function find(string $officeCode): ?array;
}
