<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Contracts;

/**
 * Extension point: a fiscal regime (tax calculation rules of a country or scheme).
 */
interface IFiscalRegimePlugin
{
    public function regimeCode(): string;

    /**
     * @param  array<string, mixed>  $document
     * @return array<string, mixed> the tax lines and totals of the document
     */
    public function calculate(PluginRuntimeContext $context, array $document): array;
}
