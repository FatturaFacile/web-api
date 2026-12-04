<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\Response;
use Modules\SupplierMaster\Http\Requests\RegistryRequest;
use Modules\SupplierMaster\Services\SupplierAuditExporter;

/**
 * Audit export of the supplier registry (CSV, Excel, PDF) with the applied filters, the user and the timestamp.
 */
final class ExportController extends Controller
{
    public function export(RegistryRequest $request, SupplierAuditExporter $exporter, TenantContext $tenant): Response
    {
        $user = $request->user();
        $file = $exporter->export(
            (string) $request->input('format', 'csv'),
            $request->filters(),
            ['name' => $user === null ? '' : (string) $user->name, 'email' => $user?->email],
            app()->getLocale(),
            $tenant->getTenantId() === null ? null : (string) $tenant->getTenantId(),
        );

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="supplier-registry-'.now()->format('Ymd-His').'.'.$file['extension'].'"',
        ]);
    }
}
