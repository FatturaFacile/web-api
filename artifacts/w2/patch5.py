import os

D = os.path.dirname(os.path.abspath(__file__))


def rep(name, old, nw):
    q = os.path.join(D, name)
    t = open(q, encoding="utf-8").read()
    if old not in t:
        raise SystemExit("missing in " + name + ": " + old[:80])
    open(q, "w", encoding="utf-8", newline="\n").write(t.replace(old, nw, 1))


rep("gen_handlers.py", 'if body.count("await ") == 1 and body.startswith("return await ") and body.count("return ") == 1:\n        plain = body.replace("return await ", "return ", 1).replace(".ConfigureAwait(false);", ";")\n        if "\\n" not in plain:',
    'if body.count("await ") == 1 and "return await " in body and body.count("return ") == 1:\n        plain = body.replace("return await ", "return ", 1).replace(".ConfigureAwait(false);", ";")\n        if "\\n" not in plain and plain.startswith("return "):')

rep("h_catalogs.py", """    private static bool Applies(SupplierPriceList price, decimal quantity, DateOnly on, string? currency)
    {
        if (price.ValidFrom > on || price.MinQuantity > quantity)
        {
            return false;
        }

        return (price.ValidTo is null || price.ValidTo >= on) && (currency is null || string.Equals(price.Currency, currency, StringComparison.Ordinal));
    }
""", """    private static bool Applies(SupplierPriceList price, decimal quantity, DateOnly on, string? currency) =>
        InRange(price, quantity, on) && (currency is null || string.Equals(price.Currency, currency, StringComparison.Ordinal));

    private static bool InRange(SupplierPriceList price, decimal quantity, DateOnly on) =>
        price.ValidFrom <= on && price.MinQuantity <= quantity && (price.ValidTo is null || price.ValidTo >= on);
""")

rep("h_srm.py", """        if (Math.Abs(percent) > tolerance)
        {
            return invoiced > ordered ? "above_order" : "below_order";
        }

        return AboveList(invoiced, listPrice, tolerance) ? "above_list" : "ok";
    }
""", """        return (Math.Abs(percent) > tolerance, invoiced > ordered) switch
        {
            (true, true) => "above_order",
            (true, false) => "below_order",
            _ => AboveList(invoiced, listPrice, tolerance) ? "above_list" : "ok",
        };
    }
""")
rep("h_srm.py", "listPrice is > 0m and { } list && invoiced > list &&", "listPrice is { } list && list > 0m && invoiced > list &&")
print("ok")
