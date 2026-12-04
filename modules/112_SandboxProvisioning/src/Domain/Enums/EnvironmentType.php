<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Domain\Enums;

/**
 * Kind of sandbox environment (Mod 105).
 */
enum EnvironmentType: string
{
    case PublicEvaluatorDemoCh = 'public_evaluator_demo_ch';
    case PublicEvaluatorDemoIt = 'public_evaluator_demo_it';
    case DualHoldingDemoChIt = 'dual_holding_demo_ch_it';
    case ClonedProductionSandbox = 'cloned_production_sandbox';

    /**
     * Code of the badge shown in the demo banner; the text of the badge is a row of demo_ui_contents (banner.badge.<CODE>).
     */
    public function badgeCode(bool $maskedClone = true): string
    {
        return match ($this) {
            self::PublicEvaluatorDemoCh => 'DEMO_CH',
            self::PublicEvaluatorDemoIt => 'DEMO_IT',
            self::DualHoldingDemoChIt => 'HOLDING_CH_IT',
            self::ClonedProductionSandbox => $maskedClone ? 'STAGING_SANDBOX_PII_MASKED' : 'STAGING_SANDBOX',
        };
    }

    public function isPublicDemo(): bool
    {
        return $this !== self::ClonedProductionSandbox;
    }

    /**
     * Whether the environment is made of the seeded national companies (and not of a copy of a production tenant).
     */
    public function isSeeded(): bool
    {
        return $this->isPublicDemo();
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
