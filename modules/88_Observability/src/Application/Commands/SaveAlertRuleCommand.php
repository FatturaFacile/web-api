<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

/**
 * Creates (no id) or updates an alert rule.
 */
final readonly class SaveAlertRuleCommand
{
    /**
     * @param  array<string, mixed>  $values  validated fields of the rule
     */
    public function __construct(public ?string $id, public array $values) {}
}
