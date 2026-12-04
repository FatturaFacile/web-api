<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Enums;

enum RegistryQueryType: string
{
    case SwissUid = 'swiss_uid';
    case Vat = 'vat';
    case TaxCode = 'tax_code';
    case CompanyName = 'company_name';
}
