<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\PosTerminal;
use Modules\PosTerminal\Domain\Enums\Jurisdiction;

/**
 * Typed view of a terminal's configuration: its jurisdiction and the `settings_json` document (shortcuts, receipt layout, rounding rules,
 * loyalty point value, cash denominations), always completed with the defaults so the clients never see a missing key.
 */
final readonly class TerminalSettings
{
    public const array DEFAULT_SHORTCUTS = [
        'search' => 'F2',
        'customer' => 'F4',
        'park' => 'F8',
        'split_payment' => 'F9',
        'quick_cash' => 'F12',
        'cancel' => 'Escape',
    ];

    public const array DEFAULT_DENOMINATIONS = [
        'IT' => ['500.00', '200.00', '100.00', '50.00', '20.00', '10.00', '5.00', '2.00', '1.00', '0.50', '0.20', '0.10', '0.05', '0.02', '0.01'],
        'CH' => ['1000.00', '200.00', '100.00', '50.00', '20.00', '10.00', '5.00', '2.00', '1.00', '0.50', '0.20', '0.10', '0.05'],
    ];

    /**
     * @param  array<string, string>  $shortcuts
     * @param  array<string, mixed>  $receiptLayout
     * @param  list<string>  $cashDenominations
     */
    public function __construct(
        public Jurisdiction $jurisdiction,
        public array $shortcuts,
        public array $receiptLayout,
        public string $roundingMode,
        public string $loyaltyPointValue,
        public array $cashDenominations,
    ) {}

    public static function of(PosTerminal $terminal): self
    {
        /** @var array<string, mixed> $settings */
        $settings = is_array($terminal->settings_json) ? $terminal->settings_json : [];
        $jurisdiction = Jurisdiction::tryFrom((string) ($terminal->jurisdiction ?? 'IT')) ?? Jurisdiction::IT;
        $rounding = is_array($settings['rounding'] ?? null) ? $settings['rounding'] : [];
        $shortcuts = is_array($settings['shortcuts'] ?? null) ? $settings['shortcuts'] : [];
        $denominations = is_array($settings['cash_denominations'] ?? null) && $settings['cash_denominations'] !== []
            ? array_map(static fn (mixed $value): string => bcadd((string) $value, '0', 2), array_values($settings['cash_denominations']))
            : self::DEFAULT_DENOMINATIONS[$jurisdiction->value];

        return new self(
            $jurisdiction,
            array_merge(self::DEFAULT_SHORTCUTS, array_map('strval', $shortcuts)),
            is_array($settings['receipt_layout'] ?? null) ? $settings['receipt_layout'] : [],
            (string) ($rounding['mode'] ?? ($jurisdiction->roundsCash() ? 'chf_005' : 'none')),
            bcadd((string) ($settings['loyalty_point_value'] ?? '0.01'), '0', 4),
            $denominations,
        );
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'shortcuts' => $this->shortcuts,
            'receipt_layout' => $this->receiptLayout,
            'rounding' => ['mode' => $this->roundingMode],
            'loyalty_point_value' => $this->loyaltyPointValue,
            'cash_denominations' => $this->cashDenominations,
        ];
    }

    /** Whether the cash part of an order is rounded to 0.05 (jurisdiction CH, unless the terminal switches the rounding off). */
    public function roundsCash(): bool
    {
        return $this->jurisdiction->roundsCash() && $this->roundingMode !== 'none';
    }
}
