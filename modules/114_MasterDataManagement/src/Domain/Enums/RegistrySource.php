<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Enums;

enum RegistrySource: string
{
    case SwissZefixUidBfs = 'SwissZefixUidBfs';
    case ItalianBusinessRegisterCciaa = 'ItalianBusinessRegisterCciaa';
    case EuViesVat = 'EuViesVat';
}
