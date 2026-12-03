<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Contracts;

/**
 * Extension point: a bank or payment connector that returns account statements.
 */
interface IBankConnectorPlugin
{
    public function bankCode(): string;

    /**
     * @param  array<string, mixed>  $account
     * @return list<array<string, mixed>> the transactions of the period
     */
    public function fetchStatement(PluginRuntimeContext $context, array $account, string $from, string $to): array;
}
