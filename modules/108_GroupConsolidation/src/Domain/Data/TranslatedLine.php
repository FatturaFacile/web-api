<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Data;

use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\IcTag;
use Modules\GroupConsolidation\Domain\Enums\RateType;

/**
 * A trial balance line translated into the presentation currency (debit minus credit).
 */
final readonly class TranslatedLine
{
    public function __construct(
        public string $accountCode,
        public string $groupCode,
        public AccountNature $nature,
        public string $local,
        public RateType $rateType,
        public string $rate,
        public string $translated,
        public ?string $counterpartyNodeId = null,
        public ?IcTag $icTag = null,
    ) {}

    public function isMemo(): bool
    {
        return $this->icTag?->isMemo() === true;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'account_code' => $this->accountCode,
            'group_code' => $this->groupCode,
            'nature' => $this->nature->value,
            'local_balance' => $this->local,
            'rate_type_applied' => $this->rateType->value,
            'rate' => $this->rate,
            'translated_balance' => $this->translated,
            'counterparty_node_id' => $this->counterpartyNodeId,
            'ic_tag' => $this->icTag?->value,
        ];
    }

    /**
     * @param  array<string, mixed>  $row
     */
    public static function fromArray(array $row): self
    {
        return new self(
            (string) $row['account_code'],
            (string) $row['group_code'],
            AccountNature::from((string) $row['nature']),
            (string) $row['local_balance'],
            RateType::from((string) $row['rate_type_applied']),
            (string) $row['rate'],
            (string) $row['translated_balance'],
            isset($row['counterparty_node_id']) ? (string) $row['counterparty_node_id'] : null,
            isset($row['ic_tag']) ? IcTag::from((string) $row['ic_tag']) : null,
        );
    }
}
