<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

final readonly class DeleteAlertRuleCommand
{
    public function __construct(public string $id) {}
}
