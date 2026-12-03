<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

enum LinkedEntityType: string
{
    case Customer = 'customer';
    case Supplier = 'supplier';
    case Employee = 'employee';
    case LegalCase = 'legal_case';
    case Project = 'project';

    public function column(): string
    {
        return match ($this) {
            self::Customer => 'customer_id',
            self::Supplier => 'supplier_id',
            self::Employee => 'employee_id',
            self::LegalCase => 'legal_case_id',
            self::Project => 'project_id',
        };
    }
}
