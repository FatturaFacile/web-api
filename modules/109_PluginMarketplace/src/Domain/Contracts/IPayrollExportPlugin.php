<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Contracts;

/**
 * Extension point: an export format of a payroll run (for example a Swissdec declaration).
 */
interface IPayrollExportPlugin
{
    public function formatCode(): string;

    /**
     * @param  array<string, mixed>  $payrollRun
     * @return string the exported document
     */
    public function export(PluginRuntimeContext $context, array $payrollRun): string;
}
