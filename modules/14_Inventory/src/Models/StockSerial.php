<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

final class StockSerial extends StockSerialNumber
{
    protected $table = 'stock_serial_numbers';
}
