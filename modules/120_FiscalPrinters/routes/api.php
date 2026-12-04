<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\FiscalPrinters\Http\Controllers\DailyClosureController;
use Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController;
use Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController;
use Modules\FiscalPrinters\Http\Controllers\PaymentTerminalController;

Route::prefix('api/v1/fiscal-printers')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:fiscal_printers'])
    ->whereUuid('id')
    ->group(function (): void {
        Route::get('options', [FiscalDeviceController::class, 'options'])->name('fiscal-printers.options');

        Route::get('devices', [FiscalDeviceController::class, 'index'])->name('fiscal-printers.devices.index');
        Route::post('devices', [FiscalDeviceController::class, 'store'])->name('fiscal-printers.devices.store');
        Route::get('devices/{id}', [FiscalDeviceController::class, 'show'])->name('fiscal-printers.devices.show');
        Route::put('devices/{id}', [FiscalDeviceController::class, 'update'])->name('fiscal-printers.devices.update');
        Route::delete('devices/{id}', [FiscalDeviceController::class, 'destroy'])->name('fiscal-printers.devices.destroy');
        Route::post('devices/{id}/test-connection', [FiscalDeviceController::class, 'testConnection'])->name('fiscal-printers.devices.test-connection');
        Route::get('devices/{id}/status', [FiscalDeviceController::class, 'status'])->name('fiscal-printers.devices.status');
        Route::post('devices/{id}/z-closure', [FiscalDeviceController::class, 'zClosure'])->name('fiscal-printers.devices.z-closure');

        Route::post('receipts/preview', [FiscalReceiptController::class, 'preview'])->name('fiscal-printers.receipts.preview');
        Route::get('receipts', [FiscalReceiptController::class, 'index'])->name('fiscal-printers.receipts.index');
        Route::post('receipts', [FiscalReceiptController::class, 'store'])->name('fiscal-printers.receipts.store');
        Route::get('receipts/{id}', [FiscalReceiptController::class, 'show'])->name('fiscal-printers.receipts.show');
        Route::post('receipts/{id}/void', [FiscalReceiptController::class, 'void'])->name('fiscal-printers.receipts.void');
        Route::post('receipts/{id}/return', [FiscalReceiptController::class, 'return'])->name('fiscal-printers.receipts.return');
        Route::post('receipts/{id}/confirm', [FiscalReceiptController::class, 'confirm'])->name('fiscal-printers.receipts.confirm');

        Route::get('closures', [DailyClosureController::class, 'index'])->name('fiscal-printers.closures.index');
        Route::get('closures/{id}', [DailyClosureController::class, 'show'])->name('fiscal-printers.closures.show');
        Route::get('closures/{id}/xml', [DailyClosureController::class, 'xml'])->name('fiscal-printers.closures.xml');
        Route::post('closures/{id}/retry-transmission', [DailyClosureController::class, 'retry'])->name('fiscal-printers.closures.retry');

        Route::post('payment-terminal-transactions', [PaymentTerminalController::class, 'store'])->name('fiscal-printers.terminal.store');
        Route::get('payment-terminal-transactions/{id}', [PaymentTerminalController::class, 'show'])->name('fiscal-printers.terminal.show');
        Route::post('payment-terminal-transactions/{id}/cancel', [PaymentTerminalController::class, 'cancel'])->name('fiscal-printers.terminal.cancel');
    });

// The terminal gateways push the result of a payment here. No session: the body is signed with the webhook secret of the device.
Route::prefix('api/v1/fiscal-printer-callbacks')
    ->middleware(['api', 'throttle:120,1'])
    ->group(function (): void {
        Route::post('payment-terminal-transactions/{id}', [PaymentTerminalController::class, 'callback'])->whereUuid('id')->name('fiscal-printers.terminal.callback');
    });
