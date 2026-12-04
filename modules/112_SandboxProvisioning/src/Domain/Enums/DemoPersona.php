<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Domain\Enums;

/**
 * The roles an evaluator can play inside a sandbox. The membership role is one of the roles of config/permissions.php, so the module access gates
 * of the whole ERP apply to every persona exactly as they do to a real user.
 */
enum DemoPersona: string
{
    case Ceo = 'CEO';
    case Cfo = 'CFO';
    case SalesAgent = 'SalesAgent';
    case WarehouseManager = 'WarehouseManager';
    case HrManager = 'HRManager';
    case ExternalAccountant = 'ExternalAccountant';
    case Employee = 'Employee';

    /**
     * Role of the membership of the persona in the sandbox tenant.
     */
    public function role(): string
    {
        return match ($this) {
            self::Ceo => 'owner',
            self::Cfo => 'accountant',
            self::SalesAgent => 'sales',
            self::WarehouseManager => 'warehouse',
            self::HrManager => 'hr',
            self::ExternalAccountant => 'external_fiduciary',
            self::Employee => 'member',
        };
    }

    /**
     * Name of the icon of the persona switcher (an NG-ZORRO icon).
     */
    public function icon(): string
    {
        return match ($this) {
            self::Ceo => 'crown',
            self::Cfo => 'bank',
            self::SalesAgent => 'shopping',
            self::WarehouseManager => 'inbox',
            self::HrManager => 'team',
            self::ExternalAccountant => 'audit',
            self::Employee => 'user',
        };
    }

    /**
     * Local part of the e-mail address of the persona user.
     */
    public function emailSlug(): string
    {
        return strtolower($this->value);
    }

    /**
     * @return list<string>
     */
    public static function codes(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
